using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;
using UnityEditor;
using UnityEngine;

namespace Recreo.Tests
{
    /// The talk with Amy in the walkable town (D129): its rules, its texts and what is saved in the scene.
    public class TownTalkTests
    {
        const string Hint = " (Recreo → Tools → Town → Build the talk with Amy).";

        static readonly Func<int, int> Last = below => below - 1; // keeps the order of the data

        static TalkModel Talk(params int[] replies) => new(replies, Last);

        static TownTalkConfig Config() =>
            AssetDatabase.LoadAssetAtPath<TownTalkConfig>("Assets/_Project/Data/Config/TownTalkConfig.asset");

        static IEnumerable<TalkLine> Lines(TownTalkConfig config) =>
            new[] { config.Opening, config.GivingIn, config.Last }
                .Concat(config.Excuses.Select(e => e.line))
                .Concat(config.Excuses.SelectMany(e => e.replies.Select(r => r.answer)));

        static Dictionary<string, string> Texts(string language) =>
            AssetDatabase.LoadAssetAtPath<StringTable>($"Assets/_Project/Data/Localization/StringTable_{language}.asset").ToDictionary();

        [Test]
        public void Talk_GoesThroughEveryExcuseAndTheEnding()
        {
            var talk = Talk(3, 3);
            var steps = new List<TalkStep> { talk.Step };
            for (var i = 0; i < 20 && talk.Step != TalkStep.Over; i++)
            {
                if (talk.Step == TalkStep.Choosing) Assert.IsTrue(talk.Pick(0));
                else Assert.IsTrue(talk.Next());
                steps.Add(talk.Step);
            }
            CollectionAssert.AreEqual(new[]
            {
                TalkStep.Opening, TalkStep.Excuse, TalkStep.Choosing, TalkStep.Right, TalkStep.Excuse, TalkStep.Choosing,
                TalkStep.Right, TalkStep.GivingIn, TalkStep.BinScene, TalkStep.Last, TalkStep.Over,
            }, steps);
            Assert.IsFalse(talk.Next(), "Nothing comes after the end");
        }

        [Test]
        public void WrongReply_CantBePickedAgain_AndTheExcuseStays()
        {
            var talk = Talk(3, 3);
            talk.Next();
            talk.Next();
            Assert.IsFalse(talk.Next(), "The talk waits for a reply");
            Assert.IsTrue(talk.Pick(2));
            Assert.AreEqual(TalkStep.Wrong, talk.Step);
            Assert.AreEqual(2, talk.Picked);
            Assert.IsTrue(talk.IsUsed(2));
            Assert.IsFalse(talk.Pick(2), "A wrong reply can't be picked twice");
            Assert.IsTrue(talk.Next());
            Assert.AreEqual(TalkStep.Choosing, talk.Step);
            Assert.AreEqual(0, talk.Excuse);
            Assert.IsTrue(talk.Pick(0));
            Assert.AreEqual(TalkStep.Right, talk.Step);
        }

        [Test]
        public void Reply_CanBePickedRightAfterAWrongOne()
        {
            var talk = Talk(3);
            talk.Next();
            talk.Next();
            talk.Pick(1);
            Assert.IsTrue(talk.Pick(0), "The player needn't tap on first");
            Assert.AreEqual(TalkStep.Right, talk.Step);
        }

        [Test]
        public void Pick_OutsideTheReplies_OrAtAnotherTime_DoesNothing()
        {
            var talk = Talk(3);
            Assert.IsFalse(talk.Pick(0));
            talk.Next();
            talk.Next();
            Assert.IsFalse(talk.Pick(-1));
            Assert.IsFalse(talk.Pick(3));
            Assert.AreEqual(TalkStep.Choosing, talk.Step);
        }

        [Test]
        public void Replies_AreMixed_AndNoneIsLost()
        {
            var random = new System.Random(5);
            var firstPlaces = new HashSet<int>();
            for (var run = 0; run < 60; run++)
            {
                var talk = new TalkModel(new[] { 3 }, random.Next);
                talk.Next();
                CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, talk.Order);
                firstPlaces.Add(talk.Order.ToList().IndexOf(TalkModel.RightReply));
            }
            Assert.AreEqual(3, firstPlaces.Count, "The right reply must turn up in every place");
        }

