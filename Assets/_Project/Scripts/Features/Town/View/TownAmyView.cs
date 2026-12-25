using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Unity.Cinemachine;
using UnityEngine;

namespace Recreo.Town
{
    /// Amy, the careless passer-by, in the walkable town (D129, 24 Dec 2026): she stands near her can and a bin once
    /// Level 3 is finished, with a paper chip over her. In the talk this moves both figures and the camera. Passive:
    /// TownController shows her and walks the player to her, TalkController runs the talk.
    public class TownAmyView : MonoBehaviour
    {
        const int LivePriority = 20; // over the town's own shot (10)

        [Tooltip("The area round her that a tap hits (a trigger on the Diorama3D layer).")]
        [SerializeField] Collider tapArea;
        [Tooltip("Her paper chip on the town screen.")]
        [SerializeField] TownSpotChipView chip;
        [Tooltip("Where the player stands to talk to her, facing her.")]
        [SerializeField] Transform standPoint;

        [Header("The talk")]
        [SerializeField] TalkFigureView amy;
        [SerializeField] TalkFigureView player;
        [SerializeField] TownPlayerView playerWalk;
        [SerializeField] AmyBinScene bin;
        [SerializeField] CinemachineCamera shot;
        [SerializeField] CinemachineBrain brain;
        [Tooltip("The camera's place while they talk.")]
        [SerializeField] Transform viewBoth;
        [Tooltip("The camera's place while the replies are shown (Amy in the middle, room on the right).")]
        [SerializeField] Transform viewReplies;
        [SerializeField] float fieldOfView = 29f;
        [Min(0f)] [SerializeField] float cameraSeconds = 0.9f;
        [Tooltip("The town's border fog, off while they talk: from close by, the sky's clouds show through it. Optional.")]
        [SerializeField] TownBorderFog borderFog;

        Transform amyBody;
        Vector3 amyPlace;
        Quaternion amyTurn;
        Transform view;
        Vector3 viewSpeed;
        bool talking, inBinScene, clapping, turned;
        bool asked; // the town has said whether she is here
        float seconds;

        public TownSpotChipView Chip => chip;
        public Vector3 StandPoint => standPoint.position;
        public bool Owns(Collider area) => area != null && area == tapArea;
        /// The scene at the bin is over: her last line can come.
        public bool BinSceneOver => inBinScene && seconds >= bin.End;

        // Saved switched on, so she can be seen and moved in the Editor; in the game the town decides (SetShown).
        void Start()
        {
            if (!asked) gameObject.SetActive(false);
        }

        void Awake()
        {
            amyBody = amy.transform;
            amyPlace = amyBody.localPosition;
            amyTurn = amyBody.localRotation;
            bin.CanTaken += () => EventBus<TalkMoment>.Publish(new TalkMoment(TalkMomentKind.CanTaken));
            bin.CanBinned += () => EventBus<TalkMoment>.Publish(new TalkMoment(TalkMomentKind.CanBinned));
            bin.Clapped += () => EventBus<TalkMoment>.Publish(new TalkMoment(TalkMomentKind.Clapped));
        }

        /// She is in the town, or not (before Level 3 is finished, and on the other menu screens).
        public void SetShown(bool on)
        {
            asked = true;
            if (gameObject.activeSelf != on) gameObject.SetActive(on);
            if (on && !talking) Wait();
        }

        // Standing about, headphones on.
        void Wait(bool atOnce = false)
        {
            amy.Enter();
            amy.Speaking = false;
            amy.Play("HappyIdle", atOnce);
            amy.SetFace((int)AmyFace.Smile, 0, 0, (int)AmyFace.Blink);
        }

        /// The player has reached her: both turn to each other and the camera comes close.
        public void BeginTalk()
        {
            talking = true;
            bin.ResetThings(true, false); // her can is on the ground (again)
            playerWalk.StandAt(standPoint);
            player.Enter();
            view = viewBoth;
            shot.transform.SetPositionAndRotation(viewBoth.position, viewBoth.rotation);
            SetFieldOfView(fieldOfView);
            Cut(MotionPreference.Reduced);
            shot.Priority = LivePriority;
            if (borderFog != null) borderFog.SetVisible(false);
        }

        /// Both take their movement and face for a line. `speaking`: the one who says it moves their mouth.
        public void Act(TalkLine line, bool speaking)
        {
            if (!inBinScene)
            {
                amy.Play(line.amyMove);
                player.Play(line.playerMove);
            }
            SetFace(line.amyFace);
            SetFace(line.playerFace);
            SetSpeaking(line, speaking);
        }

        public void SetSpeaking(TalkLine line, bool speaking)
        {
            amy.Speaking = speaking && !line.byPlayer;
            player.Speaking = speaking && line.byPlayer;
        }

