# TRP City PSP2/Vita3K Collision Bible

Living log of ground-collision investigation for the City-only Vita build.  
**Do not treat hypotheses as facts.** Record evidence, setup, and outcome for every test.

## Menu focus / Host flow 2026-12-07

- **Symptom:** "cannot select Host" in the multiplayer Host flow (Training worked).
- **Verified in Vita3K** (Tools/CityVerify/HostFlowProbe_readonly.cs.txt, host_flow log):
  Multiplayer -> Host Game 3D button -> Next -> Host all fire correctly.
- **Real bug 1 (Window.cs):** IMGUI focus rects were recorded in local
  window/scroll-view space but the yellow highlight and the cursor snap used
  them as screen positions, so the box and cursor sat ~160px above/left of
  the selected control (e.g. highlight on the "Step 2" title while Host was
  selected). Fix: `focusTopRects` (GUIToScreenPoint - top-level origin) used
  for snap/hover/highlight; highlight drawn after EndArea. `focusRects` stays
  local for IsFocusedControl.
- **Real bug 2 (Window.cs):** first repaint of a new window still uses the
  previous window's layout size, so the initial snap hit the wrong control
  (Life slider instead of Next). `focusSnapPending` is now a counter (4 repaints).
- **Bug 3 (LoaderGui.SelectMapWindow):** online Host with no Photon connection
  called CreateRoom, failed silently and closed the window. Now shows
  "Not connected to the multiplayer server" (check is after EndHorizontal to keep
  IMGUI layout balanced). In Vita3K Photon never connects (retries ~3/s forever),
  so this message is the expected result there.
- Backups: round2/Window.cs.bak, round2/LoaderGui.cs.after_host_msg.

## ROUND 2 2026-12-07: ramps, audio, car body box, impact flicker

- **Empty collider meshes (ramps/hills/pillars had no collision).** AssetRipper could
  not recover the static-batched source meshes, so `Part_1..4.asset`, `Ground1..4.asset`,
  `Test_track.asset`, `Building_*.asset`, `Model.2.asset`, `Unity_Palm.asset`, `Ad*.asset`
  are 0-vertex. Every MeshCollider pointing at them was a no-op. The old "CollisionPort"
  objects only patched 41 of them; `Ground2` (the raised concrete/grass terrain, up to
  ~10 m), one `Part_4`, 11 poles, 11 palms and an Ad had nothing.
  Fix: each such collider now uses the GameObject's own extracted render mesh
  (`*_32xx_yy.asset`, local space, verified to coincide exactly with the matching
  CollisionPort transforms). 43 colliders in City, 43 in Cytrona. The 20 CollisionPorts that
  became exact duplicates are deactivated; the rest (extra poles/palms) stay.
  Script: `fix_empty_cols.py` (scratchpad). Original `Grass_0`/`Sand_0` physic materials
  restored on Ground2/Ground1.
  Vita3K: `MESHCOL_SUMMARY static_enabled=80 empty=0`; Ground2 raycast grid hits
  Ground2 first at 1543/5200 samples, 912 raised above road, max y 10.73.
- **Car body box (`coolboxdown`) was 2 x 2 m** instead of 1.639 x 4.736 m (x/z lost in
  the port). Front/rear ~1.4 m of each car had no body collision -> rams clip through.
  Restored x/z; the round-1 y change (clear of wheel rays) kept.
- **Audio:** `res.prefab` had all AudioClip[] entries nulled (35 refs: pickups, impacts,
  gear changes, prepare, kill callouts, debris, ricochet); police/revo/player prefabs and
  Explosion/OilExplosion/rocket had AudioSource clips nulled (`m_Resource` ->
  `m_audioClip` rename lost). All restored from the original export. All 72 `.ogg.meta`
  had Vorbis `quality: 0` (= 1%, crackly) -> set to 1. Note: the AudioClip metas are
  marked Hidden; write them in place (Python `open(..., "w")` fails on hidden files).
