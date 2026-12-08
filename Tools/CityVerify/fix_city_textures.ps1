param([switch]$WhatIf)

$ErrorActionPreference = 'Stop'
$project = 'C:\Projects\TRP_New'
$assets = Join-Path $project 'Assets'
$reference = 'C:\Projects\TRP_Fresh\Assets'
$backupRoot = 'C:\Users\admin\AppData\Local\Temp\opencode'

function Get-MetaGuid([string]$path) {
    $text = [IO.File]::ReadAllText($path)
    if ($text -match '(?m)^guid: ([0-9a-f]{32})') { return $matches[1] }
    return $null
}

function Get-Psp2Block([string]$path) {
    $text = [IO.File]::ReadAllText($path)
    $nl = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }
    $lines = $text -split "`r?`n"
    $start = -1
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^  - buildTarget: PSP2\s*$') { $start = $i; break }
    }
    if ($start -lt 0) { return $null }
    $end = $start + 1
    while ($end -lt $lines.Count -and ($lines[$end] -match '^    ' -or $lines[$end] -match '^\s*$')) { $end++ }
    return [pscustomobject]@{ Lines = $lines[$start..($end - 1)]; Newline = $nl; Text = $text }
}

function Set-Psp2Block([string]$path, [string[]]$blockLines) {
    $info = Get-Psp2Block $path
    if ($null -eq $info) { throw "No PSP2 block in $path" }
    $text = [IO.File]::ReadAllText($path)
    $nl = $info.Newline
    $lines = $text -split "`r?`n"
    $start = -1
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^  - buildTarget: PSP2\s*$') { $start = $i; break }
    }
    $end = $start + 1
    while ($end -lt $lines.Count -and ($lines[$end] -match '^    ' -or $lines[$end] -match '^\s*$')) { $end++ }
    $newLines = @()
    $newLines += $lines[0..($start - 1)]
    $newLines += $blockLines
    $newLines += $lines[$end..($lines.Count - 1)]
    $item = Get-Item -LiteralPath $path -Force
    $originalAttributes = $item.Attributes
    try {
        $item.Attributes = $originalAttributes -band (-bnot ([IO.FileAttributes]::Hidden -bor [IO.FileAttributes]::ReadOnly))
        [IO.File]::WriteAllText($path, ($newLines -join $nl))
    } finally {
        $item.Refresh()
        $item.Attributes = $originalAttributes
    }
}

# Build the transitive GUID closure of the frozen menu scene so no menu texture
# import setting is ever changed.
$metaByGuid = @{}
foreach ($m in Get-ChildItem -LiteralPath $assets -Recurse -Force -Filter '*.meta') {
    $g = Get-MetaGuid $m.FullName
    if ($g) { $metaByGuid[$g] = $m.FullName }
}
$menuClosure = [System.Collections.Generic.HashSet[string]]::new()
$queue = [System.Collections.Generic.Queue[string]]::new()
function Add-GuidsFromFile([string]$p) {
    if (-not (Test-Path -LiteralPath $p)) { return }
    $ext = [IO.Path]::GetExtension($p).ToLowerInvariant()
    if ($ext -notin @('.unity', '.prefab', '.mat', '.asset', '.anim', '.controller')) { return }
    foreach ($match in [regex]::Matches([IO.File]::ReadAllText($p), 'guid: ([0-9a-f]{32})')) {
        [void]$queue.Enqueue($match.Groups[1].Value)
    }
}
Add-GuidsFromFile (Join-Path $assets '1.unity')
$iterations = 0
while ($queue.Count -gt 0 -and $iterations -lt 100000) {
    $iterations++
    $g = $queue.Dequeue()
    if (-not $menuClosure.Add($g)) { continue }
    if ($metaByGuid.ContainsKey($g)) {
        $meta = $metaByGuid[$g]
        Add-GuidsFromFile $meta.Substring(0, $meta.Length - 5)
    }
}

$backup = Join-Path $backupRoot ('city_texture_fix_' + (Get-Date -Format 'yyyyMMdd_HHmmss'))
if (-not $WhatIf) { [void](New-Item -ItemType Directory -Path $backup -Force) }

$refByGuid = @{}
foreach ($m in Get-ChildItem -LiteralPath (Join-Path $reference 'Texture2D') -Force -Filter '*.meta') {
    $g = Get-MetaGuid $m.FullName
    if ($g) { $refByGuid[$g] = $m.FullName }
}

$changed = 0
$skippedMenu = 0
$skippedNoRef = 0
foreach ($m in Get-ChildItem -LiteralPath (Join-Path $assets 'Texture2D') -Force -Filter '*.meta') {
    $g = Get-MetaGuid $m.FullName
    if (-not $g) { continue }
    if ($menuClosure.Contains($g)) {
        $skippedMenu++
        "menu_keep=$g $([IO.Path]::GetFileName($m.FullName))"
        continue
    }
    if (-not $refByGuid.ContainsKey($g)) {
        $skippedNoRef++
        continue
    }
    $refBlock = Get-Psp2Block $refByGuid[$g]
    if ($null -eq $refBlock) { $skippedNoRef++; continue }
    if (-not $WhatIf) {
        Copy-Item -LiteralPath $m.FullName -Destination (Join-Path $backup ([IO.Path]::GetFileName($m.FullName))) -Force
        Set-Psp2Block $m.FullName $refBlock.Lines
    }
    $fmtLine = @($refBlock.Lines | Where-Object { $_ -match '^\s+textureFormat:' } | Select-Object -First 1)
    $maxLine = @($refBlock.Lines | Where-Object { $_ -match '^\s+maxTextureSize:' } | Select-Object -First 1)
    $changed++
    "texture_fix=$g $($maxLine.Trim()) $($fmtLine.Trim()) $([IO.Path]::GetFileName($m.FullName))"
}

"menu_closure_guids=$($menuClosure.Count)"
"changed=$changed skipped_menu=$skippedMenu skipped_no_reference=$skippedNoRef"
if (-not $WhatIf) { "backup=$backup" }
