using System;
using UnityEngine;

namespace Recreo.Town
{
    /// One of the two figures in the talk with Amy (D129): plays the talk's movements over whatever the figure does
    /// otherwise (they are on a layer above the walking clips) and shows its painted faces, one cell of a picture at a
    /// time, with a moving mouth and a blink. Passive: TownAmyView tells it what to do.
    public class TalkFigureView : MonoBehaviour
    {
        /// A clip that doesn't simply play from its start to its end.
        [Serializable]
        public struct ClipLoop
        {
            public string clip;
            [Tooltip("Seconds into the clip where it starts.")]
            public float start;
            [Tooltip("At its end it goes back to this second.")]
            public float loopFrom;
            [Tooltip("Off: it stays on its last picture.")]
            public bool loops;
        }

        const int Layer = 1;
        const float MouthSeconds = 0.12f, BlinkEvery = 3.1f, BlinkSeconds = 0.12f;
        const string Mouth = "abcabacbbacabcba"; // a, b = the two open mouths, c = the resting face

        // The face drawn on the body's own picture is 690 x 874 pixels there and 512 x 648 in a cell of the faces picture.
        const float CellWidth = 512f, CellHeight = 682f, PictureWidth = 2048f, ScaleX = 512f / 690f, ScaleY = 648f / 874f, BodyLeft = 1240f;
        static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");

        [SerializeField] Animation clips;
        [Tooltip("The talk's movements (PasserBy_Talk.fbx or Player_Talk.fbx).")]
        [SerializeField] AnimationClip[] moves;
        [SerializeField] ClipLoop[] loops;

        [Header("Face")]
        [SerializeField] SkinnedMeshRenderer body;
        [Tooltip("The body's material slot that holds the front of the face.")]
        [SerializeField] int faceSlot = 1;
        [Tooltip("The material with the painted faces, used while the figure is in the talk.")]
        [SerializeField] Material faces;
        [Tooltip("Where the face starts on the body's own picture, in pixels from its top.")]
        [SerializeField] float bodyTop;

        MaterialPropertyBlock block;
        Material plainFace;
        string current;
        int rest, mouthA, mouthB, blink = -1, shown = -1;
        float mouthTime, blinkTime;
        bool on;

        /// Whether the mouth moves.
        public bool Speaking { get; set; }

        void Awake()
        {
            foreach (var move in moves)
            {
                clips.AddClip(move, move.name);
                clips[move.name].layer = Layer;
            }
        }

        // Unity stops the clips when the figure is hidden.
        void OnDisable() => current = null;

        /// The painted faces come on, and the movements can play.
        public void Enter()
        {
            if (on) return;
            on = true;
            blinkTime = 0f;
            SetFaceMaterial(faces);
        }

        /// Back to the figure's own face and movements.
        public void Leave()
        {
            if (!on) return;
            on = Speaking = false;
            if (current != null && clips[current] != null) clips.Blend(current, 0f, 0.3f);
            current = null;
            body.SetPropertyBlock(null, faceSlot);
            SetFaceMaterial(null);
        }

        void SetFaceMaterial(Material material)
        {
            var all = body.sharedMaterials;
            if (material != null) plainFace = all[faceSlot];
            all[faceSlot] = material != null ? material : plainFace;
            body.sharedMaterials = all;
            shown = -1;
        }

        /// Plays a movement, fading from the one before it; `atOnce` for a cut.
        public void Play(string move, bool atOnce = false)
        {
            if (string.IsNullOrEmpty(move) || (move == current && !atOnce)) return;
            var state = clips[move];
            if (state == null)
            {
                Debug.LogWarning($"{name}: no movement called {move}.", this);
                return;
            }
            current = move;
            if (atOnce) clips.Play(move, PlayMode.StopSameLayer);
            else clips.CrossFade(move, 0.3f);
            state.time = Loop(move).start;
        }

        /// The time of the movement that plays now, in seconds.
        public float ClipTime => current != null && clips[current] != null ? clips[current].time : 0f;

        ClipLoop Loop(string move)
        {
            foreach (var loop in loops)
                if (loop.clip == move) return loop;
            return default;
        }

        /// The face to show: `resting`, and while speaking the two open mouths in turn. `blinking` below 0 = no blink.
        public void SetFace(int resting, int openA, int openB, int blinking)
        {
            rest = resting;
            mouthA = openA;
            mouthB = openB;
            blink = blinking;
        }

        void LateUpdate()
        {
            if (!on) return;
            if (current != null)
            {
                var loop = Loop(current);
                var state = clips[current];
                if (loop.loops && state != null && state.time >= state.length) state.time -= state.length - loop.loopFrom;
            }

            mouthTime += Time.deltaTime;
            blinkTime += Time.deltaTime;
            var cell = rest;
            if (Speaking)
            {
                var beat = Mouth[(int)(mouthTime / MouthSeconds) % Mouth.Length];
                cell = beat == 'a' ? mouthA : beat == 'b' ? mouthB : rest;
            }
            else if (blink >= 0 && blinkTime % BlinkEvery > BlinkEvery - BlinkSeconds) cell = blink;
            Show(cell);
        }

        void Show(int cell)
        {
            if (cell == shown) return;
            shown = cell;
            block ??= new MaterialPropertyBlock();
            var picture = faces.GetTexture("_BaseMap");
            block.SetVector(BaseMapSt, CellTiling(cell, PictureWidth * picture.height / picture.width, bodyTop));
            body.SetPropertyBlock(block, faceSlot);
        }

        /// Tiling (x, y) and offset (z, w) that put one cell of the faces picture (2048 wide) on the figure's face.
        public static Vector4 CellTiling(int cell, float pictureHeight, float bodyTop)
        {
            var high = PictureWidth * ScaleY / pictureHeight;
            return new Vector4(ScaleX, high,
                (cell % 4 * CellWidth - BodyLeft * ScaleX) / PictureWidth,
                1f - (cell / 4 * CellHeight - bodyTop * ScaleY) / pictureHeight - high);
        }
    }
}
