# Size

## Contents

- [Read the build report first](#read-the-build-report-first)
- [Android packaging](#android-packaging)
- [Textures, audio and meshes](#textures-audio-and-meshes)
- [Code](#code)
- [Content delivery](#content-delivery)
- [iOS](#ios)
- [Sources](#sources)

## Read the build report first

After a build, the Editor log lists the largest assets and the share of textures, meshes, audio, shaders and scripts. In code, `BuildPipeline.BuildPlayer` returns a `BuildReport` with the same data. Fix the biggest category first; don't guess.

Track two numbers: the **download size** the store shows (compressed, per device) and the **installed size** on the device.

## Android packaging

- Google Play requires an Android App Bundle (AAB) for new apps: Build Settings → Build App Bundle. Play then serves each device only its architecture and assets.
- Target ARM64; add ARMv7 only if your audience still needs 32-bit devices. Each architecture adds its own copy of the engine and IL2CPP code.
- For an APK outside Play, use Split APKs by target architecture.

## Textures, audio and meshes

| Asset | Setting |
|---|---|
| Textures | ASTC (block size 6×6 for most, 4×4 for UI or text that must be sharp, 8×8 for large backgrounds). Max Size no larger than shown on screen. Mipmaps off for UI |
| Sprites | Sprite atlases, tight packing; no duplicate sprites in two atlases |
| Audio | Music: Vorbis, quality 50–70, Streaming. Short SFX: ADPCM or Vorbis, Decompress On Load. Force To Mono for SFX |
| Meshes | Mesh Compression, Read/Write off, strip unused vertex channels |
| Fonts | TMP dynamic atlases, or static atlases with only the characters you ship; fallback fonts per language instead of one giant atlas |

Override per platform in each importer, or with Presets so new imports match.

## Code

Managed Stripping Level Medium or High and unused built-in packages turned off reduce the IL2CPP binary (see [startup.md](startup.md#code-and-engine-size)). `il2cpp` build options for size (Faster smaller builds) trade some speed: measure.

## Content delivery

- **Play Asset Delivery:** move large, optional content (later levels, HD art) out of the base module into install-time, fast-follow or on-demand asset packs. Unity supports this for AAB builds through custom asset packs or Addressables (check the version's Manual for the setup).
- **Addressables with remote content:** host bundles on a CDN and download them after install, with a progress screen and a retry. Only for content the first session doesn't need.
- Don't move content the first session needs: the player waits for it on first launch.

## iOS

- The App Store thins apps per device automatically (slicing). Check the per-device size in App Store Connect after upload, or with an Ad Hoc export's App Thinning Size Report.
- On-Demand Resources serve optional content, much like Play Asset Delivery.

## Sources

- Unity: [Optimize distribution size (Android)](https://docs.unity3d.com/Manual/android-optimize-distribution-size), [Reducing iOS build size](https://docs.unity3d.com/Manual/iphone-playerSizeOptimization.html), [Texture compression formats](https://docs.unity3d.com/Manual/texture-compression-formats.html), [Audio clip import settings](https://docs.unity3d.com/Manual/class-AudioClip.html), [BuildReport](https://docs.unity3d.com/ScriptReference/Build.Reporting.BuildReport.html)
- Android: [Android App Bundles](https://developer.android.com/guide/app-bundle), [Play Asset Delivery](https://developer.android.com/guide/playcore/asset-delivery)
- Apple: [Reducing your app's size](https://developer.apple.com/documentation/xcode/reducing-your-app-s-size)
- The ASTC block sizes and audio quality values are common starting points, not Unity defaults. Check them visually on device.
