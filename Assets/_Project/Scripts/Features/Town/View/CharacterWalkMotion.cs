using UnityEngine;
using UnityEngine.AI;

namespace Recreo.Town
{
    /// Plays the player figure's clips (Player.fbx, D121): Run while the agent moves, at the pace that keeps the feet from
    /// sliding; Stand when they stop; and after a while without walking Idle, which puts the hands in the hoodie's pocket.
    public class CharacterWalkMotion : MonoBehaviour
    {
        const float ReachSeconds = 20f / 30f; // the start of Idle: hands into the pocket. The rest of it loops.

        [Tooltip("The walking agent whose speed drives the run.")]
        [SerializeField] NavMeshAgent agent;
        [Tooltip("The figure's Animation component, with the clips Run, Stand and Idle.")]
        [SerializeField] Animation clips;
        [Tooltip("Metres one cycle of Run covers (two steps). Printed by BlenderSource/Characters/build_player.py.")]
        [Min(0.1f)] [SerializeField] float stride = 2.16f;
        [Tooltip("Seconds to change between standing and running.")]
        [Min(0.01f)] [SerializeField] float blendSeconds = 0.15f;
        [Tooltip("Seconds of standing still before the hands go into the pocket.")]
        [Min(0f)] [SerializeField] float idleAfterSeconds = 6.5f;

        AnimationState run, stand, idle;
        float still, idleTime, idleShare;

        void Awake()
        {
            run = clips["Run"];
            stand = clips["Stand"];
            idle = clips["Idle"];
            run.weight = idle.weight = 0f;
            stand.weight = 1f;
            idle.speed = 0f; // its time is set below
        }

        // Not in Awake: Unity switches the clips off each time the figure is hidden (D124).
        void OnEnable() => run.enabled = stand.enabled = idle.enabled = true;

        void Update()
        {
            var speed = agent.velocity.magnitude;
            var walking = speed > 0.2f;
            var step = Time.deltaTime / blendSeconds;
            still = walking ? 0f : still + Time.deltaTime;
            var away = still >= idleAfterSeconds;

            run.normalizedSpeed = speed / stride;
            run.weight = Mathf.MoveTowards(run.weight, walking ? 1f : 0f, step);
            idleShare = Mathf.MoveTowards(idleShare, away ? 1f : 0f, step);
            if (away) idleTime += Time.deltaTime;
            else if (idleShare <= 0f) idleTime = 0f;
            if (idleTime >= idle.length) idleTime -= idle.length - ReachSeconds;
            idle.time = idleTime;
            idle.weight = (1f - run.weight) * idleShare;
            stand.weight = (1f - run.weight) * (1f - idleShare);
        }
    }
}
