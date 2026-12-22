# Draws the kopitiam's A-frame menu (22 Dec 2026): chalk on a green board. Usage: draw_kopitiam_menu.ps1 <out.png>
param([string]$Out)
Add-Type -AssemblyName System.Drawing
$w = 512; $h = 768
$b = New-Object Drawing.Bitmap $w, $h; $g = [Drawing.Graphics]::FromImage($b)
$g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAliasGridFit'
$g.Clear([Drawing.Color]::FromArgb(38, 54, 47))
$r = New-Object Random 5
for ($i = 0; $i -lt 90; $i++) {   # wiped chalk
    $p = New-Object Drawing.Pen ([Drawing.Color]::FromArgb($r.Next(4, 11), 235, 235, 225)), $r.Next(18, 60)
    $p.StartCap = 'Round'; $p.EndCap = 'Round'; $x = $r.Next(-60, $w); $y = $r.Next(0, $h); $g.DrawLine($p, $x, $y, $x + $r.Next(80, 260), $y + $r.Next(-40, 40)); $p.Dispose()
}
function Ink($rr, $gg, $bb) { New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb($rr, $gg, $bb)) }
$white = Ink 244 240 228; $yellow = Ink 247 205 92; $red = Ink 240 128 104
$title = New-Object Drawing.Font 'Segoe Print', 46, ([Drawing.FontStyle]::Bold), 'Pixel'
$head = New-Object Drawing.Font 'Segoe Print', 34, ([Drawing.FontStyle]::Bold), 'Pixel'
$row = New-Object Drawing.Font 'Segoe Print', 31, ([Drawing.FontStyle]::Bold), 'Pixel'
$mid = New-Object Drawing.StringFormat; $mid.Alignment = 'Center'
$right = New-Object Drawing.StringFormat; $right.Alignment = 'Far'
$g.DrawString('Menu Hari Ini', $title, $yellow, ($w / 2), 14, $mid)
$line = New-Object Drawing.Pen ([Drawing.Color]::FromArgb(244, 240, 228)), 4; $line.StartCap = 'Round'; $line.EndCap = 'Round'
$g.DrawLine($line, 60, 100, 452, 96)
$y = 110
function Section($name, $items) {
    $g.DrawString($name, $head, $red, 28, $script:y); $script:y += 56
    foreach ($i in $items) {
        $g.DrawString($i[0], $row, $white, 28, $script:y); $g.DrawString($i[1], $row, $white, 488, $script:y, $right); $script:y += 52
    }
    $script:y += 12
}
Section 'Makanan' @(@('Nasi Lemak', '3.50'), @('Mee Goreng', '6.00'), @('Roti Canai', '1.50'), @('Roti Bakar', '2.80'))
Section 'Minuman' @(@('Teh Tarik', '2.20'), @('Kopi O', '1.80'), @('Milo Ais', '3.20'), @('Sirap Limau', '2.50'))
$b.Save($Out); $g.Dispose(); $b.Dispose()