- **Impact flicker:** `MeshTest.Hit/Damage` rewrite the car mesh's vertex/colour buffers
  each hit. On PSP2: `mesh.MarkDynamic()` in `MeshTest.Start2`, and `Player.Hit` skips the
  full-mesh `Damage()` pass (debris still spawns). Not reproduced in the harness: confirm by
  play-testing police rams.
- Log of the round-2 Vita3K run: `Tools/CityVerify/round2_vita3k_log.txt`. Probe source
  (with round-2 diagnostics): `CityVerifyProbe_readonly_autopilot.cs.txt`; it
  self-bootstraps via RuntimeInitializeOnLoadMethod, so no Loader.cs hook is needed.
- Backups: `C:\Backups\TRP_New_collision_fix_20261207\round2\`.

### Vita in-race controls (2026-12-07)
One action per button (menus unchanged): Cross accelerate, Square brake/reverse,
Triangle handbrake, L nitro, R machine gun, Circle rocket, Select reset/flip, Start menu,
D-pad up camera, D-pad down scoreboard, D-pad left/right + left stick steer. No chat
button (it used to open on every Cross release). Implemented in
`InputManager.InitDict` (PSP2 overrides), `VitaInput` (Tab no longer -> R, M -> Start,
D-pad helpers, D-pad no longer drives throttle) and `Game.cs` (camera/scoreboard).
Old clashes removed: L = nitro+shoot+rocket, Cross = accel+gun+chat, Circle =
rocket+reset, Triangle = handbrake+camera, R+L = Photon stats overlay.

### Online / servers (2026-12-07)
- Probe: `Tools/CityVerify/NetVerifyProbe_readonly.cs.txt` (GET-only HTTP + Photon
  connect via `LoaderHud.ConnectForMultiplayer`). Copy into Assets to use; remove after.
- From Windows: Photon `ns.exitgames.com:4533` (TCP) and `kiskofa2006.serv00.net:443`
  reachable; API root returns 200. API cert chain: Let's Encrypt YR2 -> Root YR -> ISRG Root X1.
- **Vita3K here cannot test online.** No PS Vita firmware installed (vs0 empty):
  `Failed to read module file vs0:sys/external/libhttp.suprx`, stubbed sceHttp ->
  every WWW/UnityWebRequest fails in <40 ms ("Unknown Error"). DNS is stubbed
  (`Stubbed sceNetResolverCreate`), so Photon cannot resolve the name server and cycles
  regions (eu/asia fallback works as coded). Needs firmware in Vita3K and/or a real Vita.
- Retest with firmware installed (`Vita3K.exe --firmware C:\PSVITA\PSVUPDAT.PUP`):
  real `libhttp.suprx` now loads, but requests still fail instantly:
  `sceNetCtlInetGetInfo returned SCE_NET_CTL_ERROR_NOT_INITIALIZED`, and DNS is still
  `Stubbed sceNetResolverCreate`. Photon stays in ConnectingToNameServer/PeerCreated.
  Conclusion: this Vita3K build cannot verify online play; test on a real Vita.
- Real-Vita risk: stock firmware does not trust ISRG Root X1 -> HTTPS login/profile/chat/
  leaderboard likely fail without the iTLS-Enso plugin (or a plain-HTTP/alt-CA endpoint).
  Photon (TCP, no TLS) is unaffected.

## RESOLVED 2026-12-07: root causes and fix (read this first)

The "location-dependent Vita3K physics bug" from the grid map below was **not an
emulator bug**. It was scene data:

1. **`World/GameObject/bounds` (and `World (1)/GameObject/bounds`) had `m_Convex: 1`.**
   In the original AssetRipper export (`C:\Projects\TRP_Vita\...\City.unity`) it is
   non-convex: an invisible inward-facing shell around the map. Convex turns it into a
   **solid hull** spanning x -484..200, y -8..53, z -134..440, which encloses the whole
   playable City. WheelCollider rays and rigidbodies inside it fail. The grid map matches
   this exactly: only gi=0 at z=-220 (outside the hull, z < -134) grounded.
   The port had flipped **41** MeshColliders to convex. The original has **0**. All 41 are
   now `m_Convex: 0` again (none is on a Rigidbody, so non-convex is valid).
2. **`coolboxdown` overlapped the wheel suspension rays** (wheel-lab phases 8/18/19/22).
   It is resized in police/racer/revo prefabs with the same top and the bottom raised to
   car-local ~0.85, above every wheel anchor + radius (max ~0.82). It still blocks
   car/wall hits.
3. **The real ground is y = -2.6.** The original authors race-grid spawns at y=-1.60. The
   world limits, pickups and VitaGround all agree. `CityRoadSurfaceCollider` (top 0.54) was an
   invisible 3 m slab, and `RaceGridRoadTopCollider` (top -2.3) a 0.3 m ledge. Both are now
   `m_IsActive: 0`.
4. `Player.cs` workarounds removed: arcade fallback drive, the `y<0.74 -> 0.74` clamp in
   `FallCheck`, and the forced City spawn `y=0.96`. The `< -100` respawn is kept.

Verified in Vita3K (read-only probe + in-game autopilot, since keyboard injection fails
while Windows is locked; probe kept as `CityVerifyProbe_readonly_autopilot.cs.txt`):
- Spawn at y=-1.10, settling on VitaGround -2.6 with 4/4 wheels grounded.
- Real EVP drive to ~43 m/s, steering and a Test_track jump, landing on 4/4 wheels.
- Bot cop grounded throughout; before the fix it fell to -646.

Backups of the pre-fix files: `C:\Backups\TRP_New_collision_fix_20261207\`.

Harness note: `city_verify_run.ps1` depends on `%TEMP%\opencode\final_build_check.ps1` and
two `Loader.cs` snapshots, which no longer exist. It also overwrites `Loader.cs` from
them. The `.template` probe's FIXCAR block mutates cars at runtime (coolboxdown becomes a
trigger, extra wheels are disabled), so it cannot validate prefab changes.

## Environment / constraints
- Project: `C:\Projects\TRP_New` (Unity 2017-era project, PSP2 build via `AutoBuilder.BuildVita`).
- Runtime under test: Vita3K on Windows. Real PS Vita not yet confirmed.
- City loaded on PSP2 (`Loader`/PSP2 path loads City). Room `mpVersion=10`, `customProperties["map"]="City"`.
- Harness: `Tools\CityVerify\city_verify_run.ps1` (injects `CityVerifyProbe.cs`, builds VPK, installs to Vita3K, drives, captures screenshots/logs).
- Probe runtime log: `C:\Users\admin\AppData\Roaming\Vita3K\Vita3K\ux0\data\ABCD12345\city_verify.txt`.
- Existing workaround in code: `Player.cs` has PSP2 City arcade fallback drive and `FallCheck` clamp `y<0.74 -> y=0.74` (and spawn y 0.96). Comment says WheelCollider ground contacts inactive for City road surface on PSP2/Vita3K. Workaround masks real grounding.

## What the game wants (EVP)
- `EVP/VehicleController.UpdateSuspension`: `wd.grounded = wd.collider.GetGroundHit(out wd.hit)`. If grounded, computes suspension compression/downforce from WheelHit. If not, compression/downforce zero.
- `UpdateLocalFrame`: if not grounded, fakes hit at suspension rest and sets `wd.localRigForce = Vector2.zero`.
- `ComputeTireForces/ApplyTireForces`: tire forces applied only when grounded; otherwise tireSlip/tireForce/dragForce zero and no rigidbody tire force applied. Result: **no WheelCollider grounded => no EVP drive**.
- Probe observation uses `WheelCollider.GetGroundHit()` directly; any EVP-internal synthesis is invisible to this probe unless explicitly logged.

## Active player/car facts (police.prefab, observed)
- Active wheels from `cc.wheels`: 4 WheelColliders, layer 11, enabled, radius 0.3392724, suspDistance 0.2, mass 20, forceAppPointDistance 0, center ±0.12 local. Wheel GO local pos around `(-0.666,0.356,1.458)` etc under `ColliderWheels (1)` at local `(0,0.0715189,0)`.
- Vehicle Rigidbody: mass ~1380, COM ~(0,0.15,0.3), interpolation Interpolate, CD Discrete, freezeRot False.
- `coolboxdown` (only non-wheel body collider found): BoxCollider, layer 11, enabled, trigger false, material guid `9ad673d1853ea5d418915a48d61db640`, size `2,2,2`, center `(-0.0042588706,0.34753603,-0.02377987)`, GO local pos `(-0.005654,0.446693,0.03354)`, scale 1. Car-local bottom ~ -0.206, top ~1.794. **Overlaps wheel sweep** (wheel origin ~0.183, full sweep bottom ~ -0.356).
- Duplicate/extra WheelColliders observed under player hierarchy: 12 total WheelColliders; 4 disabled, 8 enabled; only 4 are `cc.wheels`. Extra enabled WheelColliders are merge residue/suspicious.
- Player spawn (City, PSP2): `SnapSpawnToGround` / `carSpawnPos.y=0.96f` in `Player.cs`. Probe saw spawn `19.236,0.954,87.648`.

## City ground facts
- `CityRoadSurfaceCollider`: BoxCollider layer 0, trigger false, GO at `(13,-15.46,87.5)`, scale `(19,16,9)`, size `(2,2,2)`. Effective top `-15.46 + 8 = -7.46`? Wait - check: box center at GO pos, size 2 scaled by 16 => 32, top = -15.46 + 16 = 0.54. Confirmed by probes: `CityRoadSurfaceCollider@0:0.54`.
- `VitaGround` box top observed at -2.6 in some logs; `RaceGridRoadTopCollider` top -2.3 (worsened driving when enabled broadly - do not re-enable broadly).
- Original mesh colliders: mostly non-convex MeshColliders; large combined/ground meshes have missing support under local spawn (mesh decode found no triangle hit at spawn except overhead triangle at y~1.83 filtered by SnapSpawnToGround). `bounds` overlaps are AABB/broad, not support surfaces.

## Wheel-lab evidence (isolated rig, Vita3K)
Setup: fresh GameObject + Rigidbody (1380, freezeRot true initially), one WheelCollider copied from active player params, substeps 1000/1/1. Placed at origin away from scene.

| Phase | Surface / body | Result |
|---|---|---|
| 0 box_thin_top0.54 | thin box top 0.54 | grounded True, hit box |
| 1 box_thick_top0.54 | thick box | grounded True |
| 2 convex_box_top0.54 | convex MeshCollider box | grounded True |
| 3 nonconvex_quad_top0.54 | non-convex quad | grounded True |
| 4 box_thin_top0.74 | top 0.74 | grounded True |
| 5 box_thin_top0.30 | top 0.30 | grounded True |
| 6 box_small_top0.54 | 2x0.2x2 | grounded True |
| 7 wheel_layer_src | wheel layer 11, no body box | grounded True |
| 8 bodybox same rb | layer 11, 2x2x2, local y 0.347536, top overlaps sweep | **grounded False**, sphere hit CityVerifyBodyBox |
| 9 scaled_box size1 | scaled like CityRoadSurfaceCollider but size 1 | grounded on VitaGround (missed top?) observed y -2.179 |
| 10 scaled_box size2 | scaled 19,16,9, box size 2, top 0.54 | grounded True |
| 11 scaled no layer 11 | wheel layer 0 | grounded True |
| 12-14 interp/COM | scaled box with interpolation/COM | grounded True |
| 15 free_rotation | freezeRot false | fell/tumbled, grounded False (stability issue) |
| 16 eight wheels | extra disabled wheels | grounded True |
| 17 free_rotation_eight_wheels | | grounded False/fell |
| 18 bodybox layer2 | same body box, layer 2 | **grounded False** |
| 19 bodybox ignore collision | IgnoreCollision wheel-body | **grounded False** |
| 20 bodybox raised | center y raised to 1.2 | grounded True |
| 21 bodybox thin | size y 0.5 | grounded True |
| 22 layer2+ignore | | **grounded False** |
| 23 bodybox trigger | isTrigger true | grounded True |
| 24 bodybox disabled | enabled false | grounded True |

**Inference:** WheelCollider ground detection in Vita3K can work on City-like box surfaces. A same-rigidbody body BoxCollider overlapping the wheel sweep blocks grounding. Making it non-blocking (trigger/disabled/raised/thin) restores grounding. Layer/IgnoreCollision alone did not.

## Active-car tests (Vita3K, City)

| Date/run | Change | Result | Notes |
|---|---|---|---|
| pre-fix baseline | original prefabs + Player fallback/clamp | harness PASS possible but wheels grounded False | fallback masks; car may clamp at 0.74 |
| city_fix_attempt1 | coolboxdown raised+shrink in prefabs + EVP synthesis | harness PASS, pos delta 7.35, max speed 10.04 but drive y ended -2.728 | wheels still grounded False; car fell through; low support removed by raised shape |
| city_fix_attempt2b | coolboxdown moved below wheel sweep (center -1.0,size 0.3) physical | drive fail delta 0.295, speed 1.205 | car stable at rbY 1.25 on body box; wheel origins 1.41, road 0.54, gap 0.87 beyond reach; no grounded |
| city_fix_attempt3 | coolboxdown trigger | drive fail delta 0.67, max speed 32.56, fell/tumbled | no physical support; wheels still grounded False; car fell through |
| reverted | prefab+EVP reverted to original | back to baseline | use as control |

## Current best understanding
- **Real blocker #1 (confirmed in lab):** body collider overlapping wheel sweep blocks `WheelCollider.GetGroundHit`.
- **Real blocker #2 (active car):** even with overlap removed, active car wheels did not ground in tests. Possible causes: duplicate enabled WheelColliders (12 total, 8 extra), wrong ride height/support, EVP/rigidbody interaction, Vita3K-specific WheelCollider behavior on active complex rig, or test confounds.
- **Not sufficient:** layer/IgnoreCollision-only, broad mesh convexing, texture-based collision.
- **Promising next experiments:** per-car underbody variants across spawned cars in same run; clean up extra WheelColliders; make body collider non-overlapping while preserving wheel-reachable ride height; log EVP-internal grounded state; test on real Vita.

## Test matrix template
For each run record:
- Build/VPK: path, time, clean/instrumented.
- Prefab/scene/code changes.
- Per-car: name, local/bot, variant, coolboxdown enabled/trigger/layer/center/size/goY, rbY, pos, speed, wheel grounded/hitY/hitName/effRay/exactRay/ray.
- Harness: verification, pos delta, max speed, drive pos, screenshots.
- Conclusion: what changed, what it implies, next variant.


## Run: city_matrix_prefabs1 (2026-12-02, instrumented)
- Prefabs: `police.prefab` coolboxdown `trigger=true, size 2,2,2, center 0,0.347536,-0.024`; `racer.prefab` `trigger=false, size 2,0.5,2, center 0,1.0,-0.024` (raised_thin); `revo.prefab` `enabled=false, size 2,2,2, center 0,0.353231,-0.024`.
- Harness: `verification PASS` visual/asset gates in earlier runs not fully reported here; drive failed `position_delta=0.244 max_speed=7.533 drive_pos=19.242,0.636,87.727`.
- Local player (racer, raised_thin): wheels grounded False, car tilted/falling (wheel y 1.6/-0.3 range), rbY ~0.18-0.58, speed ~7-8 but no useful forward delta. Body box still present (raised_thin) - not blocking sweep by shape, but car unstable/unsupported.
- Bot cop (police, trigger): fell through to rbY -646, speed 50.9, wheels grounded False. Trigger removed support; WheelColliders did not catch car.
- Inactive spawned bots: wheels active False, sprung 0, ray sees road at 0.54 but grounded False (expected inactive).

**Learning:** Removing blocker (trigger/disabled) does not make active WheelColliders ground on this Vita3K build. Raised_thin did not ground on active car either. Extra enabled WheelColliders still present on all cars (12 total). Car needs either working WheelCollider grounding or an alternative support at wheel-reachable ride height.


## Run: city_fix_extra_wc (2026-12-02, instrumented)
- Runtime probe fix applied after 3+ cars: set all `coolboxdown` to `isTrigger=true`, disabled extra WheelColliders not in `cc.wheels`.
- FIXCAR: local player `extraDisabled=4`; bots `extraDisabled=0`.
- Result: harness reported PASS `position_delta=24.157 max_speed=14.825 drive_pos=41.339,0.73,97.395` but this is consistent with **Player.cs PSP2 fallback+clamp masking**, not real WheelCollider grounding. Probe showed local car falling through (rbY -11.6) with all wheels `grounded=False`, `effRay=none exactRay=none ray=none`.
- **Learning:** Even with coolboxdown trigger + 4 extra WheelColliders disabled, active player wheels still do not report `GetGroundHit`. Blocker removal is necessary but not sufficient. Next isolate: compare active car wheel rig vs isolated wheel-lab (hierarchy, scale, parent transforms, rigidbody settings, WheelCollider config, EVP Update/FixedUpdate timing, multiple wheels on same RB).


## Run: city_carlabwheel (2026-12-02, instrumented)
- After FIXCAR (coolboxdown trigger on all cars, extra WCs disabled on local = 4), attached a clean `WheelCollider` as child of local car transform, same RB, copied radius/susp/mass/spring/friction from wheel 0, `ConfigureVehicleSubsteps(1000,1,1)`.
- CARLABWHEEL samples: all `grounded=False`.
  - i=0: originY 0.94, exactRay/ray `CityRoadSurfaceCollider@0:0.54`, effRay none (distance 0.40, effReach 0.402) - within full reach but **not grounded**.
  - i=1: originY 1.01, exactRay/ray road - within reach, not grounded.
  - i=2-7: car fell below road, no hits.
- Harness PASS `delta=9.347 max_speed=7.765 drive_pos y=-2.479` again matches fallback masking, not real grounding.

**Learning:** A clean WheelCollider on the same active car rigidbody, with no body-box blocker and extra WCs disabled, still does not `GetGroundHit` even when ray shows `CityRoadSurfaceCollider` within suspension reach. This strongly suggests the issue is not only the coolboxdown overlap or duplicate wheel objects; it is tied to the active car RB/complex rig/context in Vita3K (or an EVP/physics-state interaction), unlike the isolated lab rigidbody which grounded reliably.

## Next high-value experiments
1. **Isolate RB vs scene:** create clean lab RB+wheel at same world position/height as car, but not attached to car, in same scene - confirm it grounds. Then gradually copy car RB properties (mass, COM, interpolation, drag, velocity, freezeRot, attached colliders).
2. **Isolate car state:** on active car, disable all other wheel colliders, set RB velocity zero, freezeRotation true, place at controlled height above road, test clean attached wheel.
3. **Log EVP internal state:** add probe logging of `wd.grounded`, `wd.hit.collider`, `wd.downforce` from VehicleController (not just Unity GetGroundHit) to see if EVP synthesis/fallback paths behave differently.
4. **Per-car runtime matrix:** assign different runtime fixes per car (trigger/disabled/raised_thin/no-extra-wcs/freeze/clean-wheel-only) and log after settling window, so one run yields multiple data points.
5. **Real Vita check:** once a candidate fix shows real grounding in Vita3K, verify on hardware - do not assume Vita3K-only.


## Run: city_carmatrix2 (2026-12-02, instrumented)
- FIXCAR: coolboxdown trigger all cars, extra WCs disabled (local 4).
- Standalone clean RB+WheelCollider spawned at `22.24,0.92,87.65` (near car, over real CityRoadSurfaceCollider). i=0/i=1: ray hit `CityRoadSurfaceCollider@0:0.54`, within full reach, **grounded=False**; then fell through (rbY -55). 
- Clean CARLABWHEEL attached to local car RB: same pattern - ray saw road within reach, grounded False, then fell.
- Per-car matrix: local frozen/zeroed with trigger - wheels within effRay/exactRay reach of `CityRoadSurfaceCollider@0:0.54` but grounded False. Other bots showed similar no-ground/fall or inactive.
- Harness PASS again fallback-masked.

**Major clue:** Isolated wheel-lab previously grounded on lab-created BoxColliders (including scaled box mimicking CityRoadSurfaceCollider) at lab origin. But a clean standalone RB+WheelCollider at the actual City road location did **not** rest on/ground against the real scene `CityRoadSurfaceCollider` - it fell through. This suggests the real scene collider (BoxCollider layer 0, GO scale 19,16,9, size 2,2,2, static) may not be providing solid physics/WheelCollider contact in Vita3K, or there is a scene/collider property issue. Need to A/B: same-shape fresh box at same location vs real CityRoadSurfaceCollider; also test rigidbody cube resting.


## Run: city_ab_surface3 (2026-12-02, instrumented) - CRITICAL
Standalone clean RB+WheelCollider rigs (same params, freezeRot, mass 1380, single wheel):
- **STANDALONE3** at far origin `0,1.15,-220` on fresh box top 0.54: **grounded True** from i=2 onward, settled on `CityVerifyFreshRoadBox3`. Works.
- **STANDALONE1** at City area `22.24,0.91,87.65` on real `CityRoadSurfaceCollider` top 0.54: ray hit road, **grounded False**, fell through. Identical fall trajectory to S2.
- **STANDALONE2** at `25.24,0.91,117.65` (z outside CityRoadSurfaceCollider footprint) on fresh box top 0.54: ray hit `CityVerifyFreshRoadBox@0:0.54`, **grounded False**, fell through. **Identical Y trajectory to S1**.
- **STANDALONE4** at City area `29.24,5.60,87.65` on fresh box top 5.0: fell through box, never grounded.

**Learning:** WheelCollider grounding/support fails in the City playable area for both real scene colliders and freshly-created runtime colliders, but works at far-away origin. This points to a **location/scene-area dependent physics issue in Vita3K** (not specific to CityRoadSurfaceCollider asset, not just body overlap, not just car rig). Explains why active car and attached clean wheels never ground in City. Must map boundary, test other areas, and confirm on real PS Vita.


## Run: city_grid_map (2026-12-02, instrumented) - LOCATION MAPPING
8 identical clean RB+WheelCollider rigs, each on fresh 20x0.2x20 box top 0.54, same wheel params:
- gi=0 `0,1.15,-220`: **grounded True** (settled ~y 0.93-0.95, hit GridBox_0/lab surfaces).
- gi=1 `0,1.15,0`: fell through (-39 y by i5).
- gi=2 `100,1.15,100`: fell through.
- gi=3 `19.24,1.15,87.65` (car/City): fell through.
- gi=4 `19.24,1.15,117.65`: fell through.
- gi=5 `-200,1.15,100`: fell through.
- gi=6 `69.24,1.15,87.65`: fell through.
- gi=7 `0,1.15,220`: fell through.

**Learning:** Only the far -Z lab area grounded. All tested City/map/origin/positiveZ locations failed identically. This strongly indicates a **Vita3K physics coordinate/scene-area bug** affecting WheelCollider (and likely rigidbody contact) in most of the City world, not a TRP collider configuration issue. Next: sweep Z/X to find boundary; test same build behavior on real PS Vita.
