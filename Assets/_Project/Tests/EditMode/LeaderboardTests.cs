using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Leaderboard;

namespace Recreo.Tests
{
    public class LeaderboardTests
    {
        static readonly DateTime Day = new(2026, 10, 25, 12, 0, 0);

        LeaderboardModel board;

        [SetUp]
        public void SetUp() => board = new LeaderboardModel(null);

        [Test]
        public void Scores_AreOrderedHighestFirst_AndTheRankIsReturned()
        {
            Assert.AreEqual(1, board.Submit("Ali", 100, Day));
            Assert.AreEqual(1, board.Submit("Siti", 250, Day.AddMinutes(1)));
            Assert.AreEqual(2, board.Submit("Kumar", 180, Day.AddMinutes(2)));

            CollectionAssert.AreEqual(new[] { "Siti", "Kumar", "Ali" }, board.Entries.Select(e => e.nickname));
        }

        [Test]
        public void OnlyTheTopTen_AreKept()
        {
            for (var i = 1; i <= 10; i++) board.Submit($"Player {i}", i * 10, Day.AddMinutes(i));

            Assert.AreEqual(0, board.Submit("Low", 5, Day.AddHours(1)), "too low for the top 10");
            Assert.AreEqual(10, board.Entries.Count);

            Assert.AreEqual(1, board.Submit("High", 500, Day.AddHours(1)));
            Assert.AreEqual(LeaderboardModel.Capacity, board.Entries.Count);
            Assert.AreEqual(0, board.RankOf("Player 1"), "the lowest score drops off");
        }

        [Test]
        public void OneEntryPerNickname_IgnoringCase_AndABetterScoreReplacesIt()
        {
            board.Submit("Ali", 100, Day);

            Assert.AreEqual(1, board.Submit("ALI", 150, Day.AddMinutes(1)));
            Assert.AreEqual(1, board.Entries.Count);
            Assert.AreEqual(150, board.Entries[0].score);
            Assert.AreEqual("ALI", board.Entries[0].nickname, "the row takes the spelling of the new score");
        }

        [Test]
        public void AWorseOrEqualScore_DoesNotReplaceTheNicknamesBest()
        {
            board.Submit("Ali", 100, Day);

            Assert.AreEqual(0, board.Submit("ali", 90, Day.AddMinutes(1)));
            Assert.AreEqual(0, board.Submit("Ali", 100, Day.AddMinutes(2)), "a tie keeps the older score");
            Assert.AreEqual(1, board.Entries.Count);
            Assert.AreEqual(Day.Ticks, board.Entries[0].dateTicks);
        }

        [Test]
        public void OnATie_TheOlderScoreComesFirst()
        {
            board.Submit("Later", 120, Day.AddMinutes(5));
            board.Submit("Earlier", 120, Day);

            CollectionAssert.AreEqual(new[] { "Earlier", "Later" }, board.Entries.Select(e => e.nickname));
        }

        [Test]
        public void OnATieAtTheSameMoment_TheFirstEnteredComesFirst()
        {
            board.Submit("First", 120, Day);
            board.Submit("Second", 120, Day);

            CollectionAssert.AreEqual(new[] { "First", "Second" }, board.Entries.Select(e => e.nickname));
        }

        [Test]
        public void AScoreOfZero_IsNotEntered()
        {
            Assert.AreEqual(0, board.Submit("Ali", 0, Day));
            Assert.AreEqual(0, board.Entries.Count);
        }

        [Test]
        public void CanEnter_ChecksRoomAndLowestScore()
        {
            Assert.IsFalse(board.CanEnter(0));
            Assert.IsTrue(board.CanEnter(10), "any positive score fits while the board has fewer than 10 rows");

            for (var i = 1; i <= 10; i++) board.Submit($"Player {i}", i * 10, Day.AddMinutes(i));
            Assert.IsFalse(board.CanEnter(10), "tying the 10th entry cannot place on a full board");
            Assert.IsTrue(board.CanEnter(11), "beating the 10th entry can place for a new player");
        }

        [Test]
        public void Json_RoundTrip_KeepsEveryEntry()
        {
            board.Submit("Ali", 100, Day);
            board.Submit("Siti", 250, Day.AddDays(1));

            var read = new LeaderboardModel(LeaderboardJson.Read(LeaderboardJson.Write(board.Entries)));

            Assert.AreEqual(2, read.Entries.Count);
            Assert.AreEqual("Siti", read.Entries[0].nickname);
            Assert.AreEqual(250, read.Entries[0].score);
            Assert.AreEqual(Day.AddDays(1), read.Entries[0].Date);
            Assert.AreEqual("Ali", read.Entries[1].nickname);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("not json")]
        public void ADamagedSave_ReadsAsAnEmptyBoard(string json) =>
            Assert.AreEqual(0, LeaderboardJson.Read(json).Count);

        // --- Joining from a Challenge run (LeaderboardSubmission)

        [Test]
        public void BeforeJourneyIsFinished_TheRunCannotJoin()
        {
            var profile = new InMemoryPlayerProfileStore();
            profile.SetNickname("Ali");
            var store = new InMemoryLeaderboardStore();

            var entry = LeaderboardSubmission.Enter(profile, store, 200, Day);

            Assert.AreEqual(LeaderboardOutcome.NeedJourney, entry.Outcome);
            Assert.AreEqual(0, store.SaveCount);
        }

        [Test]
        public void WithoutANickname_TheRunCannotJoin()
        {
            var profile = new InMemoryPlayerProfileStore();
            profile.MarkJourneyFinished();
            var store = new InMemoryLeaderboardStore();

            Assert.AreEqual(LeaderboardOutcome.NeedNickname, LeaderboardSubmission.Enter(profile, store, 200, Day).Outcome);
            Assert.AreEqual(0, store.SaveCount);
        }

        [Test]
        public void APlacedScore_IsSaved_WithItsRank()
        {
            var profile = new InMemoryPlayerProfileStore();
            profile.MarkJourneyFinished();
            profile.SetNickname("Ali");
            var store = new InMemoryLeaderboardStore();
            store.Save(new[] { new LeaderboardEntry { nickname = "Siti", score = 300, dateTicks = Day.Ticks } });

            var entry = LeaderboardSubmission.Enter(profile, store, 200, Day.AddMinutes(1));

            Assert.AreEqual(LeaderboardOutcome.Placed, entry.Outcome);
            Assert.AreEqual(2, entry.Rank);
            Assert.AreEqual(2, store.Load().Count);
        }

        [Test]
        public void AScoreThatDoesNotPlace_IsNotSaved()
        {
            var profile = new InMemoryPlayerProfileStore();
            profile.MarkJourneyFinished();
            profile.SetNickname("Ali");
            var store = new InMemoryLeaderboardStore();
            LeaderboardSubmission.Enter(profile, store, 200, Day);
            var savesBefore = store.SaveCount;

            var entry = LeaderboardSubmission.Enter(profile, store, 150, Day.AddMinutes(1));

            Assert.AreEqual(LeaderboardOutcome.NotPlaced, entry.Outcome);
            Assert.AreEqual(savesBefore, store.SaveCount);
        }
    }
}
