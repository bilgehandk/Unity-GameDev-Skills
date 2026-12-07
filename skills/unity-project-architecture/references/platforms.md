# Platforms

## Contents

- [Build Profiles](#build-profiles)
- [Platform code without #if everywhere](#platform-code-without-if-everywhere)
- [Assemblies per platform](#assemblies-per-platform)
- [Per-platform defaults](#per-platform-defaults)
- [Sources](#sources)

## Build Profiles

Unity 6 replaces the Build Settings window with **Build Profiles** (File → Build Profiles). A profile is an asset with its own platform, scene list, scripting define symbols and Player settings overrides.

- One profile per shipping target and flavour: `Android-Release`, `Android-Dev`, `iOS-Release`, `Windows-Steam`, `macOS`, `Linux-SteamDeck`.
- Put flavour differences in the profile's scripting defines (`STEAM`, `DEMO`, `CHEATS`), not in code edits before each build.
- Commit the profile assets. CI builds a named profile (Unity CLI or `BuildPipeline.BuildPlayer` with `BuildPlayerWithProfileOptions`, check the API for the project's version).
- 2022.3: there are no Build Profiles; use Build Settings plus a build script that sets defines and scenes per target.

## Platform code without #if everywhere

Keep platform branches at the edges, behind interfaces the game owns:

```csharp
public interface IPlatformServices
{
    string SaveDirectory { get; }
    bool SupportsQuit { get; }            // iOS apps don't quit themselves
    void OpenStorePage();
    void SetRichPresence(string status);   // no-op where unsupported
}

public static class Platform
{
    public static IPlatformServices Services { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Services = new AndroidServices();
#elif UNITY_IOS && !UNITY_EDITOR
        Services = new IosServices();
#elif STEAM
        Services = new SteamServices();
#else
        Services = new DefaultServices();
#endif
    }
}
```

- Gameplay calls `Platform.Services`, never `#if` itself. One `#if` block chooses the implementation.
- Prefer capability checks to platform checks where Unity has them: `Application.isMobilePlatform`, `SystemInfo.deviceType`, `Input`/`Touchscreen.current != null`, `SystemInfo.supportsComputeShaders`.
- `UNITY_EDITOR` guards Editor-only code. Test the player branch in a build, not only in the Editor.

## Assemblies per platform

- Put platform implementations in their own assembly definitions with **Include Platforms** set (Android only, iOS only) or a **Define Constraint** (`STEAM`). Code for other platforms isn't compiled at all, and third-party SDK references stay out of other builds.
- The main game assembly references only the interface assembly.

## Per-platform defaults

| Concern | Mobile | Desktop |
|---|---|---|
| Input | Touch, gamepad optional | Keyboard and mouse, gamepad |
| Quit | No quit button on iOS | Quit in the main menu |
| Settings | Few: sound, haptics, quality toggle | Full display and graphics page (`unity-desktop-settings`) |
| Saves | `persistentDataPath`, save on pause | `persistentDataPath`, save on quit too; Steam Cloud if used |
| Frame rate | `targetFrameRate` 30 or 60 | Vsync and a cap |

## Sources

- Unity: [Build Profiles](https://docs.unity3d.com/Manual/build-profiles.html), [Platform-dependent compilation](https://docs.unity3d.com/Manual/platform-dependent-compilation.html), [Assembly definition files](https://docs.unity.com/en-us/engine/6000.0/manual/programming-environment/script-compilation/assembly-definition-files.md), [Application.isMobilePlatform](https://docs.unity3d.com/ScriptReference/Application-isMobilePlatform.html)
- The interface pattern and the defaults table are common practice.
