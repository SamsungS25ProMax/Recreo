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
        [Header("Footsteps (D99)")]
        [Tooltip("Soft footstep clip played in rhythm while walking. Optional.")]
        [SerializeField] AudioClip footstepClip;
        [SerializeField, Range(0f, 1f)] float footstepVolume = 0.30f;
        [SerializeField, Min(0.1f)] float stepInterval = 0.34f;

        bool moving;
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
            moving = true;
            WalkStarted?.Invoke(hit.position);
            return true;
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
