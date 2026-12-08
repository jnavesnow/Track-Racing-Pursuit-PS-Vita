param([Parameter(Mandatory=$true)][string]$Path)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$bmp = New-Object System.Drawing.Bitmap $Path
$w = $bmp.Width
$h = $bmp.Height
$magenta = 0
$nearMagenta = 0
$black = 0
$nearBlack = 0
for ($y = 0; $y -lt $h; $y++) {
  for ($x = 0; $x -lt $w; $x++) {
    $c = $bmp.GetPixel($x, $y)
    if ($c.R -ge 200 -and $c.B -ge 200 -and $c.G -le 80) { $magenta++ }
    elseif ($c.R -ge 150 -and $c.B -ge 150 -and $c.G -le 100 -and ($c.R - $c.G) -ge 70 -and ($c.B - $c.G) -ge 70) { $nearMagenta++ }
    if ([Math]::Max($c.R, [Math]::Max($c.G, $c.B)) -le 8) { $black++ }
    if (($c.R * 0.299 + $c.G * 0.587 + $c.B * 0.114) -lt 24) { $nearBlack++ }
  }
}
$total = $w * $h
"image=$($w)x$($h)"
"magenta=$magenta pct=$([math]::Round(100.0 * $magenta / $total, 4))"
"near_magenta=$nearMagenta pct=$([math]::Round(100.0 * $nearMagenta / $total, 4))"
"black=$black pct=$([math]::Round(100.0 * $black / $total, 4))"
"near_black=$nearBlack pct=$([math]::Round(100.0 * $nearBlack / $total, 4))"
$bmp.Dispose()
if ($magenta -gt 0 -or $nearMagenta -gt 0) { 'texture_status=FAIL' } else { 'texture_status=PASS' }