        [Test]
        public void Amy_WaitsForTheLastLevel()
        {
            Assert.IsFalse(TownRules.AmyIsHere(3, level => level < 3, false, false));
            Assert.IsTrue(TownRules.AmyIsHere(3, level => level <= 3, false, false));
            Assert.IsTrue(TownRules.AmyIsHere(3, _ => false, true, false), "The device remembers the finished Journey");
            Assert.IsTrue(TownRules.AmyIsHere(3, _ => false, false, true), "The town's preview shows her too");
        }

        [Test]
        public void EvenLines_LeaveNoWordAlone()
        {
            Assert.AreEqual("one two\nsix ten", EvenLines.Break("one two six ten", part => part.Length));
            Assert.AreEqual("word", EvenLines.Break("word", part => part.Length));
        }

        [Test]
        public void Config_HasFourExcuses_WithTextsInBothLanguages()
        {
            var config = Config();
            Assert.IsNotNull(config, "TownTalkConfig is missing" + Hint);
            Assert.AreEqual(4, config.Excuses.Length);
            var keys = Lines(config).Select(l => l.textKey).Concat(config.Excuses.SelectMany(e => e.replies.Select(r => r.textKey)))
                .Concat(new[] { TextKeys.TownHintAmy, TextKeys.TalkAmy, TextKeys.TalkYou }).ToArray();
            Assert.AreEqual(keys.Length, keys.Distinct().Count(), "Two lines share a text");
            foreach (var language in new[] { "ms", "en" })
            {
                var texts = Texts(language);
                foreach (var key in keys)
                {
                    Assert.IsTrue(texts.TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"'{key}' has no text in {language}");
                    Assert.IsFalse(text.Contains("·"), $"'{key}' has a middle dot in {language}");
                }
            }
        }

        // The right reply must not stand out: it is neither the longest nor the shortest by far.
        [Test]
        public void Replies_AreAboutTheSameLength()
        {
            foreach (var language in new[] { "ms", "en" })
            {
                var texts = Texts(language);
                foreach (var excuse in Config().Excuses)
                {
                    Assert.AreEqual(3, excuse.replies.Length);
                    var lengths = excuse.replies.Select(r => texts[r.textKey].Length).ToArray();
                    Assert.LessOrEqual(lengths.Max(), 84, $"{excuse.line.textKey} has a reply too long for three lines ({language})");
                    Assert.LessOrEqual(lengths[0], lengths.Skip(1).Max() * 1.5f, $"{excuse.line.textKey}: the right reply stands out ({language})");
                }
            }
        }

        [Test]
        public void EveryMovement_IsInTheFigureFiles()
        {
            HashSet<string> Clips(string figure) => AssetDatabase.LoadAllAssetsAtPath($"Assets/ThirdParty/Mixamo/{figure}_Talk.fbx")
                .OfType<AnimationClip>().Select(c => c.name).ToHashSet();
            var amy = Clips("PasserBy");
            var player = Clips("Player");
            foreach (var line in Lines(Config()))
            {
                Assert.IsTrue(amy.Contains(line.amyMove), $"{line.textKey}: Amy has no movement '{line.amyMove}'");
                Assert.IsTrue(player.Contains(line.playerMove), $"{line.textKey}: the player has no movement '{line.playerMove}'");
            }
            foreach (var move in new[] { "BinIt", "Annoyed" }) Assert.IsTrue(amy.Contains(move), $"Amy has no movement '{move}'");
            Assert.IsTrue(player.Contains("SlowClap"), "The player has no movement 'SlowClap'");
        }

