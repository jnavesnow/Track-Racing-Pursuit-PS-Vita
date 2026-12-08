param(
    [switch]$SkipBuild,
    [switch]$UseExistingProbeBuild,
    [switch]$DirectCityLoad,
    [switch]$SkipSceneShape,
    [switch]$NoResetLibrary,
    [int]$DriveMs = 6000,
    [string]$SessionName = 'city_verify_auto',
    [switch]$KeepProbe
)
$ErrorActionPreference = 'Stop'

$project = 'C:\Projects\TRP_New'
$tools = Join-Path $project 'Tools'
$visual = Join-Path $tools 'VisualCheck'
$here = Join-Path $tools 'CityVerify'
$assets = Join-Path $project 'Assets\Scripts\Assembly-CSharp'
$probeDst = Join-Path $assets 'CityVerifyProbe.cs'
$metaDst = Join-Path $assets 'CityVerifyProbe.cs.meta'
$loaderSrc = Join-Path $assets 'Loader.cs'
$loaderClean = 'C:\Users\admin\AppData\Local\Temp\opencode\Loader.cs.before_probe_hook_20261127'
$loaderProbe = 'C:\Users\admin\AppData\Local\Temp\opencode\Loader.cs.with_probe_hook_20261127'
$buildDir = Join-Path $project 'build'
$spawnPng = Join-Path $buildDir 'city_spawn.png'
$drivePng = Join-Path $buildDir 'city_driving.png'
$sessionDir = Join-Path (Join-Path $visual 'sessions') $SessionName
$ux0 = 'C:\Users\admin\AppData\Roaming\Vita3K\Vita3K\ux0'
$app = Join-Path $ux0 'app\ABCD12345'
$vitaLog = 'C:\Vita3k\vita3k.log'
$vitaOut = Join-Path $env:TEMP 'city_verify_vita_stdout.log'
$vitaErr = Join-Path $env:TEMP 'city_verify_vita_stderr.log'
$vpk = Join-Path $project 'Builds\PSP2_Raw.vpk'
$library = Join-Path $project 'Library'
$finalCheck = 'C:\Users\admin\AppData\Local\Temp\opencode\final_build_check.ps1'
$probeInjected = $false

New-Item -ItemType Directory -Path $buildDir -Force | Out-Null
New-Item -ItemType Directory -Path $sessionDir -Force | Out-Null

function Stop-Vita {
    $p = Get-Process Vita3K -ErrorAction SilentlyContinue
    if ($p) { $p | Stop-Process -Force; Start-Sleep -Milliseconds 800 }
}

function Reset-Library {
    # Unity can keep a stale compile list after source files are added or removed.
    Remove-Item -LiteralPath $library -Recurse -Force -ErrorAction SilentlyContinue
}

function Install-App([bool]$testBuild) {
    Stop-Vita
    foreach ($root in @($ux0, 'C:\Vita3k', $env:TEMP)) {
        Get-ChildItem -LiteralPath $root -Recurse -Force -File -Filter 'city_verify.txt' -ErrorAction SilentlyContinue |
            Remove-Item -Force -ErrorAction SilentlyContinue
    }
    if (-not (Test-Path $vpk)) { throw "VPK missing: $vpk" }
    if (-not (Test-Path $app)) { New-Item -ItemType Directory -Path $app -Force | Out-Null }
    Get-ChildItem $app -Force | Where-Object { $_.Name -ne 'savedata' } | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory($vpk, $app)
    Clear-Content -LiteralPath $vitaLog -ErrorAction SilentlyContinue
    Clear-Content -LiteralPath $vitaOut -ErrorAction SilentlyContinue
    Clear-Content -LiteralPath $vitaErr -ErrorAction SilentlyContinue
    # Launch through WMI so Vita3K is detached from this shell. cmd.exe redirects
    # stdout/stderr to files for the console-error gate without giving Vita3K
    # inherited pipes from the automation shell (which caused fake hangs).
    $cmdLine = 'cmd.exe /d /c ""C:\Vita3k\Vita3K.exe" --frontend sdl -r ABCD12345 > "' + $vitaOut + '" 2> "' + $vitaErr + '""'
    Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{
        CommandLine = $cmdLine
        CurrentDirectory = 'C:\Vita3k'
    } | Out-Null
    Start-Sleep -Seconds 2
    if (-not (Get-Process Vita3K -ErrorAction SilentlyContinue)) { throw 'Vita3K did not start.' }
    "vita3k_launched test_build=$testBuild"
}

