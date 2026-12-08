# In-Game City Verification & Texture/Driving Repair Loop

`city_verify_run.ps1` is the automated end-to-end check for the PSP2/Vita3K build.

## Texture repair

`fix_city_textures.ps1` restores the known-good PSP2 import override from the
Fresh/Port project for every `Assets/Texture2D` texture outside the frozen main
menu GUID closure. The earlier `33`/`34` + 512 normalization compressed alpha
textures with PVRTC and made them look garbled in Vita3K; the reference project
uses uncompressed `RGBA32` (`4`) for alpha textures and `ETC_RGB4` (`34`) for
opaque textures at a 128 cap. Menu textures are explicitly preserved.

## What it does

1. Static checks before building:
   - every project GUID referenced by `Assets/City.unity` resolves to an asset `.meta`
   - City collider/spawn/road counts match the full new City scene shape
2. Injects a temporary `CityVerifyProbe.cs` into `Assets/Scripts/Assembly-CSharp`.
3. Runs `final_build_check.ps1` (Unity PSP2 build + VPK gate).
4. Installs the instrumented VPK into Vita3K, captures stdout/stderr, and drives the real menu:
   - Multiplayer -> Host Game -> Host
5. Waits for `City` to load and for `bs._Player` to spawn.
6. Holds `W + D` for several seconds and samples world position, rigidbody speed,
   collider count, renderer count, missing materials/shaders, and `Time.timeScale`.
7. Saves `build/city_spawn.png` and `build/city_driving.png`.
8. Asserts:
   - scene is `City`, level index is the City build index
   - position changes by at least 1 world unit and speed reaches at least 0.25
   - zero missing materials/shaders and `Time.timeScale >= 0.5`
   - zero Vita console/404/shader/material errors
   - zero magenta/pink texture pixels in both screenshots
9. Removes the probe, deletes Unity's stale compile cache, rebuilds the clean VPK,
   asserts no `CityVerify` string leaked into it, reinstalls it, and leaves Vita3K
   running the clean build.

## Run

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File `
  'C:\Projects\TRP_New\Tools\CityVerify\city_verify_run.ps1' -DriveMs 6000
```

To debug a failed instrumented run without automatically restoring the clean build:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File `
  'C:\Projects\TRP_New\Tools\CityVerify\city_verify_run.ps1' -KeepProbe
```

The temporary probe writes `city_verify.txt` under Unity's `persistentDataPath`
inside the Vita3K `ux0` tree. It is never present in the final clean VPK.
