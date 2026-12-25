using System;
using UnityEngine;

namespace Recreo.Data
{
    /// Amy's painted faces, in the order they are drawn in PasserBy_Faces.png (four in a row, from the top left).
    public enum AmyFace { Smile, Talk, TalkWide, Blink, Whatever, WhateverTalk, Laugh, Think, Shock, Embarrassed, Sad, Happy, Annoyed }

    /// The player's painted faces, in the order they are drawn in Player_Faces.png.
    public enum PlayerFace { Cool, Talk, TalkWide, Blink, Ask, Stern, Smile, Deadpan, Smirk }

    /// One line of the talk: who says it, and what both of them do meanwhile.
    [Serializable]
    public class TalkLine
    {
        [Tooltip("The line's key in both string tables.")]
        public string textKey;
        [Tooltip("On: the player says it. Off: Amy does.")]
        public bool byPlayer;
        [Tooltip("The movement Amy plays (a clip of PasserBy_Talk.fbx).")]
        public string amyMove = "HappyIdle";
        public AmyFace amyFace;
        [Tooltip("The movement the player plays (a clip of Player_Talk.fbx).")]
        public string playerMove = "Listen";
        public PlayerFace playerFace;
    }

    [Serializable]
    public class TalkReply
    {
        [Tooltip("The reply's key in both string tables.")]
        public string textKey;
        [Tooltip("What Amy says back: why a wrong reply is wrong, or that she is convinced.")]
        public TalkLine answer;
    }

    [Serializable]
    public class TalkExcuse
    {
        public TalkLine line;
        [Tooltip("The first reply is the right one; the game shows them in a random order.")]
        public TalkReply[] replies;
    }

    /// The talk with Amy, the passer-by, in the walkable town (D129, 24 Dec 2026): what is said, in which order, and how
    /// they move and look while saying it. The words are in the string tables. Asset: Data/Config/TownTalkConfig.
    [CreateAssetMenu(menuName = "Recreo/Config/Town talk", fileName = "TownTalkConfig")]
    public class TownTalkConfig : ScriptableObject
    {
        [Tooltip("The player's question that starts the talk.")]
        [SerializeField] TalkLine opening;
        [SerializeField] TalkExcuse[] excuses;
        [Tooltip("Amy gives in, before she bins her can.")]
        [SerializeField] TalkLine givingIn;
        [Tooltip("Amy's last line, while the player claps.")]
        [SerializeField] TalkLine last;

        [Header("Text")]
        [Tooltip("Letters that appear each second. With Reduce animations a line appears at once.")]
        [Min(5f)] [SerializeField] float lettersPerSecond = 42f;

        public TalkLine Opening => opening;
        public TalkExcuse[] Excuses => excuses;
        public TalkLine GivingIn => givingIn;
        public TalkLine Last => last;
        public float LettersPerSecond => lettersPerSecond;
    }
}
