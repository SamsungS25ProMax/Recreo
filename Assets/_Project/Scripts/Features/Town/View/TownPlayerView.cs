using System;
using Recreo.Core;
using UnityEngine;
using UnityEngine.AI;

namespace Recreo.Town
{
    /// The player's character in the walkable town (28 Nov 2026). Walks with Unity's NavMeshAgent over the town's baked
    /// walking area (TownWalk → NavMeshSurface), so it goes round bins, benches and trees by itself and can never leave
    /// the street. The town controller tells it where to go; it says when it has arrived.
    [RequireComponent(typeof(NavMeshAgent))]
    public class TownPlayerView : MonoBehaviour
    {
        [Tooltip("The agent on this object (walks the baked town NavMesh).")]
        [SerializeField] NavMeshAgent agent;
        [Tooltip("The figure's animation: told when to sit (D126).")]
        [SerializeField] CharacterWalkMotion motion;
        [Header("Footsteps (D99)")]
        [Tooltip("Soft footstep clip played in rhythm while walking. Optional.")]
        [SerializeField] AudioClip footstepClip;
        [SerializeField, Range(0f, 1f)] float footstepVolume = 0.30f;
        [SerializeField, Min(0.1f)] float stepInterval = 0.34f;

        bool moving;
        Transform seat;  // the seat they sit on, or are about to; it lies outside the walking area
        bool offWalk;    // on the seat or stepping back from it: this script moves the figure, not the agent
        Transform stand; // the talk with Amy holds them here (D129)
        float stepTimer;
        AudioSource stepSource;
        IAudioService audioService;

        /// Raised once when the player reaches the point it was sent to.
        public event Action Arrived;

        /// Raised when WalkTo has set off, with the point on the walking area the player is walking to (D84: the
        /// controller shows the click ripple there).
        public event Action<Vector3> WalkStarted;

        /// The player's position on the ground.
        public Vector3 Position => transform.position;

        /// How fast the player is walking now (metres per second).
        public float Speed => agent != null ? agent.velocity.magnitude : 0f;

        /// Whether the player sits on `place`, or is just sitting down there.
        public bool IsAt(Transform place) => seat != null && seat == place;

        /// Sitting now (not on the way to the seat).
        public bool Seated => motion != null && motion.Sitting;

        /// Another way to sit.
        public void ChangeSitPose()
        {
            if (motion != null) motion.ChangeSitPose();
        }

        public void Configure(float walkSpeed)
        {
            if (agent == null) return;
            agent.speed = walkSpeed;
            agent.acceleration = walkSpeed * 6f;
            agent.angularSpeed = 720f;
        }

        /// Puts the player on the walking area at once (no walk), facing `facing` when given.
        public void Place(Vector3 point, Vector3? facing = null)
        {
            if (agent == null) return;
            if (NavMesh.SamplePosition(point, out var hit, 3f, NavMesh.AllAreas)) point = hit.position;
            GetUp();
            offWalk = false;
            agent.updatePosition = true;
            agent.Warp(point);
            moving = false;
            if (facing.HasValue)
            {
                var flat = facing.Value - point;
                flat.y = 0f;
                if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
            }
        }

        /// Walks to the nearest reachable point to `point`. Returns false when there is no walking area near it.
        public bool WalkTo(Vector3 point)
        {
            if (agent == null || !agent.isOnNavMesh) return false;
            if (!NavMesh.SamplePosition(point, out var hit, 2.5f, NavMesh.AllAreas)) return false;
            if (!agent.SetDestination(hit.position)) return false;
            GetUp();
            moving = true;
            WalkStarted?.Invoke(hit.position);
            return true;
        }

        /// Steps back to the seat, turns round and sits down (D126). Call it on arrival in front of the seat, whose
        /// transform says where the feet go and which way to face. The next WalkTo or Place gets them up again.
        public void SitOn(Transform place)
        {
            if (agent == null || place == null) return;
            Stop();
            seat = place;
            offWalk = true;
            agent.updatePosition = agent.updateRotation = false;
        }

        /// Holds the player at a place, facing its way, until StopStanding (the talk with Amy, D129): the last steps on
        /// foot, or `atOnce`.
        public void StandAt(Transform place, bool atOnce = false)
        {
            if (agent == null || place == null) return;
            Stop();
            stand = place;
            agent.updatePosition = agent.updateRotation = false;
            if (atOnce) transform.SetPositionAndRotation(place.position, place.rotation);
        }

        /// Free to walk again, from where they are or from `place`.
        public void StopStanding(Transform place = null)
        {
            if (stand == null) return;
            stand = null;
            agent.updatePosition = agent.updateRotation = true;
            if (place != null) transform.rotation = place.rotation;
            Place(place != null ? place.position : transform.position);
        }

        void HoldStand()
        {
            var way = stand.position - transform.position;
            if (motion != null && way.magnitude > 0.1f) motion.StepSpeed = agent.speed * 0.6f;
            transform.position = Vector3.MoveTowards(transform.position, stand.position, agent.speed * 0.6f * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, stand.rotation, 540f * Time.deltaTime);
        }

        void GetUp()
        {
            if (Seated) ChangeSitPose(); // a different one next time
            seat = null;
            agent.updateRotation = true;
            if (motion != null) motion.Sitting = false;
        }

        // The last half metre to the seat, and back: the seat is not part of the walking area.
        void MoveOffWalk()
        {
            var to = seat != null ? seat.position : agent.nextPosition;
            var way = to - transform.position;
            // on the way back the agent is already walking on, so catch up with it
            transform.position = Vector3.MoveTowards(transform.position, to, agent.speed * (seat != null ? 0.6f : 1.6f) * Time.deltaTime);
            var there = way.magnitude < 0.02f;
            if (seat == null)
            {
                offWalk = !there;
                agent.updatePosition = there;
                return;
            }
            way.y = 0f;
            var look = there || way.sqrMagnitude < 0.0001f ? seat.rotation : Quaternion.LookRotation(way);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, 540f * Time.deltaTime);
            if (motion == null) return;
            motion.StepSpeed = there ? 0f : agent.speed * 0.6f;
            motion.Sitting = there && Quaternion.Angle(transform.rotation, seat.rotation) < 1f;
        }

        public void Stop()
        {
            if (agent != null && agent.isOnNavMesh) agent.ResetPath();
            moving = false;
        }

        void Update()
        {
            if (moving && footstepClip != null && Speed > 0.25f)
            {
                stepTimer -= Time.deltaTime;
                if (stepTimer <= 0f)
                {
                    PlayStep();
                    stepTimer = stepInterval;
                }
            }
            else stepTimer = 0.08f;

            if (stand != null)
            {
                HoldStand();
                return;
            }
            if (offWalk) MoveOffWalk();
            if (!moving || agent == null || agent.pathPending) return;
            if (agent.remainingDistance > agent.stoppingDistance + 0.05f) return;
            moving = false;
            Arrived?.Invoke();
        }

        void PlayStep()
        {
            if (audioService == null) Services.TryGet(out audioService);
            var vol = footstepVolume * (audioService != null ? audioService.SfxVolume : 1f);
            if (vol <= 0.001f) return;
            if (stepSource == null)
            {
                stepSource = gameObject.AddComponent<AudioSource>();
                stepSource.playOnAwake = false;
                stepSource.spatialBlend = 0f;
            }
            stepSource.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
            stepSource.PlayOneShot(footstepClip, vol);
        }

        void Reset() => agent = GetComponent<NavMeshAgent>();
    }
}
