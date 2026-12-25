#if DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Town;
using UnityEngine;

namespace Recreo.Systems
{
    /// Test builds only (D105): shows the frame time in the corner. Started with -bench it also runs through the menu, the
    /// town, Level 3 and Level 2 at each graphics level with no frame limit, writes the times to the log and quits. On an Android phone, over USB:
    /// adb shell am start -S -n com.recreo.game/com.unity3d.player.UnityPlayerGameActivity --ez bench true
    /// adb logcat -s Unity | grep BENCH
    /// With --es tries "name={json};name2={json}" it plays one level (--ei level 3) at High and 60 fps instead, and measures it once for each
    /// name with that json laid over DioramaConfig ("still" stops the 3D room's redraws): to find what a redraw costs.
    /// A phone's screen caps the frame rate, so the line also gives the processor's and the graphics chip's own times.
    public class FrameBench : MonoBehaviour
    {
        const float Seconds = 5f;
        float smooth;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            var go = new GameObject("FrameBench");
            DontDestroyOnLoad(go);
            var bench = go.AddComponent<FrameBench>();
            if (Asked()) bench.StartCoroutine(Tries() is { Length: > 0 } tries ? bench.RunTries(tries) : bench.Run());
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject Intent()
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            return activity.Call<AndroidJavaObject>("getIntent");
        }
#endif

        static bool Asked()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var intent = Intent();
            return intent.Call<bool>("getBooleanExtra", "bench", false);
#else
            return System.Environment.GetCommandLineArgs().Contains("-bench");
#endif
        }

        static string Tries()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var intent = Intent();
            return intent.Call<string>("getStringExtra", "tries");
#else
            return null;
#endif
        }

        IEnumerator RunTries(string tries)
        {
            yield return new WaitForSecondsRealtime(4f);
            var saved = GraphicsSetting.Level;
            GraphicsSetting.Apply(GraphicsLevel.High);
            var number = 3;
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var intent = Intent()) number = intent.Call<int>("getIntExtra", "level", 3);
#endif
            Services.Get<JourneyRoute>().EnterLevel(number - 1);
            Services.Get<ISceneLoader>().Load("Gameplay");
            yield return new WaitForSecondsRealtime(8f);
            var config = Resources.FindObjectsOfTypeAll<DioramaConfig>()[0];
            var original = JsonUtility.ToJson(config);
            foreach (var one in tries.Split(';'))
            {
                var parts = one.Split('=');
                JsonUtility.FromJsonOverwrite(original, config);
                if (parts.Length > 1) JsonUtility.FromJsonOverwrite(parts[1], config);
                foreach (var rig in FindObjectsByType<DioramaRig>(FindObjectsSortMode.None)) rig.enabled = parts[0] != "still";
                yield return Measure(GraphicsLevel.High, parts[0], 60);
            }
            GraphicsSetting.Apply(saved);
            Application.Quit();
        }

        void Update() => smooth = Mathf.Lerp(smooth, Time.unscaledDeltaTime, 0.05f);

        void OnGUI()
        {
            GUI.skin.label.fontSize = Mathf.Max(16, Screen.height / 40);
            GUI.Label(new Rect(Screen.width * 0.3f, 4, Screen.width * 0.6f, Screen.height / 12f),
                $"{smooth * 1000f:0.0} ms  {1f / Mathf.Max(0.0001f, smooth):0} fps  {GraphicsSetting.Level}  {SystemInfo.graphicsDeviceName}");
        }

        IEnumerator Run()
        {
            Application.runInBackground = true;
            Debug.Log($"BENCH device {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsMemorySize} MB, {Screen.width}x{Screen.height}");
            yield return new WaitForSecondsRealtime(4f);
            var saved = GraphicsSetting.Level;
            foreach (var level in new[] { GraphicsLevel.High, GraphicsLevel.Medium, GraphicsLevel.Low })
            {
                FindAnyObjectByType<MenuScreens>().ShowNow(MenuScreen.MainMenu);
                yield return Measure(level, "menu");
                FindAnyObjectByType<MenuScreens>().ShowNow(MenuScreen.Town);
                yield return Measure(level, "town");
                foreach (var index in new[] { 2, 1 })
                {
                    Services.Get<JourneyRoute>().EnterLevel(index);
                    Services.Get<ISceneLoader>().Load("Gameplay");
                    yield return new WaitForSecondsRealtime(5f); // the fade and the 3-2-1
                    yield return Measure(level, "level" + (index + 1));
                }
                Services.Get<ISceneLoader>().Load("MainMenu");
                yield return new WaitForSecondsRealtime(4f);
            }
            GraphicsSetting.Apply(saved);
            Application.Quit();
        }

        IEnumerator Measure(GraphicsLevel level, string where, int limit = 0)
        {
            GraphicsSetting.Apply(level);
            Application.targetFrameRate = limit > 0 ? limit : Application.isMobilePlatform ? 240 : -1; // -1 means 30 on a phone
            yield return new WaitForSecondsRealtime(1.5f);
            var times = new List<float>();
            var timing = new FrameTiming[1];
            double cpu = 0, gpu = 0, worstCpu = 0, worstGpu = 0;
            var timed = 0;
            for (var end = Time.realtimeSinceStartup + Seconds; Time.realtimeSinceStartup < end;)
            {
                yield return null;
                times.Add(Time.unscaledDeltaTime * 1000f);
                FrameTimingManager.CaptureFrameTimings();
                if (FrameTimingManager.GetLatestTimings(1, timing) == 0) continue;
                cpu += timing[0].cpuMainThreadFrameTime;
                gpu += timing[0].gpuFrameTime;
                worstCpu = System.Math.Max(worstCpu, timing[0].cpuMainThreadFrameTime);
                worstGpu = System.Math.Max(worstGpu, timing[0].gpuFrameTime);
                timed++;
            }
            times.Sort();
            Debug.Log($"BENCH {level,-6} {where,-7} average {times.Average():0.0} ms  ({1000f / times.Average():0} fps)  slowest 5% {times[(int)(times.Count * 0.95f)]:0.0} ms" +
                $"  main thread {cpu / Mathf.Max(1, timed):0.0} ms  graphics chip {gpu / Mathf.Max(1, timed):0.0} ms (0 = not reported)  worst {worstCpu:0.0} / {worstGpu:0.0} ms" +
                (limit > 0 ? $"  late frames {times.Count(t => t > 1500f / limit)} of {times.Count}" : ""));
        }
    }
}
#endif