        // The mouth pictures were drawn for a calm face; a strong one (laughing, shocked, annoyed) stays as it is.
        void SetFace(AmyFace face)
        {
            var (a, b) = face switch
            {
                AmyFace.Smile or AmyFace.Happy => (AmyFace.Talk, AmyFace.TalkWide),
                AmyFace.Whatever => (AmyFace.WhateverTalk, AmyFace.WhateverTalk),
                _ => (face, face),
            };
            var blinks = face is AmyFace.Smile or AmyFace.Think or AmyFace.Embarrassed or AmyFace.Sad;
            amy.SetFace((int)face, (int)a, (int)b, blinks ? (int)AmyFace.Blink : -1);
        }

        void SetFace(PlayerFace face)
        {
            var (a, b) = face switch
            {
                PlayerFace.Smile => (PlayerFace.Talk, PlayerFace.TalkWide),
                PlayerFace.Cool or PlayerFace.Ask or PlayerFace.Deadpan => (PlayerFace.Ask, PlayerFace.Ask),
                _ => (face, face),
            };
            var blinks = face is PlayerFace.Cool or PlayerFace.Ask or PlayerFace.Deadpan or PlayerFace.Stern;
            player.SetFace((int)face, (int)a, (int)b, blinks ? (int)PlayerFace.Blink : -1);
        }

        /// Makes room for the replies, or shows both.
        public void LookAtReplies(bool replies) => view = replies ? viewReplies : viewBoth;

        /// Cuts to the bin: she picks up her can and bins it, the player claps.
        public void StartBinScene()
        {
            inBinScene = true;
            clapping = turned = false;
            seconds = 0f;
            bin.ResetThings(true, true);
            amyBody.SetPositionAndRotation(bin.transform.position, bin.transform.rotation);
            amy.Speaking = player.Speaking = false;
            amy.Play("BinIt", true);
            SetFace(AmyFace.Embarrassed);
            playerWalk.StandAt(bin.ClapPlace, true);
            player.Play("Listen", true);
            SetFace(PlayerFace.Cool);
            PlaceBinCamera();
        }

        void LateUpdate()
        {
            if (!talking) return;
            if (!inBinScene)
            {
                var t = shot.transform;
                if (MotionPreference.Reduced) t.SetPositionAndRotation(view.position, view.rotation);
                else
                {
                    t.position = Vector3.SmoothDamp(t.position, view.position, ref viewSpeed, 0.25f);
                    t.rotation = Quaternion.Slerp(t.rotation, view.rotation, 1f - Mathf.Exp(-6f * Time.deltaTime));
                }
                return;
            }

            // her own movement keeps the time, so the lid and the can can't run ahead of her hands
            seconds = turned ? seconds + Time.deltaTime : amy.ClipTime;
            bin.Show(seconds);
            if (!turned) SetFace(seconds < 3.9f ? AmyFace.Embarrassed : seconds < 4.9f ? AmyFace.Think : AmyFace.Smile);
            if (!clapping && seconds >= bin.ClapStart)
            {
                clapping = true;
                player.Play("SlowClap");
                SetFace(PlayerFace.Smirk);
            }
            if (!turned && seconds >= bin.TurnStart)
            {
                turned = true;
                amy.Play("Annoyed");
                SetFace(AmyFace.Annoyed);
            }
            PlaceBinCamera();
        }

        void PlaceBinCamera()
        {
            bin.Camera(seconds, MotionPreference.Reduced, out var place, out var turn, out var fov);
            shot.transform.SetPositionAndRotation(place, turn);
            SetFieldOfView(fov);
        }

        void SetFieldOfView(float degrees)
        {
            var lens = shot.Lens;
            lens.FieldOfView = degrees;
            shot.Lens = lens;
        }

        void Cut(bool atOnce) => brain.DefaultBlend = atOnce
            ? new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f)
            : new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, cameraSeconds);

        /// Everything back as it was, wherever the talk stopped.
        public void EndTalk()
        {
            if (!talking) return;
            talking = false;
            var binned = inBinScene;
            var canGone = inBinScene && bin.CanWasBinned;
            inBinScene = false;
            Cut(binned || MotionPreference.Reduced); // they stand elsewhere after the bin: a cut hides the jump
            shot.Priority = 0;
            if (borderFog != null) borderFog.SetVisible(true); // TownInstaller hides it with the town screen
            bin.ResetThings(!canGone, false);
            amyBody.SetLocalPositionAndRotation(amyPlace, amyTurn);
            player.Leave();
            playerWalk.StopStanding(binned ? standPoint : null);
            Wait(binned);
        }
    }
}
