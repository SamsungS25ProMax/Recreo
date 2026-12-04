using Recreo.Core;
using Recreo.Data;
using Unity.Cinemachine;

namespace Recreo.Common
{
    /// The walking cameras' handheld wobble (D86, 3 Dec 2026, the developer's request: "make the player camera wobbly,
    /// like it is being handheld", on the tutorial's sky island and in the walkable town). Each walking shot carries a
    /// saved CinemachineBasicMultiChannelPerlin with Cinemachine's Handheld Normal Mild noise profile (added by the
    /// tools); this sets its strength from DioramaConfig → Handheld camera when the screen opens. Off, with Reduce
    /// animations on, or with no config: no wobble (gains at 0), so the camera is steady for players who need it.
    public static class HandheldCamera
    {
        /// Sets the shot's wobble. Returns false when the shot has no noise component (an older scene: rebuild it).
        public static bool Apply(CinemachineCamera shot, DioramaConfig config)
        {
            if (shot == null || !shot.TryGetComponent<CinemachineBasicMultiChannelPerlin>(out var noise)) return false;
            var on = config != null && config.HandheldCamera && !MotionPreference.Reduced;
            noise.AmplitudeGain = on ? config.HandheldAmplitude : 0f;
            noise.FrequencyGain = on ? config.HandheldFrequency : 0f;
            return true;
        }
    }
}