        [Test]
        public void EveryFace_IsInsideItsPicture()
        {
            void Check(string picture, int faces)
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(picture);
                Assert.IsNotNull(texture, picture + " is missing");
                var high = 2048f * texture.height / texture.width; // four cells of 512 x 682 in a row
                Assert.GreaterOrEqual(high, (faces + 3) / 4 * 682f - 2f, $"{picture} has too few rows for {faces} faces");
            }
            Check("Assets/_Project/Art/Models/Characters/PasserBy_Faces.png", Enum.GetValues(typeof(AmyFace)).Length);
            Check("Assets/_Project/Art/Models/Characters/Player_Faces.png", Enum.GetValues(typeof(PlayerFace)).Length);
            // the next cell to the right is a quarter of the picture further, the next row one cell lower
            Vector4 first = TalkFigureView.CellTiling(0, 2728f, 100f), second = TalkFigureView.CellTiling(1, 2728f, 100f), below = TalkFigureView.CellTiling(4, 2728f, 100f);
            Assert.AreEqual(0.25f, second.z - first.z, 1e-4f);
            Assert.AreEqual(0.25f, first.w - below.w, 1e-4f);
        }

        [Test]
        public void Scene_HasAmyAndHerTalk_AllWired()
        {
            var blocks = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n").Split(new[] { "--- !u!" }, StringSplitOptions.None);
            void Check(string script, int count, params string[] slots)
            {
                var guid = AssetDatabase.AssetPathToGUID($"Assets/_Project/Scripts/Features/Town/{script}.cs");
                Assert.IsNotEmpty(guid, script + " is missing");
                var found = blocks.Where(b => b.Contains("guid: " + guid)).ToArray();
                Assert.AreEqual(count, found.Length, $"MainMenu has {found.Length} {script}" + Hint);
                foreach (var block in found)
                    foreach (var slot in slots)
                        StringAssert.IsMatch(@"\n  " + slot + @": \{fileID: [1-9]\d*", block, $"{script}'s {slot} slot is empty" + Hint);
            }
            Check("TownInstaller", 1, "amy", "talkView", "talkConfig");
            Check("View/TownAmyView", 1, "tapArea", "chip", "standPoint", "amy", "player", "playerWalk", "bin", "shot", "brain", "viewBoth", "viewReplies", "borderFog");
            Check("View/AmyBinScene", 1, "can", "hand", "lid", "clapPlace");
            // the bin is there only during its scene (the developer, 24 Dec 2026), so both things are saved switched off
            var binScene = blocks.First(b => b.Contains("guid: " + AssetDatabase.AssetPathToGUID("Assets/_Project/Scripts/Features/Town/View/AmyBinScene.cs")));
            var only = Regex.Matches(Regex.Match(binScene, @"\n  onlyInScene:\n((  - .*\n)+)").Groups[1].Value, @"fileID: (\d+)").Select(m => m.Groups[1].Value).ToArray();
            Assert.AreEqual(2, only.Length, "The bin and its shadow must be in AmyBinScene's Only In Scene" + Hint);
            foreach (var id in only)
            {
                var thing = blocks.First(b => Regex.IsMatch(b, @"^1 &" + id + @"\b"));
                var off = thing.Contains("m_IsActive: 0");
                if (thing.Contains(" stripped")) // a model's own object: its switch is saved with the model's placement
                {
                    var source = Regex.Match(thing, @"m_CorrespondingSourceObject: \{fileID: (-?\d+)").Groups[1].Value;
                    var placed = Regex.Match(thing, @"m_PrefabInstance: \{fileID: (\d+)").Groups[1].Value;
                    off = Regex.IsMatch(blocks.First(b => b.StartsWith("1001 &" + placed + "\n")),
                        @"target: \{fileID: " + source + @",[^}]*\}\s+propertyPath: m_IsActive\s+value: 0");
                }
                Assert.IsTrue(off, "The bin must be saved switched off" + Hint);
            }
            Check("View/TownTalkView", 1, "tapArea", "closeButton", "paper", "line", "arrow", "amyTape", "youTape", "amyName", "youName", "replyGroup");
            Check("View/TalkReplyView", 3, "button", "board", "label", "mark", "cross", "tick");
            Check("View/TalkFigureView", 2);
            // the tutorial's sky island stands 1000 m away: no camera of the town may see that far
            var shot = Regex.Match(blocks.First(b => b.Contains("guid: " + AssetDatabase.AssetPathToGUID("Assets/_Project/Scripts/Features/Town/View/TownAmyView.cs"))), @"\n  shot: \{fileID: (\d+)").Groups[1].Value;
            StringAssert.Contains("FarClipPlane: 600", blocks.First(b => b.StartsWith("114 &" + shot + "\n")), "TalkShot must not see the sky island" + Hint);
        }

        [Test]
        public void SlowClap_EveryClapCounts_AlsoWhereTheMovementRepeats()
        {
            // the movement goes back from 4.4 s to 0.8 s, and 0.8 s is a clap
            Assert.IsTrue(AmyBinScene.Passed(0.8f, 0.79f, 0.81f, 0.8f), "the first clap");
            Assert.IsTrue(AmyBinScene.Passed(0.8f, 4.39f, 0.80f, 0.8f), "the clap at the repeat");
            Assert.IsFalse(AmyBinScene.Passed(1.7f, 4.39f, 0.80f, 0.8f), "a later clap");
            Assert.IsFalse(AmyBinScene.Passed(0.8f, 0.80f, 0.82f, 0.8f), "the same clap again");
        }
    }
}
