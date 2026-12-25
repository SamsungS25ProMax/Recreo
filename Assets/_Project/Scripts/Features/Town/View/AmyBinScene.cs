using System;
using UnityEngine;

namespace Recreo.Town
{
    /// The end of the talk with Amy (D129): she picks her can up, opens the bin's lid with one hand, tips the can in with
    /// the other and shuts it, while the player claps slowly; then she looks at the player, annoyed. Her movements are
    /// made for this bin and this can (BlenderSource/Characters/own_moves.py), so the lid and the can follow her hands by
    /// the second. Every place here is measured from this object, which stands where she ends up, facing the bin.
    public class AmyBinScene : MonoBehaviour
    {
        /// One camera picture: from place A to B between two moments, looking at A's point and then B's.
        [Serializable]
        public struct Shot
        {
            [Tooltip("The second this picture starts (a cut).")]
            public float at;
            [Tooltip("The camera moves between these seconds.")]
            public float moveFrom, moveTo;
            public Vector3 fromPlace, fromLook, toPlace, toLook;
            public float fieldOfView;
        }

        [SerializeField] Transform can;
        [Tooltip("The bin and its shadow: in the town only during this scene, which starts and ends with a camera cut. Saved switched off.")]
        [SerializeField] GameObject[] onlyInScene;
        [Tooltip("The bone of Amy's right hand.")]
        [SerializeField] Transform hand;
        [SerializeField] Transform lid;
        [Tooltip("How far the lid is open (degrees) at each second of her movement.")]
        [SerializeField] AnimationCurve lidDegrees;
        [Tooltip("Where the player stands and claps.")]
        [SerializeField] Transform clapPlace;
        [SerializeField] Shot[] shots;

        [Header("Moments (seconds)")]
        [Tooltip("Her hand closes round the can.")]
        [SerializeField] float grab = 41f / 30f;
        [Tooltip("She lets it fall into the bin.")]
        [SerializeField] float letGo = 132f / 30f;
        [SerializeField] float clapStart = 5.6f;
        [Tooltip("She turns to the player.")]
        [SerializeField] float turnStart = 9.3f;
        [Tooltip("Her last line comes.")]
        [SerializeField] float end = 12.2f;
        [Tooltip("The seconds of the clap when the palms meet.")]
        [SerializeField] float[] claps = { 0.8f, 1.7f, 2.6f, 3.5f };
        [Tooltip("The clap goes back to this second at its end, after Clap Length.")]
        [SerializeField] float clapLoopFrom = 0.8f, clapLength = 4.4f;

        Vector3 canPlace, holdPlace;
        Quaternion canTurn, holdTurn, lidShut;
        Transform canParent;
        bool ready, held, dropped;
        float before;

        public Transform ClapPlace => clapPlace;
        public float ClapStart => clapStart;
        public float TurnStart => turnStart;
        public float End => end;
        public bool CanWasBinned => dropped;

        /// The can is picked up, falls into the bin; the player's palms meet.
        public event Action CanTaken, CanBinned, Clapped;

        void Awake() => Remember();

        void Remember()
        {
            if (ready) return;
            ready = true;
            canParent = can.parent;
            canPlace = can.localPosition;
            canTurn = can.localRotation;
            lidShut = lid.localRotation;
        }

        /// The can back on the ground, the bin shut and, outside the scene, gone.
        public void ResetThings(bool canShown, bool binShown)
        {
            Remember();
            foreach (var thing in onlyInScene) thing.SetActive(binShown);
            held = dropped = false;
            before = 0f;
            can.SetParent(canParent, false);
            can.SetLocalPositionAndRotation(canPlace, canTurn);
            can.gameObject.SetActive(canShown);
            lid.localRotation = lidShut;
        }

        /// Moves the lid and the can for this second of the scene. Call it after the figures' movements (LateUpdate).
        public void Show(float seconds)
        {
            lid.localRotation = Quaternion.AngleAxis(-lidDegrees.Evaluate(seconds), Vector3.right) * lidShut;
            if (!held && seconds >= grab)
            {
                held = true;
                can.SetParent(hand, true);
                CanTaken?.Invoke();
            }
            if (held && !dropped && seconds >= letGo)
            {
                dropped = true;
                can.SetParent(canParent, true);
                holdPlace = can.position;
                holdTurn = can.rotation;
            }
            if (dropped && can.gameObject.activeSelf)
            {
                var t = seconds - letGo;
                var y = holdPlace.y - 4.9f * t * t;
                var floor = transform.position.y + 0.12f;
                can.SetPositionAndRotation(new Vector3(holdPlace.x, Mathf.Max(y, floor), holdPlace.z),
                    Quaternion.AngleAxis(Mathf.Min(t, 0.43f) * 200f, transform.right) * holdTurn);
                if (y <= floor)
                {
                    can.gameObject.SetActive(false); // on the bottom of the bin, out of sight
                    CanBinned?.Invoke();
                }
            }
            foreach (var clap in claps)
                if (Passed(clap, ClapTime(before), ClapTime(seconds), clapLoopFrom)) Clapped?.Invoke();
            before = seconds;
        }

        /// Whether the clap's movement went past this moment since the last picture; `now` before `last`: it went back to
        /// `loopFrom`, which is a clap itself.
        public static bool Passed(float moment, float last, float now, float loopFrom) =>
            (now < last ? moment >= loopFrom : last < moment) && now >= moment;

        float ClapTime(float seconds)
        {
            var t = seconds - clapStart;
            return t <= clapLoopFrom ? t : clapLoopFrom + (t - clapLoopFrom) % (clapLength - clapLoopFrom);
        }

        /// The camera's place, look and field of view for this second. `still`: no camera movement (Reduce animations).
        public void Camera(float seconds, bool still, out Vector3 place, out Quaternion turn, out float fieldOfView)
        {
            var shot = shots[0];
            foreach (var s in shots)
                if (seconds >= s.at) shot = s;
            var w = still ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(shot.moveFrom, shot.moveTo, seconds));
            place = transform.TransformPoint(Vector3.Lerp(shot.fromPlace, shot.toPlace, w));
            var look = transform.TransformPoint(Vector3.Lerp(shot.fromLook, shot.toLook, w));
            turn = Quaternion.LookRotation(look - place, Vector3.up);
            fieldOfView = shot.fieldOfView;
        }
    }
}
