using System;
using System.Collections.Generic;

namespace Recreo.Town
{
    public enum TalkStep
    {
        /// The player asks why the can is on the ground.
        Opening,
        /// Amy gives an excuse.
        Excuse,
        /// The player picks one of the replies.
        Choosing,
        /// Amy says why that reply is wrong; the player tries again.
        Wrong,
        /// Amy is convinced of this one.
        Right,
        /// Amy gives in.
        GivingIn,
        /// She bins the can and the player claps (no text).
        BinScene,
        /// Her last line.
        Last,
        Over,
    }

    /// The rules of the talk with Amy (D129): four excuses, each with replies in a random order. A wrong reply can't be
    /// picked again and the player tries another; the right one leads to the next excuse. Plain C#, so it can be tested.
    public class TalkModel
    {
        /// In the data the right reply is always the first.
        public const int RightReply = 0;

        readonly IReadOnlyList<int> replyCounts;
        readonly Func<int, int> randomBelow;
        readonly HashSet<int> used = new();
        int[] order = Array.Empty<int>();

        /// `replyCounts` holds how many replies each excuse has; `randomBelow(n)` returns a random number from 0 to n - 1.
        public TalkModel(IReadOnlyList<int> replyCounts, Func<int, int> randomBelow)
        {
            this.replyCounts = replyCounts;
            this.randomBelow = randomBelow;
        }

        public TalkStep Step { get; private set; } = TalkStep.Opening;

        /// Which excuse it is about, from 0.
        public int Excuse { get; private set; } = -1;

        /// The reply the player picked last.
        public int Picked { get; private set; } = -1;

        /// The replies in the order they are shown.
        public IReadOnlyList<int> Order => order;

        /// Whether this reply was already tried and is wrong.
        public bool IsUsed(int reply) => used.Contains(reply);

        /// The player taps on. Returns false when the talk waits for something else (a reply, or its end).
        public bool Next()
        {
            switch (Step)
            {
                case TalkStep.Opening:
                    NextExcuse();
                    return true;
                case TalkStep.Excuse:
                case TalkStep.Wrong: // back to her excuse and the replies that are left
                    Step = TalkStep.Choosing;
                    return true;
                case TalkStep.Right:
                    NextExcuse();
                    return true;
                case TalkStep.GivingIn:
                    Step = TalkStep.BinScene;
                    return true;
                case TalkStep.BinScene:
                    Step = TalkStep.Last;
                    return true;
                case TalkStep.Last:
                    Step = TalkStep.Over;
                    return true;
                default:
                    return false;
            }
        }

        /// The player picks the reply shown at this place. Also right after a wrong one, without tapping on first.
        public bool Pick(int place)
        {
            if (Step != TalkStep.Choosing && Step != TalkStep.Wrong) return false;
            if (place < 0 || place >= order.Length || used.Contains(order[place])) return false;
            Picked = order[place];
            if (Picked == RightReply) Step = TalkStep.Right;
            else
            {
                used.Add(Picked);
                Step = TalkStep.Wrong;
            }
            return true;
        }

        void NextExcuse()
        {
            Excuse++;
            used.Clear();
            if (Excuse >= replyCounts.Count)
            {
                Step = TalkStep.GivingIn;
                return;
            }
            Step = TalkStep.Excuse;
            order = new int[replyCounts[Excuse]];
            for (var i = 0; i < order.Length; i++) order[i] = i;
            for (var i = order.Length - 1; i > 0; i--)
            {
                var j = randomBelow(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
        }
    }
}
