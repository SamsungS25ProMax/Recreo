<#
D108 (16 Dec 2026): draws the layout guides for the crumpled cardboard UI.

Nano Banana 3 drew the first sheet A with every button 8-14 % too tall, so a text prompt alone does not keep the
proportions. Each guide is a picture the developer attaches in Google Flow beside the prompt: flat light-grey shapes
with the exact proportions of the game's pieces, on the flat magenta background, laid out as the prompt describes. The
prompt asks Nano Banana to redraw each shape as crumpled cardboard (or paper) without moving or resizing it.

Writes ArtSource/UI/D108/Layout_<name>.png. The prompts are in ArtSource/UI/D108_Cardboard_Prompts.md.

Run (Windows PowerShell 5.1, nothing to install):
  powershell -ExecutionPolicy Bypass -File ArtSource/UI/make_d108_layouts.ps1
#>
param([string]$OutDir = "$PSScriptRoot\D108", [double]$ShrinkW = 6, [double]$ShrinkH = 7)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Force $OutDir | Out-Null

$magenta = [System.Drawing.Color]::FromArgb(255, 255, 0, 255)
$fill = [System.Drawing.Color]::FromArgb(255, 232, 232, 232)
$edge = [System.Drawing.Color]::FromArgb(255, 120, 120, 120)

function Draw-Shape($g, [double]$x, [double]$y, [double]$w, [double]$h) {
    $c = [Math]::Min($w, $h) * 0.08
    $pts = @(
        (New-Object System.Drawing.PointF ([single]($x + $c)), ([single]$y)),
        (New-Object System.Drawing.PointF ([single]($x + $w - $c)), ([single]$y)),
        (New-Object System.Drawing.PointF ([single]($x + $w)), ([single]($y + $c))),
        (New-Object System.Drawing.PointF ([single]($x + $w)), ([single]($y + $h - $c))),
        (New-Object System.Drawing.PointF ([single]($x + $w - $c)), ([single]($y + $h))),
        (New-Object System.Drawing.PointF ([single]($x + $c)), ([single]($y + $h))),
        (New-Object System.Drawing.PointF ([single]$x), ([single]($y + $h - $c))),
        (New-Object System.Drawing.PointF ([single]$x), ([single]($y + $c)))
    )
    $b = New-Object System.Drawing.SolidBrush $fill
    $p = New-Object System.Drawing.Pen $edge, 3
    $g.FillPolygon($b, [System.Drawing.PointF[]]$pts)
    $g.DrawPolygon($p, [System.Drawing.PointF[]]$pts)
    $b.Dispose(); $p.Dispose()
}

# A layout: rows of [width, height] in UI units. The scale is the largest that fits the frame with the margins and gaps,
# capped at 2 (the pieces are drawn at up to twice their size in the game).
function Write-Layout([string]$name, [int]$fw, [int]$fh, $rows, [double]$maxScale = 2.0) {
    $margin = 110; $gap = 100
    $s = $maxScale
    foreach ($r in $rows) {
        $sum = 0; foreach ($p in $r) { $sum += $p[0] }
        $fit = ($fw - 2 * $margin - $gap * ($r.Count - 1)) / $sum
        if ($fit -lt $s) { $s = $fit }
    }
    $hsum = 0; foreach ($r in $rows) { $hsum += ($r | ForEach-Object { $_[1] } | Measure-Object -Maximum).Maximum }
    $fitH = ($fh - 2 * $margin - $gap * ($rows.Count - 1)) / $hsum
    if ($fitH -lt $s) { $s = $fitH }

    $bmp = New-Object System.Drawing.Bitmap $fw, $fh
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear($magenta)
    $totalH = $hsum * $s + $gap * ($rows.Count - 1)
    $y = ($fh - $totalH) / 2
    foreach ($r in $rows) {
        $rowH = ($r | ForEach-Object { $_[1] } | Measure-Object -Maximum).Maximum * $s
        $rowW = 0; foreach ($p in $r) { $rowW += $p[0] * $s }; $rowW += $gap * ($r.Count - 1)
        $x = ($fw - $rowW) / 2
        foreach ($p in $r) {
            $w = $p[0] * $s; $h = $p[1] * $s
            # Nano Banana draws each piece's outline and bottom band about 3 px outside the guide's line (sheet A
            # take 2: +6 px wide, +6.5 px tall on average), so the shape is drawn that much smaller to come out exact.
            Draw-Shape $g ($x + $ShrinkW / 2) ($y + ($rowH - $h) / 2 + $ShrinkH / 2) ($w - $ShrinkW) ($h - $ShrinkH)
            $x += $w + $gap
        }
        $y += $rowH + $gap
    }
    $g.Dispose()
    $path = Join-Path $OutDir "Layout_$name.png"
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    "{0,-22} {1}x{2}  scale {3:0.00}" -f "Layout_$name.png", $fw, $fh, $s
}

# Sheets (16:9)
Write-Layout "A_Buttons" 2720 1530 @(
    , @(@(560, 150), @(520, 130), @(440, 110))
    , @(@(400, 110), @(370, 110), @(340, 120), @(320, 110))
    , @(@(300, 110), @(300, 100), @(270, 150), @(270, 110))
    , @(@(240, 74), @(112, 112)))
Write-Layout "B_ChipsBadges" 2720 1530 @(
    , @(, @(1400, 70))
    , @(, @(1200, 70))
    , @(@(416, 114), @(301, 114), @(182, 120), @(290, 100), @(230, 72))
    , @(@(350, 50), @(250, 50), @(150, 50)))
Write-Layout "C_TitlePlates" 2720 1530 @(
    , @(, @(1254, 132))
    , @(@(924, 132), @(863, 253))
    , @(@(660, 132), @(462, 132)))
Write-Layout "D_Paper" 2720 1530 @(
    , @(@(980, 180), @(640, 110))
    , @(@(620, 350), @(560, 260), @(480, 560)))
Write-Layout "E_SmallCards" 2720 1530 @(
    , @(@(400, 470), @(230, 272), @(190, 190), @(250, 74)))

# Cards, one each, in the frame the prompt file gives
Write-Layout "Card_Results"  1530 1530 @(, @(, @(1100, 940)))
Write-Layout "Card_Report"   1530 2720 @(, @(, @(540, 940)))
Write-Layout "Card_Nickname" 2040 1530 @(, @(, @(1000, 720)))
Write-Layout "Card_Wide"     2720 1530 @(, @(, @(1240, 740)))
Write-Layout "Card_Confirm"  2720 1530 @(, @(, @(1000, 540)))
Write-Layout "Card_Spot"     2720 1530 @(, @(, @(980, 560)))
Write-Layout "Card_Pause"    1530 1530 @(, @(, @(720, 800)))
Write-Layout "Card_Feedback" 2040 1530 @(, @(, @(640, 480)))
