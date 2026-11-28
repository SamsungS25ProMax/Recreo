using UnityEngine;
using UnityEngine.AI;

namespace Recreo.Town
{
    /// Walks the toy-like player figure (28 Nov 2026) without an Animator: its arms and legs are separate parts with
    /// their pivots at the shoulders and hips (BlenderSource/Characters/build_player.py), so each frame they swing
    /// forward and back with the agent's speed, arms against legs, and the body bobs a little on each step. Standing
    /// still, they ease back to rest. The swing axis is the line through both shoulders, worked out once, so it does not
    /// depend on how the model was imported.
    public class CharacterWalkMotion : MonoBehaviour
    {
        [Tooltip("The walking agent whose speed drives the swing.")]
        [SerializeField] NavMeshAgent agent;
        [SerializeField] Transform body;
        [SerializeField] Transform armLeft;
        [SerializeField] Transform armRight;
        [SerializeField] Transform legLeft;
        [SerializeField] Transform legRight;
        [Tooltip("Swing, step rate and bob (TownConfig). Empty = the defaults below.")]
        [SerializeField] Data.TownConfig config;
        [SerializeField] float swingDegrees = 30f;
        [SerializeField] float stepsPerMetre = 1.5f;
        [SerializeField] float bob = 0.035f;

        Quaternion armLeftRest, armRightRest, legLeftRest, legRightRest;
        Vector3 bodyRest;
        Vector3 axisArms, axisLegs;
        float phase, amount;
        bool ready;

        void Awake()
        {
            if (body == null || armLeft == null || armRight == null || legLeft == null || legRight == null) return;
            armLeftRest = armLeft.localRotation;
            armRightRest = armRight.localRotation;
            legLeftRest = legLeft.localRotation;
            legRightRest = legRight.localRotation;
            bodyRest = body.localPosition;
            // The line through both shoulders (and both hips), in the parts' parent space.
            axisArms = (armRight.localPosition - armLeft.localPosition).normalized;
            axisLegs = (legRight.localPosition - legLeft.localPosition).normalized;
            if (axisArms.sqrMagnitude < 0.5f) axisArms = Vector3.right;
            if (axisLegs.sqrMagnitude < 0.5f) axisLegs = Vector3.right;
            ready = true;
        }

        void LateUpdate()
        {
            if (!ready) return;
            var swing = config != null ? config.SwingDegrees : swingDegrees;
            var rate = config != null ? config.StepsPerMetre : stepsPerMetre;
            var lift = config != null ? config.Bob : bob;

            var speed = agent != null ? agent.velocity.magnitude : 0f;
            var top = agent != null && agent.speed > 0.01f ? agent.speed : 3f;
            amount = Mathf.MoveTowards(amount, Mathf.Clamp01(speed / top), Time.deltaTime * 4f);
            phase += speed * rate * Mathf.PI * Time.deltaTime;   // half a turn of the sine per step
            if (amount < 0.01f) phase = Mathf.MoveTowards(phase, Mathf.Round(phase / Mathf.PI) * Mathf.PI, Time.deltaTime * 3f);

            var s = Mathf.Sin(phase) * swing * amount;
            legLeft.localRotation = Quaternion.AngleAxis(s, axisLegs) * legLeftRest;
            legRight.localRotation = Quaternion.AngleAxis(-s, axisLegs) * legRightRest;
            armLeft.localRotation = Quaternion.AngleAxis(-s * 0.8f, axisArms) * armLeftRest;
            armRight.localRotation = Quaternion.AngleAxis(s * 0.8f, axisArms) * armRightRest;
            body.localPosition = bodyRest + Vector3.up * (Mathf.Abs(Mathf.Sin(phase)) * lift * amount);
        }
    }
}
