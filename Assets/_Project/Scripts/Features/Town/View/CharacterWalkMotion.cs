using UnityEngine;
using UnityEngine.AI;

namespace Recreo.Town
{
    /// Plays the player figure's clips (Player.fbx, D121): Run while the agent moves, at the pace that keeps the feet from
    /// sliding; Stand when they stop; and after a while without walking Idle, which puts the hands in the hoodie's pocket.
    /// On a bench (D126) one of three sitting clips: he sits down once, then the rest of the clip loops.
    public class CharacterWalkMotion : MonoBehaviour
    {
        const float ReachSeconds = 20f / 30f; // the start of Idle: hands into the pocket. The rest of it loops.
        const float SitDownSeconds = 1f;      // the same for the sitting clips
        public static readonly string[] SitClips = { "SitCool", "Sit", "SitLean" };

        [Tooltip("The walking agent whose speed drives the run.")]
        [SerializeField] NavMeshAgent agent;
        [Tooltip("The figure's Animation component, with the clips Run, Stand, Idle, Sit, SitCool and SitLean.")]
        [SerializeField] Animation clips;
        [Tooltip("Metres one cycle of Run covers (two steps). Printed by BlenderSource/Characters/build_player.py.")]
        [Min(0.1f)] [SerializeField] float stride = 2.16f;
        [Tooltip("Seconds to change between standing and running.")]
        [Min(0.01f)] [SerializeField] float blendSeconds = 0.15f;
        [Tooltip("Seconds of standing still before the hands go into the pocket.")]
        [Min(0f)] [SerializeField] float idleAfterSeconds = 6.5f;

        AnimationState run, stand, idle;
        AnimationState[] sits;
        float[] sitShares;
        int sitPose;
        float still, idleTime, idleShare, sitTime, sitShare;

        /// On a seat: set by TownPlayerView.
        public bool Sitting { get; set; }

        /// Another way to sit: for the next time, or at once when already seated.
        public void ChangeSitPose() => sitPose = (sitPose + 1) % SitClips.Length;

        /// The pace of a step that TownPlayerView makes itself, without the agent (to a seat).
        public float StepSpeed { get; set; }

        void Awake()
        {
            run = clips["Run"];
            stand = clips["Stand"];
            idle = clips["Idle"];
            sits = System.Array.ConvertAll(SitClips, name => clips[name]);
            sitShares = new float[sits.Length];
            run.weight = idle.weight = 0f;
            stand.weight = 1f;
            idle.speed = 0f; // its time is set below
            foreach (var sit in sits) sit.speed = sit.weight = 0f;
        }

        // Not in Awake: Unity switches the clips off each time the figure is hidden (D124).
        void OnEnable()
        {
            run.enabled = stand.enabled = idle.enabled = true;
            foreach (var sit in sits) sit.enabled = true;
        }

        void Update()
        {
            var speed = Mathf.Max(agent.velocity.magnitude, StepSpeed);
            StepSpeed = 0f;
            var walking = speed > 0.2f;
            var step = Time.deltaTime / blendSeconds;
            still = walking || Sitting ? 0f : still + Time.deltaTime;
            var away = still >= idleAfterSeconds;

            run.normalizedSpeed = speed / stride;
            run.weight = Mathf.MoveTowards(run.weight, walking ? 1f : 0f, step);
            idleShare = Mathf.MoveTowards(idleShare, away ? 1f : 0f, step);
            if (away) idleTime += Time.deltaTime;
            else if (idleShare <= 0f) idleTime = 0f;
            if (idleTime >= idle.length) idleTime -= idle.length - ReachSeconds;
            idle.time = idleTime;
            var settled = sitShare > 0f; // a change of pose blends only while he sits
            sitShare = Mathf.MoveTowards(sitShare, Sitting ? 1f : 0f, step / 2f);
            if (Sitting) sitTime += Time.deltaTime;
            else if (!settled) sitTime = 0f;
            if (sitTime >= sits[0].length) sitTime -= sits[0].length - SitDownSeconds;
            var sum = 0f;
            for (var i = 0; i < sits.Length; i++)
                sum += sitShares[i] = Mathf.MoveTowards(sitShares[i], i == sitPose ? 1f : 0f, settled ? step / 3f : 1f);
            for (var i = 0; i < sits.Length; i++)
            {
                sits[i].time = sitTime;
                sits[i].weight = sitShare * sitShares[i] / sum;
            }
            run.weight = Mathf.Min(run.weight, 1f - sitShare);
            var rest = 1f - run.weight - sitShare;
            idle.weight = rest * idleShare;
            stand.weight = rest * (1f - idleShare);
        }
    }
}
