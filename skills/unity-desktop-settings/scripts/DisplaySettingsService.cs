using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Desktop display and graphics settings: load at boot, apply, and revert unconfirmed display changes.
/// Put one in the Boot scene. The options menu edits a copy from <see cref="Edit"/>, then calls
/// <see cref="ApplyDisplay"/> (starts the 15 s revert countdown) or <see cref="ApplyGraphics"/> (no countdown).
/// Render scale is pipeline-specific: assign <see cref="ApplyRenderScale"/> from your URP or HDRP code.
/// Requires Unity 2022.2+ for RefreshRate.
/// </summary>
public sealed class DisplaySettingsService : MonoBehaviour
{
    [Serializable]
    public sealed class Settings
    {
        public int version = 1;
        public int width, height;
        public uint refreshNumerator, refreshDenominator;
        public FullScreenMode mode = FullScreenMode.FullScreenWindow;
        public bool vsync = true;
        public int frameCap = -1;          // -1 = unlimited, used only when vsync is off
        public int qualityLevel = -1;      // -1 = keep the project default
        public float renderScale = 1f;

        public Settings Clone() => (Settings)MemberwiseClone();
    }

    public const float RevertSeconds = 15f;
    const string FileName = "display-settings.json";

    public static DisplaySettingsService Instance { get; private set; }

    /// <summary>Hook for the render pipeline, for example: s => urpAsset.renderScale = s.</summary>
    public static Action<float> ApplyRenderScale;

    /// <summary>Seconds left before an unconfirmed display change reverts; raised every frame while pending.</summary>
    public event Action<float> RevertCountdown;
    public event Action Reverted;

    public Settings Current { get; private set; }
    public bool IsPendingConfirm => pendingPrevious != null;

    Settings pendingPrevious;
    float revertAt;

    static string PathOnDisk => Path.Combine(Application.persistentDataPath, FileName);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance = null; ApplyRenderScale = null; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Current = Load() ?? FirstLaunchDefaults();
        ApplyAll(Current);
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    void Update()
    {
        if (pendingPrevious == null) return;
        float left = revertAt - Time.unscaledTime;
        if (left > 0f) { RevertCountdown?.Invoke(left); return; }
        var previous = pendingPrevious;
        pendingPrevious = null;
        Current = previous;
        ApplyAll(previous);
        Reverted?.Invoke();
    }

    /// <summary>A copy for the menu to edit without touching the live settings.</summary>
    public Settings Edit() => Current.Clone();

    /// <summary>Applies mode, resolution and refresh rate, then waits for <see cref="ConfirmDisplay"/>.</summary>
    public void ApplyDisplay(Settings next)
    {
        pendingPrevious ??= Current.Clone();
        Current = next.Clone();
        ApplyAll(Current);
        revertAt = Time.unscaledTime + RevertSeconds;
    }

    public void ConfirmDisplay()
    {
        pendingPrevious = null;
        Save(Current);
    }

    /// <summary>Applies vsync, frame cap, quality and render scale, and saves at once.</summary>
    public void ApplyGraphics(Settings next)
    {
        var keepDisplay = Current;
        Current = next.Clone();
        Current.width = keepDisplay.width; Current.height = keepDisplay.height; Current.mode = keepDisplay.mode;
        Current.refreshNumerator = keepDisplay.refreshNumerator; Current.refreshDenominator = keepDisplay.refreshDenominator;
        ApplyGraphicsOnly(Current);
        if (pendingPrevious == null) Save(Current);
    }

    /// <summary>Unique width x height pairs, largest first.</summary>
    public static List<Vector2Int> ResolutionList()
    {
        var sizes = new List<Vector2Int>();
        foreach (var r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (!sizes.Contains(size)) sizes.Add(size);
        }
        sizes.Sort((a, b) => (b.x * b.y).CompareTo(a.x * a.y));
        return sizes;
    }

    /// <summary>Refresh rates the monitor reports for one resolution, highest first.</summary>
    public static List<RefreshRate> RefreshRatesFor(int width, int height)
    {
        var rates = new List<RefreshRate>();
        foreach (var r in Screen.resolutions)
            if (r.width == width && r.height == height && !rates.Exists(x => x.Equals(r.refreshRateRatio)))
                rates.Add(r.refreshRateRatio);
        rates.Sort((a, b) => b.value.CompareTo(a.value));
        return rates;
    }

    static void ApplyAll(Settings s)
    {
        var mode = s.mode;
        if (mode == FullScreenMode.ExclusiveFullScreen && Application.platform != RuntimePlatform.WindowsPlayer)
            mode = FullScreenMode.FullScreenWindow;
        var rate = new RefreshRate { numerator = s.refreshNumerator, denominator = s.refreshDenominator };
        if (s.refreshDenominator == 0) rate = Screen.currentResolution.refreshRateRatio;
        Screen.SetResolution(s.width, s.height, mode, rate);
        ApplyGraphicsOnly(s);
    }

    static void ApplyGraphicsOnly(Settings s)
    {
        if (s.qualityLevel >= 0 && s.qualityLevel < QualitySettings.names.Length && s.qualityLevel != QualitySettings.GetQualityLevel())
            QualitySettings.SetQualityLevel(s.qualityLevel, true);
        // Re-apply after the quality level, which can change vsync.
        QualitySettings.vSyncCount = s.vsync ? 1 : 0;
        Application.targetFrameRate = s.vsync ? -1 : s.frameCap;
        ApplyRenderScale?.Invoke(Mathf.Clamp(s.renderScale, 0.5f, 1f));
    }

    static Settings FirstLaunchDefaults()
    {
        var native = Screen.currentResolution;
        return new Settings
        {
            width = native.width,
            height = native.height,
            refreshNumerator = native.refreshRateRatio.numerator,
            refreshDenominator = native.refreshRateRatio.denominator,
            mode = FullScreenMode.FullScreenWindow,
            vsync = true,
            qualityLevel = QualitySettings.GetQualityLevel(),
        };
    }

    static Settings Load()
    {
        try
        {
            if (!File.Exists(PathOnDisk)) return null;
            var s = JsonUtility.FromJson<Settings>(File.ReadAllText(PathOnDisk));
            // Migrations go here when version changes.
            return s != null && s.width > 0 && s.height > 0 ? s : null;
        }
        catch (Exception e) { Debug.LogWarning($"Display settings unreadable, using defaults: {e.Message}"); return null; }
    }

    static void Save(Settings s)
    {
        string tmp = PathOnDisk + ".tmp";
        File.WriteAllText(tmp, JsonUtility.ToJson(s, true));
        if (File.Exists(PathOnDisk)) File.Replace(tmp, PathOnDisk, null);
        else File.Move(tmp, PathOnDisk);
    }
}
