# Vita3K Visual Check

This folder is a persistent screenshot/OCR/report harness for the PSP2 build. It never modifies Unity assets; it captures the Vita3K game window, crops the 960x544 game area, records OCR/image metrics, and builds an HTML contact sheet you can open in a browser.

## Quick start

Open PowerShell in this folder and run a scripted session:

```powershell
.\session.ps1 -SessionName smoke_city -ClearExport -Steps @(
  'capture:boot',
  'wait:3',
  'capture:menu',
  'click:500,279',
  'wait:4',
  'capture:map_select',
  'click:642,389',
  'wait:40',
  'capture:gameplay',
  'key:X:1500',
  'wait:2',
  'capture:accel',
  'note:City gameplay after acceleration'
)
```

This writes:

```
sessions\smoke_city\report.html
sessions\smoke_city\01_boot.png
sessions\smoke_city\01_boot.game.png
sessions\smoke_city\01_boot.metrics.txt
sessions\smoke_city\manifest.tsv
sessions\smoke_city\export\   (copied Vita3K texture exports)
```

Open `report.html` to see every frame, the cropped game view, OCR text, image statistics, and exported textures.

## Input mapping

`send.ps1` / `key` steps use Vita3K's keyboard mapping:

- `X` Cross
- `C` Circle
- `Z` Square
- `V` Triangle
- `W/A/S/D` left stick
- `I/J/K/L` right stick
- `Q/E` L1/R1
- `U/O` L2/R2
- `ENTER` Start
- `RSHIFT` Select
- `{UP}/{DOWN}/{LEFT}/{RIGHT}` D-pad

Example sequence value: `W:2500;{LEFT}:200;X:1000`.

`click.ps1` / `click` steps take **game-area** coordinates (origin at the top-left of the 960x544 game image), not whole-window coordinates. The script adds the Vita3K window border offset automatically.

## Individual tools

- `capture.ps1 -OutputDir <dir> -Name <name>` — capture full window plus cropped game view.
- `send.ps1 -Sequence 'X:100;W:2000'` — focus game and send Vita keys.
- `click.ps1 -X 500 -Y 279` — focus game and click a game-area coordinate.
- `analyze.ps1 -Path <png> [-OutFile <txt>]` — OCR + image statistics.
- `diff_shot.ps1 -A <png> -B <png>` — changed-pixel percentage and regions.
- `ocr_boxes.ps1 -Path <png>` — OCR word bounding boxes in screenshot coordinates.
- `report.ps1 -SessionDir <dir>` — regenerate the HTML report.
- `inspect_exported_textures.ps1 <dir>` — summarize exported PNG/DDS files.

## Note on plan files

You can keep repeated test plans as plain text files and pass `-Plan .\plans\city_drive.txt`. Lines beginning with `#` are ignored.