function Get-GameOcr {
    $captureOut = & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'capture.ps1') `
        -OutputDir $env:TEMP -Name 'city_verify_menu_state' -NoFocus
    $crop = ($captureOut | Where-Object { $_ -match '^crop=' } | Select-Object -First 1) -replace '^crop=', ''
    if (-not $crop -or -not (Test-Path $crop)) { return '' }
    return (& powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'ocr_boxes.ps1') -Path $crop | Out-String)
}

function Ensure-MainMenu {
    for ($i = 0; $i -lt 5; $i++) {
        $ocr = Get-GameOcr
        if ($ocr -match 'TRAINING|MULTI|LEADERBOARD' -and $ocr -notmatch 'Resume|Exit') {
            "menu_state=main_menu attempt=$($i + 1)"
            return
        }
        & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'send.ps1') -Sequence 'P:80' | Out-Null
        Start-Sleep -Seconds 2
    }
    throw 'Could not reach the main menu before launching City.'
}

function Find-ProbeLog {
    $log = @($ux0, 'C:\Vita3k', $env:TEMP) | ForEach-Object {
        Get-ChildItem -LiteralPath $_ -Recurse -Force -File -Filter 'city_verify.txt' -ErrorAction SilentlyContinue
    } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($log) { return $log.FullName }
    return $null
}

function Send-Keys([string]$sequence, [int]$gapMs = 120) {
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'send.ps1') -Sequence $sequence -GapMs $gapMs | Out-Null
}

function Capture-Step([string]$name) {
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'capture.ps1') -OutputDir $sessionDir -Name $name -NoFocus | Out-Null
}

function Wait-MenuState([string]$act, [int]$timeoutSec = 30, [int]$focus = -1) {
    $deadline = (Get-Date).AddSeconds($timeoutSec)
    while ((Get-Date) -lt $deadline) {
        $log = Find-ProbeLog
        if ($log) {
            $pattern = 'menu act=' + [regex]::Escape($act) + ' '
            if ($focus -ge 0) { $pattern += 'focus=' + $focus + ' count=' }
            $lines = @(Get-Content -LiteralPath $log -ErrorAction SilentlyContinue)
            if (@($lines | Where-Object { $_ -match $pattern }).Count -gt 0) { return $true }
        }
        Start-Sleep -Milliseconds 300
    }
    return $false
}

function Wait-ProbeScene([int]$timeoutSec = 90) {
    $deadline = (Get-Date).AddSeconds($timeoutSec)
    while ((Get-Date) -lt $deadline) {
        $log = Find-ProbeLog
        if ($log) {
            $hit = @(Select-String -LiteralPath $log -Pattern 'sample scene=City' -SimpleMatch -ErrorAction SilentlyContinue)
            if ($hit.Count -gt 0) { return $log }
        }
        Start-Sleep -Seconds 1
    }
    return $null
}

function Parse-Sample([string]$line) {
    $m = [regex]::Match($line, 'sample scene=(?<scene>\S+) level=(?<level>\d+) player=(?<player>\S+) pos=(?<x>-?\d+\.\d+),(?<y>-?\d+\.\d+),(?<z>-?\d+\.\d+) speed=(?<speed>-?\d+\.\d+) colliders=(?<colliders>\d+) renderers=(?<renderers>\d+) mat_missing=(?<mat>\d+) shader_missing=(?<shader>\d+).*?timescale=(?<timescale>-?\d+\.\d+)')
    if (-not $m.Success) { return $null }
    $untex = [regex]::Match($line, 'world_untextured=(\d+)')
    $audioCar = [regex]::Match($line, 'audio_car=(\d+)')
    $audioClips = [regex]::Match($line, 'audio_clip=(\d+)')
    $audioPlaying = [regex]::Match($line, 'audio_playing=(\d+)')
    $badUv = [regex]::Match($line, 'bad_uv_range=(\d+)')
    $badUvValue = if ($badUv.Success) { [int]$badUv.Groups[1].Value } else { -1 }
    $untexValue = if ($untex.Success) { [int]$untex.Groups[1].Value } else { -1 }
    $audioCarValue = if ($audioCar.Success) { [int]$audioCar.Groups[1].Value } else { -1 }
    $audioClipsValue = if ($audioClips.Success) { [int]$audioClips.Groups[1].Value } else { -1 }
    $audioPlayingValue = if ($audioPlaying.Success) { [int]$audioPlaying.Groups[1].Value } else { -1 }
    return [pscustomobject]@{
        Scene = $m.Groups['scene'].Value
        Level = [int]$m.Groups['level'].Value
        Player = $m.Groups['player'].Value
        X = [double]$m.Groups['x'].Value
        Y = [double]$m.Groups['y'].Value
        Z = [double]$m.Groups['z'].Value
        Speed = [double]$m.Groups['speed'].Value
        Colliders = [int]$m.Groups['colliders'].Value
        Renderers = [int]$m.Groups['renderers'].Value
        MatMissing = [int]$m.Groups['mat'].Value
        ShaderMissing = [int]$m.Groups['shader'].Value
        Timescale = [double]$m.Groups['timescale'].Value
        WorldUntextured = $untexValue
        BadUvRange = $badUvValue
        AudioCar = $audioCarValue
        AudioClips = $audioClipsValue
        AudioPlaying = $audioPlayingValue
        Raw = $line
    }
}

function Get-UnexpectedWorldUntextured([string]$log) {
    $allowed = @('Sprites-Default', 'UI/Default', 'Default UI Material')
    if (-not $log -or -not (Test-Path $log)) { return @() }
    return @(
        Select-String -LiteralPath $log -Pattern 'WORLDUNTEX ' | ForEach-Object {
            $match = [regex]::Match($_.Line, 'WORLDUNTEX go=(\S+) mat=(.*?) shader=')
            if ($match.Success -and $allowed -notcontains $match.Groups[2].Value) {
                $_.Line
            }
        }
    )
}

function Get-CitySamples([string]$log, [bool]$playerOnly = $true) {
    if (-not $log -or -not (Test-Path $log)) { return @() }
    return @(
        Get-Content -LiteralPath $log |
            Where-Object { $_ -match 'sample scene=City' -and (-not $playerOnly -or $_ -match 'player=True') } |
            ForEach-Object { Parse-Sample $_ } |
            Where-Object { $_ -ne $null }
    )
}

function Wait-PlayerSample([string]$log, [int]$timeoutSec = 60) {
    $deadline = (Get-Date).AddSeconds($timeoutSec)
    while ((Get-Date) -lt $deadline) {
        $samples = @(Get-CitySamples $log $true)
        if ($samples.Count -gt 0) { return $samples }
        Start-Sleep -Milliseconds 500
    }
    return @()
}

function Check-CityAssetReferences {
    $scene = Join-Path $project 'Assets\City.unity'
    $metaGuids = @{}
    foreach ($meta in Get-ChildItem -LiteralPath (Join-Path $project 'Assets') -Recurse -Force -Filter '*.meta') {
        $match = Select-String -LiteralPath $meta.FullName -Pattern '^guid: ([0-9a-f]{32})' | Select-Object -First 1
        if ($match) { $metaGuids[$match.Matches[0].Groups[1].Value] = $meta.FullName }
    }
    $refs = @(
        Select-String -LiteralPath $scene -Pattern 'guid: ([0-9a-f]{32})' -AllMatches |
            ForEach-Object { $_.Matches | ForEach-Object { $_.Groups[1].Value } } |
            Sort-Object -Unique
    )
    $missing = @($refs | Where-Object { $_ -notmatch '^0{16}' -and -not $metaGuids.ContainsKey($_) })
    "city_guid_refs=$($refs.Count)"
    "city_missing_guid_refs=$($missing.Count)"
    foreach ($g in $missing | Select-Object -First 20) { "city_missing_guid=$g" }
    if ($missing.Count -ne 0) { throw 'City has unresolved project GUID references.' }
}

function Check-RuntimePrefabMaterials {
    $rels = @('Resources\player.prefab', 'GameObject\Explosion.prefab', 'GameObject\rocket.prefab')
    $nullSlots = 0
    foreach ($rel in $rels) {
        $path = Join-Path $project (Join-Path 'Assets' $rel)
        $class = 0
        $inMaterials = $false
        foreach ($line in [IO.File]::ReadLines($path)) {
            if ($line -match '^--- !u!(\d+) &\d+') { $class = [int]$Matches[1]; $inMaterials = $false; continue }
            if ($line -match '^  m_Materials:\s*$') { $inMaterials = $true; continue }
            if ($inMaterials) {
                if ($line -match '^  - \{fileID: 0\}\s*$' -and $class -in @(23, 137, 199, 96, 120)) {
                    $nullSlots++
                    continue
                }
                if ($line -match '^  [^-]') { $inMaterials = $false }
            }
        }
    }
    "runtime_prefab_null_materials=$nullSlots"
    if ($nullSlots -ne 0) { throw 'Runtime prefabs contain null renderer material slots.' }
}

function Check-MenuFrozen {
    $expected = @{
        'Assets\1.unity' = 'ECE82B140EB100378A49292EE8F3796B8009FF1661FEF499E896B1B7614C715A'
        'Assets\AudioClip\Menu.ogg' = 'E29376F3FE57180FB3C92E447682248E2DBB26E5DE9D7FA37AF787405890C1D3'
        'Assets\Texture2D\Logo2_2 copy.png' = '5C464FF5AABDDF4A49640A10FC0FE8D230D2201992F8AD757226A0DFABA2D697'
    }
    foreach ($rel in $expected.Keys) {
        $path = Join-Path $project $rel
        if (-not (Test-Path -LiteralPath $path)) { throw "Frozen menu asset missing: $rel" }
        $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
        if ($actual -ne $expected[$rel]) { throw "Frozen menu asset changed: $rel" }
        "menu_frozen=$rel"
    }
}

function Check-CitySceneShape {
    $scene = Join-Path $project 'Assets\City.unity'
    $mesh = @(Select-String -LiteralPath $scene -Pattern 'MeshCollider:' -SimpleMatch).Count
    $convex = @(Select-String -LiteralPath $scene -Pattern 'm_Convex: 1' -SimpleMatch).Count
    $box = @(Select-String -LiteralPath $scene -Pattern 'BoxCollider:' -SimpleMatch).Count
    $capsule = @(Select-String -LiteralPath $scene -Pattern 'CapsuleCollider:' -SimpleMatch).Count
    $spawn = @(Select-String -LiteralPath $scene -Pattern 'eaabefcca2b283422ee16b6d2c32ec2b' -SimpleMatch).Count
    $road = @(Select-String -LiteralPath $scene -Pattern 'm_Name: Road' -SimpleMatch).Count
    $bounds = @(Select-String -LiteralPath $scene -Pattern 'm_Name: bounds' -SimpleMatch).Count
    $barrier = @(Select-String -LiteralPath $scene -Pattern 'm_Name: Prop-JerseyBarrier4x1' -SimpleMatch).Count

    # Empty mesh colliders were removed from the Vita scene because they are
    # inert but crashed the PSP2 physics loader. The full original City
    # collision set is now restored: surviving compact colliders keep their
    # original convex meshes, and each removed collider is ported back onto its
    # original GameObject using the matching restored suffix collision mesh.
    # A localized BoxCollider still supplies the race-grid top surface. No
    # renderer may have a null material slot.
    $nullMaterials = 0
    $inMaterials = $false
    foreach ($line in [IO.File]::ReadLines($scene)) {
        if ($line -match '^  m_Materials:\s*$') { $inMaterials = $true; continue }
        if ($inMaterials) {
            if ($line -match '^  - \{fileID: 0\}\s*$') { $nullMaterials++; continue }
            if ($line -match '^  [^-]') { $inMaterials = $false }
        }
    }

    "city_mesh_colliders=$mesh city_convex_colliders=$convex city_box_colliders=$box city_capsule_colliders=$capsule"
    "city_spawn_components=$spawn city_road_objects=$road city_bounds=$bounds city_barriers=$barrier city_null_materials=$nullMaterials"
    if ($mesh -ne 110 -or $convex -ne 41 -or $box -ne 119 -or $capsule -ne 24 -or $spawn -ne 67 -or $road -lt 2 -or $bounds -lt 2 -or $barrier -lt 12 -or $nullMaterials -ne 0) {
        throw 'City scene shape does not match the Vita-safe full City version.'
    }
}

try {
    Check-MenuFrozen
    Check-CityAssetReferences
    Check-RuntimePrefabMaterials
    if (-not $SkipSceneShape) { Check-CitySceneShape }

    if ($UseExistingProbeBuild) {
        if (-not (Test-Path -LiteralPath $vpk)) { throw "Instrumented VPK missing: $vpk" }
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = [IO.Compression.ZipFile]::OpenRead($vpk)
        try {
            $probeBytes = 0
            foreach ($entry in $zip.Entries) {
                if ($entry.Length -eq 0 -or $entry.FullName.EndsWith('/')) { continue }
                $stream = $entry.Open()
                $ms = New-Object IO.MemoryStream
                try {
                    $stream.CopyTo($ms)
                    $bytes = $ms.ToArray()
                    $text = [Text.Encoding]::ASCII.GetString($bytes)
                    if ($text.IndexOf('CityVerify', [StringComparison]::OrdinalIgnoreCase) -ge 0) { $probeBytes++ }
                } finally {
                    $ms.Dispose()
                    $stream.Dispose()
                }
            }
        } finally { $zip.Dispose() }
        if ($probeBytes -eq 0) { throw "VPK does not contain the instrumentation probe: $vpk" }
        $probeInjected = $true
        "probe_injected=existing_vpk probe_entries=$probeBytes"
    } elseif (-not $SkipBuild) {
        if (-not $NoResetLibrary) { Reset-Library }
        Copy-Item (Join-Path $here 'CityVerifyProbe.cs.template') $probeDst -Force
        Copy-Item (Join-Path $here 'CityVerifyProbe.cs.meta') $metaDst -Force
        if (-not (Test-Path -LiteralPath $loaderProbe)) { throw "Probe Loader backup missing: $loaderProbe" }
        Copy-Item -LiteralPath $loaderProbe $loaderSrc -Force
        $probeInjected = $true
        "probe_injected=true"
        $buildOut = & powershell -NoProfile -ExecutionPolicy Bypass -File $finalCheck 2>&1
        $buildOut | Where-Object { $_ -match 'build_exit=|errorCS=|AutoBuilder success|Missing script|Unknown shader channel count|Shader error|ShaderError|BuildOptions.None|vpk_scan:|final_vpk=' } | ForEach-Object { $_ }
        if ($LASTEXITCODE -ne 0) { throw "Test build failed with exit code $LASTEXITCODE." }
    }

    Install-App $true
    Start-Sleep -Seconds 12
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'set_window.ps1') -X 100 -Y 100 -Width 992 -Height 632 | Out-Null

    if ($DirectCityLoad) {
        $probeLog = Wait-ProbeScene 60
        if (-not $probeLog) { throw 'Direct City load did not produce a probe sample.' }
        "direct_probe_log=$probeLog"
        Get-Content -LiteralPath $probeLog |
            Where-Object { $_ -match 'sample scene=' } |
            Select-Object -Last 10 |
            ForEach-Object { $_ }
        return
    }

    Ensure-MainMenu

    # State-driven route verified from the runtime probe: the boot cursor plus
    # one Cross reaches SelectMapWindow (HostGameWindow can flash by between
    # probe samples). R1 x4 then focuses Host; Cross hosts and loads City.
    $plan = @(
        'send:X:80',
        'wait:menu act=SelectMapWindow',
        'send:E:120 x4 gap250',
        'wait:menu act=SelectMapWindow focus=4',
        'send:X:120'
    )
    $planPath = Join-Path $here 'city_verify_menu_plan.txt'
    $plan | Set-Content -LiteralPath $planPath -Encoding ASCII

    Capture-Step '00_main_menu'
    Send-Keys 'X:80'
    if (-not (Wait-MenuState 'SelectMapWindow' 40)) {
        Send-Keys 'X:120'
        if (-not (Wait-MenuState 'SelectMapWindow' 20)) { throw 'SelectMapWindow did not open.' }
    }
    "menu_state=select_map"
    Capture-Step '01_select_map'

    Send-Keys 'E:120;E:120;E:120;E:120' 250
    if (-not (Wait-MenuState 'SelectMapWindow' 20 4)) { throw 'Host focus was not reached.' }
    "menu_focus=host"
    Capture-Step '03_host_focused'

    Send-Keys 'X:120'
    $probeLog = Wait-ProbeScene 60
    if (-not $probeLog) {
        Send-Keys 'X:120'
        $probeLog = Wait-ProbeScene 20
    }
    if (-not $probeLog) { throw 'City did not load from the menu.' }
    "probe_log=$probeLog"

    $spawnSamples = @(Wait-PlayerSample $probeLog 60)
    if ($spawnSamples.Count -eq 0) { throw 'City loaded but no player/vehicle spawn was observed.' }
    $before = $spawnSamples | Select-Object -First 1
    "spawn_scene=$($before.Scene) spawn_level=$($before.Level) spawn_pos=$($before.X),$($before.Y),$($before.Z) spawn_speed=$($before.Speed) colliders=$($before.Colliders) renderers=$($before.Renderers)"
    if ($before.Y -gt 3.0 -or $before.Y -lt -4) { throw "City spawn outside road level: y=$($before.Y)" }
    $carLines = @(Get-Content -LiteralPath $probeLog | Where-Object { $_ -match '\] CAR ' } | Select-Object -First 12)
    $badCars = @()
    foreach ($carLine in $carLines) {
        if ($carLine -match 'pos=(-?[0-9.]+),(-?[0-9.]+),(-?[0-9.]+)') {
            $carY = [double]$Matches[2]
            if ($carY -gt 3 -or $carY -lt -6) { $badCars += $carLine }
        }
    }
    if ($badCars.Count -gt 0) { throw "City car spawned outside road level: $($badCars[0])" }
    $unexpectedWorld = @(Get-UnexpectedWorldUntextured $probeLog)
    "runtime_materials mat_missing=$($before.MatMissing) shader_missing=$($before.ShaderMissing) world_untextured=$($before.WorldUntextured) unexpected_world_untextured=$($unexpectedWorld.Count) bad_uv_range=$($before.BadUvRange) timescale=$($before.Timescale)"
    $unexpectedWorld | ForEach-Object { "unexpected_world_untextured=$_" }
    "runtime_audio audio_car=$($before.AudioCar) audio_clip=$($before.AudioClips) audio_playing=$($before.AudioPlaying)"
    if ($before.MatMissing -ne 0 -or $before.ShaderMissing -ne 0) { throw 'City has missing materials or shaders at runtime.' }
    if ($unexpectedWorld.Count -ne 0) { throw "City has unexpectedly untextured world materials: $($unexpectedWorld.Count)" }
    if ($before.BadUvRange -ne 0) { throw "City world meshes have corrupted UV ranges: $($before.BadUvRange)" }
    if ($before.AudioClips -lt 8 -or $before.AudioPlaying -lt 1) { throw 'Driving audio sources are not loaded and playing.' }
    if ($before.Timescale -lt 0.5) { throw 'Simulation is paused/stalled after menu transition.' }

    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'capture.ps1') -OutputDir $sessionDir -Name 'city_spawn' -NoFocus |
        ForEach-Object { $_ }
    $spawnCrop = Join-Path $sessionDir 'city_spawn.game.png'
    if (Test-Path $spawnCrop) { Copy-Item $spawnCrop $spawnPng -Force }

    # City can spawn behind a "press Cross" ready gate; a short tap is harmless
    # when no gate is present and is required when one is.
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'send.ps1') -Sequence 'X:80' | Out-Null
    Start-Sleep -Milliseconds 700

    # Capture a no-input settled frame so wheel/suspension contact can be checked
    # independently of the moving, held-throttle screenshot below.
    Start-Sleep -Milliseconds 2000
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $visual 'capture.ps1') -OutputDir $sessionDir -Name 'city_settled' -NoFocus |
        ForEach-Object { $_ }

    & (Join-Path $here 'hold_multi.ps1') -Keys @('W', 'D') -OutputDir $sessionDir -Name 'city_driving' -HoldMs $DriveMs -CaptureAtMs ([int]($DriveMs / 2)) |
        ForEach-Object { $_ }
    Start-Sleep -Seconds 1
    $driveCrop = Join-Path $sessionDir 'city_driving.game.png'
    if (Test-Path $driveCrop) { Copy-Item $driveCrop $drivePng -Force }

    $samples = @(Get-CitySamples $probeLog $true)
    $after = $samples | Select-Object -Last 1
    if ($null -eq $after) { throw 'Could not parse driving sample.' }
    $dx = $after.X - $before.X
    $dy = $after.Y - $before.Y
    $dz = $after.Z - $before.Z
    $distance = [math]::Sqrt($dx*$dx + $dy*$dy + $dz*$dz)
    $maxSpeed = ($samples | Measure-Object -Property Speed -Maximum).Maximum
    "drive_pos=$($after.X),$($after.Y),$($after.Z) drive_speed=$($after.Speed) max_speed=$maxSpeed"
    "position_delta=$([math]::Round($distance,3)) delta=$([math]::Round($dx,3)),$([math]::Round($dy,3)),$([math]::Round($dz,3))"
    if ($distance -lt 1.0) { throw "Vehicle position did not change enough: $distance" }
    if ($maxSpeed -lt 0.25) { throw "Vehicle speed did not change enough: $maxSpeed" }

    $assetErrors = @()
    foreach ($logPath in @($vitaLog, $vitaOut, $vitaErr)) {
        if (Test-Path $logPath) {
            $assetErrors += @(Select-String -LiteralPath $logPath -Pattern '404','failed to load','could not load','missing file','shader error','nullreference','texture.*error','material.*error' -CaseSensitive:$false)
        }
    }
    "vita_asset_errors=$($assetErrors.Count)"
    $assetErrors | Select-Object -First 20 | ForEach-Object { "vita_error=$($_.Line)" }

    foreach ($png in @($spawnPng, $drivePng)) {
        if (-not (Test-Path $png)) { throw "Screenshot missing: $png" }
        $checkOut = & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $here 'check_texture_screen.ps1') -Path $png
        $checkOut | ForEach-Object { $_ }
        if ($checkOut -match 'texture_status=FAIL') { throw "Broken texture pixels in $png" }
    }
    if ($assetErrors.Count -ne 0) { throw 'Console/asset errors detected.' }

    "verification=PASS scene=$($after.Scene) level=$($after.Level) samples=$($samples.Count)"
}
finally {
    if (($probeInjected -or (Test-Path -LiteralPath $probeDst)) -and -not $KeepProbe) {
        Remove-Item $probeDst -Force -ErrorAction SilentlyContinue
        Remove-Item $metaDst -Force -ErrorAction SilentlyContinue
        if (Test-Path -LiteralPath $loaderClean) {
            Copy-Item -LiteralPath $loaderClean $loaderSrc -Force
        } elseif ((Select-String -LiteralPath $loaderSrc -Pattern 'CityVerifyProbe' -SimpleMatch).Count -gt 0) {
            throw "Probe hook present in Loader.cs but clean backup missing: $loaderClean"
        }
        Reset-Library
        "probe_removed=true"
        $cleanOut = & powershell -NoProfile -ExecutionPolicy Bypass -File $finalCheck 2>&1
        $cleanOut | Where-Object { $_ -match 'build_exit=|errorCS=|AutoBuilder success|BuildOptions.None|vpk_cytrona_entries|vpk_scan:Cytrona|final_vpk=' } | ForEach-Object { $_ }
        if ($LASTEXITCODE -ne 0) { throw "Clean rebuild failed with exit code $LASTEXITCODE." }
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = [IO.Compression.ZipFile]::OpenRead($vpk)
        try {
            $probeHits = 0
            foreach ($entry in $zip.Entries) {
                if ($entry.Length -eq 0 -or $entry.FullName.EndsWith('/')) { continue }
                $stream = $entry.Open()
                $ms = New-Object IO.MemoryStream
                try {
                    $stream.CopyTo($ms)
                    $bytes = $ms.ToArray()
                    $text = [Text.Encoding]::ASCII.GetString($bytes)
                    if ($text.IndexOf('CityVerify', [StringComparison]::OrdinalIgnoreCase) -ge 0) { $probeHits++ }
                } finally {
                    $ms.Dispose()
                    $stream.Dispose()
                }
            }
            "vpk_scan:CityVerifyProbe=$probeHits"
            if ($probeHits -ne 0) { throw 'Test probe leaked into the clean VPK.' }
        } finally { $zip.Dispose() }
        Install-App $false
    }
}
