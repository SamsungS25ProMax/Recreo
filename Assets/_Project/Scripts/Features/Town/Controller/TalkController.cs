using System;
using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Town
{
    /// Runs the talk with Amy (D129): takes each step from TalkModel, writes the line on the talk screen and has both
    /// figures act it. TownController starts it when the player reaches her and ticks it until Ended.
    public class TalkController : IDisposable
    {
        readonly TownTalkConfig config;
        readonly TownTalkView view;
        readonly TownAmyView amy;
        readonly ILocalizationService text;
        readonly Func<int, int> randomBelow;
        TalkModel model;
        TalkLine line;
        bool speaking;

        public TalkController(TownTalkConfig config, TownTalkView view, TownAmyView amy, ILocalizationService text, Func<int, int> randomBelow = null)
        {
            this.config = config;
            this.view = view;
            this.amy = amy;
            this.text = text;
            this.randomBelow = randomBelow ?? (n => UnityEngine.Random.Range(0, n));
            view.Tapped += OnTapped;
            view.ReplyPicked += OnReplyPicked;
            view.CloseClicked += End;
        }

        public bool Running => model != null;

        /// The talk is over or was closed. True when it was finished.
        public event Action<bool> Ended;

        public void Begin()
        {
            if (Running) return;
            model = new TalkModel(config.Excuses.Select(e => e.replies.Length).ToArray(), randomBelow);
            view.SetShown(true);
            view.SetNames(text.Get(TextKeys.TalkAmy), text.Get(TextKeys.TalkYou));
            view.HideReplies();
            amy.BeginTalk();
            ShowStep();
        }

        /// Every frame while it runs.
        public void Tick()
        {
            if (!Running) return;
            if (speaking && !view.Typing)
            {
                speaking = false;
                amy.SetSpeaking(line, false);
            }
            if (model.Step == TalkStep.BinScene && amy.BinSceneOver) GoOn();
        }

        // A tap first shows the whole line, then goes on.
        void OnTapped()
        {
            if (!Running || model.Step == TalkStep.BinScene) return;
            if (view.Typing) view.FinishLine();
            else if (model.Step != TalkStep.Choosing) GoOn();
        }

        void OnReplyPicked(int place)
        {
            if (Running && model.Pick(place)) ShowStep();
        }

        void GoOn()
        {
            if (!model.Next()) return;
            if (model.Step == TalkStep.Over) End(true);
            else ShowStep();
        }

        void ShowStep()
        {
            var excuse = model.Excuse >= 0 && model.Excuse < config.Excuses.Length ? config.Excuses[model.Excuse] : null;
            switch (model.Step)
            {
                case TalkStep.Opening:
                    Say(config.Opening);
                    break;
                case TalkStep.Excuse:
                    view.HideReplies();
                    amy.LookAtReplies(false);
                    Say(excuse.line);
                    break;
                case TalkStep.Choosing:
                    // her excuse stays on the paper (it comes back after a wrong reply)
                    Say(excuse.line, again: true);
                    amy.LookAtReplies(true);
                    ShowReplies(excuse);
                    break;
                case TalkStep.Wrong:
                case TalkStep.Right:
                    Say(excuse.replies[model.Picked].answer);
                    ShowReplies(excuse);
                    break;
                case TalkStep.GivingIn:
                    view.HideReplies();
                    amy.LookAtReplies(false);
                    Say(config.GivingIn);
                    break;
                case TalkStep.BinScene:
                    speaking = false;
                    view.HidePaper();
                    amy.StartBinScene();
                    break;
                case TalkStep.Last:
                    Say(config.Last);
                    break;
            }
        }

        void Say(TalkLine next, bool again = false)
        {
            line = next;
            var letters = again || MotionPreference.Reduced ? 0f : config.LettersPerSecond;
            view.Say(text.Get(next.textKey), next.byPlayer, letters, !again);
            speaking = view.Typing;
            amy.Act(next, speaking);
        }

        void ShowReplies(TalkExcuse excuse)
        {
            var shown = new List<(string, ReplyLook)>();
            foreach (var reply in model.Order)
            {
                var look = model.IsUsed(reply) ? ReplyLook.Wrong
                    : model.Step != TalkStep.Right ? ReplyLook.Open
                    : reply == model.Picked ? ReplyLook.Right : ReplyLook.Hidden;
                if (model.Step == TalkStep.Right && look == ReplyLook.Wrong) look = ReplyLook.Hidden;
                shown.Add((text.Get(excuse.replies[reply].textKey), look));
            }
            view.ShowReplies(shown);
        }

        void End() => End(false);

        void End(bool finished)
        {
            if (!Running) return;
            model = null;
            speaking = false;
            view.SetShown(false);
            amy.EndTalk();
            Ended?.Invoke(finished);
        }

        public void Dispose()
        {
            End(false);
            view.Tapped -= OnTapped;
            view.ReplyPicked -= OnReplyPicked;
            view.CloseClicked -= End;
        }
    }
}
