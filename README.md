# Track Racing Pursuit (PS Vita)

PS Vita port of Track Racing Online / Pursuit, built with Unity 2017.4.2f2 (PSP2 target, IL2CPP, .NET 4.x).

The installable VPK is attached to the GitHub Release **Track Racing Pursuit (PS Vita)**.

## Install
1. Copy `TrackRacingOnline_Vita.vpk` to the Vita (requires HENkaku/Ensō + VitaShell).
2. Install it from VitaShell. The bubble is named **Track Racing**.

## Controls (in race)
| Button | Action |
| --- | --- |
| Cross | Accelerate |
| Square | Brake / reverse |
| Triangle | Handbrake |
| Left stick | Steer |
| L | Nitro |
| R | Machine gun |
| Circle | Rocket |
| Select (tap) | Change camera |
| Select (hold) | Flip / reset car |
| Start | Menu (scoreboard, chat, settings) |

## Settings
- **Car Physics:** New or Classic (drift) handling.
- **Grip:** 50%–150% traction multiplier for either mode.
- **Game Speed:** 50%–200%. It is stored on the room, so everyone in the room runs at the host's speed.

## Vita-specific fixes
- Socket layer (`Tools/VitaSockets`, `Assets/Plugins/VitaSockets.dll`) plus a patched `Photon3Unity3D.dll`. These handle the Vita's non-blocking connect, a receive that blocks sends, and broken socket timeouts.
- `WebReq`: a raw-socket HTTP client in place of WWW/UnityWebRequest on the Vita.
- Photon region selection fixes. Unknown regions are skipped, regions are pinged on a fresh install, and pinging has a time limit.
- `DateTime.Now` does not advance on the Vita, so timers use a Stopwatch and the anti-speed-hack check is disabled there.
- `ux0:data/ABCD12345/net_log.txt` records network diagnostics.

## Build
`Unity.exe -batchmode -nographics -quit -projectPath <this folder> -buildTarget PSP2 -executeMethod AutoBuilder.BuildVita`, then package the build with UnityTools into a VPK.

See `COLLISION_BIBLE.md` for engineering notes.
