# Sustained performance

## Contents

- [Why it drops](#why-it-drops)
- [Adaptive Performance](#adaptive-performance)
- [Android game mode](#android-game-mode)
- [Frame-rate policy](#frame-rate-policy)
- [Soak test](#soak-test)
- [Device matrix](#device-matrix)
- [Sources](#sources)

## Why it drops

Phones throttle the CPU and GPU when they heat up. A game that uses the whole frame budget at start will lose frames once the device is warm, usually after several minutes. Keep the 65% budget from `unity-performance-profiling`, and lower cost before the system forces it.

## Adaptive Performance

The Adaptive Performance package reads thermal state and bottlenecks and can scale quality automatically. Install it with the provider for the target (Android via ADPF, Samsung devices via their provider). Then:

```csharp
using UnityEngine.AdaptivePerformance;

IAdaptivePerformance ap;
void Start()
{
    ap = Holder.Instance;
    if (ap == null || !ap.Active) return;
    ap.ThermalStatus.ThermalEvent += OnThermal;
}
void OnDestroy() { if (ap != null) ap.ThermalStatus.ThermalEvent -= OnThermal; }

void OnThermal(ThermalMetrics m)
{
    switch (m.WarningLevel)
    {
        case WarningLevel.NoWarning:          RestoreQuality(); break;
        case WarningLevel.ThrottlingImminent: LowerRenderScaleAndEffects(); break;
        case WarningLevel.Throttling:         Application.targetFrameRate = 30; LowerRenderScaleAndEffects(); break;
    }
}
```

- `ThermalMetrics.TemperatureLevel` gives a finer value; the warning level is enough for most games.
- The package's **Indexers and Scalers** can lower resolution, LOD, shadows and frame rate automatically. Enable the ones that suit the game, and check what each does to the look.
- Names and namespaces have moved between package versions (and into the engine in recent Unity 6 releases). Check the Manual for the project's version before copying code.

## Android game mode

On Android 13+, players choose a game mode per game. `AndroidGame.GameMode` returns `Unsupported`, `Standard`, `Performance` or `Battery`.

- **Battery:** cap at 30 fps, lower render scale and effects. Aim to run as long as possible.
- **Performance:** allow the higher preset.
- Read it at start and when the app resumes (`OnApplicationPause(false)`), since the player can change it from the system overlay.

## Frame-rate policy

- Pick a target per game type (30 for puzzle and idle, 60 for action) and per screen (30 or lower on static menus). See `unity-mobile-ui`.
- On high-refresh phones, 120 fps drains the battery fast. Offer it only as an option, off by default.
- Lowering render scale (URP Render Scale) usually saves more heat than lowering effects.

## Soak test

1. Charge to 80–100%, close other apps, unplug the charger, screen brightness fixed.
2. Play a representative loop for 10 minutes (20 for long-session games).
3. Log fps and the thermal warning level every 10 s (on screen or to a file).
4. Pass: the median fps in the last 2 minutes is within 10% of the first 2 minutes, and there are no stalls over 100 ms.

## Device matrix

At least one low-end Android phone (2–3 GB RAM, the oldest GPU you support), one mid-range Android, one older iPhone and one recent iPhone. Low-end Android is where most heat, memory and start-up problems show first.

## Sources

- Unity: [Adaptive Performance](https://docs.unity3d.com/Manual/adaptive-performance/introduction.html), [performance optimization strategies](https://docs.unity3d.com/Manual/adaptive-performance/performance-optimization-strategies.html), [track timing and thermal data](https://docs.unity3d.com/Manual/adaptive-performance/track-timing-thermal-data.html), [WarningLevel](https://docs.unity3d.com/ScriptReference/AdaptivePerformance.WarningLevel.html), [Optimize for user preferences (game mode)](https://docs.unity3d.com/Manual/android-optimize-for-user-preferences.html), [AndroidGameMode](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/android/androidgamemode.md)
- Android: [Game mode API](https://developer.android.com/games/optimize/adpf/gamemode/gamemode-api), [ADPF](https://developer.android.com/games/optimize/adpf)
- The soak-test steps and pass threshold are common practice, not a platform rule.
