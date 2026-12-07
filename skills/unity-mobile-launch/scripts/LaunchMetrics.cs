using UnityEngine;

/// <summary>
/// Startup timing. Copy it anywhere under Assets; it starts itself before the first scene. Call <see cref="MarkInteractive"/> once when the first screen
/// accepts input (for example from the main menu's OnEnable after its content is loaded).
/// Logs "[Launch]" lines you can grep in logcat or the Xcode console, and on Android calls the activity's
/// reportFullyDrawn() so Android vitals can measure time to full display.
/// Times are from engine start (Time.realtimeSinceStartup), so they miss process start: use logcat
/// "Displayed" and Android vitals for the full cold-start time.
/// </summary>
public static class LaunchMetrics
{
    static bool firstFrameLogged, interactiveLogged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { firstFrameLogged = false; interactiveLogged = false; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LogEngineReady()
    {
        Debug.Log($"[Launch] engine ready at {Time.realtimeSinceStartup:F2} s");
        Application.onBeforeRender += LogFirstFrame;
    }

    static void LogFirstFrame()
    {
        if (firstFrameLogged) return;
        firstFrameLogged = true;
        Application.onBeforeRender -= LogFirstFrame;
        Debug.Log($"[Launch] first frame at {Time.realtimeSinceStartup:F2} s");
    }

    /// <summary>Call once when the player can act. Later calls are ignored.</summary>
    public static void MarkInteractive()
    {
        if (interactiveLogged) return;
        interactiveLogged = true;
        Debug.Log($"[Launch] interactive at {Time.realtimeSinceStartup:F2} s");
#if UNITY_ANDROID && !UNITY_EDITOR
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call("reportFullyDrawn");
#endif
    }
}
