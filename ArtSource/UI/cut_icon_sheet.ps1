<#
D97 (13 Dec 2026): cuts the developer's hand-drawn icon sheet into the UI kit's icon files.

The sheet: ArtSource/UI/Icon_Sheet_NanoBanana.jpg, made by the developer with Nano Banana 3 in Google Flow (an AI image
tool) from the prompt in ASSET_TRACKER.md 2D-44: 20 black marker icons on white, 5 columns by 4 rows, in this order:
  row 1: Play, Pause, Skip, Back (arrow left), Next (arrow right)
  row 2: Restart, Check, Cross, Help (?), Info (i)
  row 3: Gear, House, Door, Bin, Menu (three lines)
  row 4: Star, Trophy, Podium, Book, SnowflakeLine

What it does:
  1. turns the ink into alpha (white where there is ink, transparent where there is paper), so the game can tint each icon;
  2. finds the 4 rows and the 5 icons in each row from the gaps of plain paper between them (small gaps inside an icon,
     such as the pause sign's two bars or the dot of the "i", are joined);
  3. crops each icon to its ink, centres it in a square with a margin, scales it down (box filter) and writes
     Assets/_Project/Art/UI/Px_Icon<Name>.png (128 x 128). Files that exist are overwritten in place, so every prefab and
     scene keeps pointing at them; copy the old ones to Archive/ first (the -ArchiveTo option does it);
  4. writes a preview (all icons tinted dark kraft on kraft) to -Preview, if given.

Run (Windows PowerShell 5.1, no install needed; System.Drawing reads the JPG):
  powershell -ExecutionPolicy Bypass -File ArtSource/UI/cut_icon_sheet.ps1 -ArchiveTo Archive/2026-12-13_kit_icons_D72 -Preview <png>
Unity imports the PNGs with the kit's rule (UiKitTool.PixelUiImport): sprite, uncompressed, bilinear.
#>
param(
    [string]$Sheet = "$PSScriptRoot\Icon_Sheet_NanoBanana.jpg",
    [string]$OutDir = "$PSScriptRoot\..\..\Assets\_Project\Art\UI",
    [string]$ArchiveTo = "",
    [string]$Preview = "",
    [int]$Size = 128,
    [double]$Margin = 0.07
)
$ErrorActionPreference = "Stop"

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class IconSheet
{
    // Paper at or above Light (0..255 luminance) is fully transparent, ink at or below Dark fully opaque.
    const double Light = 225, Dark = 70;

    public static float[,] Alpha(Bitmap src)
    {
        int w = src.Width, h = src.Height;
        var data = src.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var bytes = new byte[data.Stride * h];
        Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
        src.UnlockBits(data);
        var a = new float[w, h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * data.Stride + x * 3;
                double lum = 0.0722 * bytes[i] + 0.7152 * bytes[i + 1] + 0.2126 * bytes[i + 2];   // B, G, R
                double t = (Light - lum) / (Light - Dark);
                a[x, y] = (float)Math.Max(0, Math.Min(1, t));
            }
        return a;
    }

    // Runs of lines that hold ink (count >= minInk), joining runs whose gap is under minGap.
    static List<int[]> Runs(int[] counts, int minInk, int minGap)
    {
        var runs = new List<int[]>();
        int start = -1;
        for (int i = 0; i <= counts.Length; i++)
        {
            bool ink = i < counts.Length && counts[i] >= minInk;
            if (ink && start < 0) start = i;
            if (!ink && start >= 0) { runs.Add(new[] { start, i - 1 }); start = -1; }
        }
        for (int k = runs.Count - 1; k > 0; k--)
            if (runs[k][0] - runs[k - 1][1] < minGap) { runs[k - 1][1] = runs[k][1]; runs.RemoveAt(k); }
        return runs;
    }

    // The icons' boxes (x0, y0, x1, y1), row by row, left to right. Throws if the sheet is not rows x cols.
    public static List<int[]> Boxes(float[,] a, int rows, int cols)
    {
        int w = a.GetLength(0), h = a.GetLength(1);
        var rowInk = new int[h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (a[x, y] > 0.35f) rowInk[y]++;
        var bands = Runs(rowInk, 3, h / 25);
        if (bands.Count != rows) throw new Exception("found " + bands.Count + " rows of icons, expected " + rows);
        var boxes = new List<int[]>();
        foreach (var band in bands)
        {
            var colInk = new int[w];
            for (int x = 0; x < w; x++) for (int y = band[0]; y <= band[1]; y++) if (a[x, y] > 0.35f) colInk[x]++;
            var cells = Runs(colInk, 3, w / 30);
            if (cells.Count != cols) throw new Exception("found " + cells.Count + " icons in the row at y " + band[0] + ", expected " + cols);
            foreach (var c in cells)
            {
                int y0 = int.MaxValue, y1 = -1;
                for (int y = band[0]; y <= band[1]; y++)
                    for (int x = c[0]; x <= c[1]; x++)
                        if (a[x, y] > 0.35f) { if (y < y0) y0 = y; if (y > y1) y1 = y; }
                boxes.Add(new[] { c[0], y0, c[1], y1 });
            }
        }
        return boxes;
    }

    // One icon: its box scaled to fit size - 2 * margin, centred, box-filtered; white with the ink as alpha.
    public static Bitmap Icon(float[,] a, int[] box, int size, double margin)
    {
        // a little room round the box so soft edges are kept
        int pad = 4;
        double x0 = box[0] - pad, y0 = box[1] - pad, bw = box[2] - box[0] + 1 + 2 * pad, bh = box[3] - box[1] + 1 + 2 * pad;
        double inner = size * (1 - 2 * margin);
        double scale = inner / Math.Max(bw, bh);               // output pixels per sheet pixel
        double ox = (size - bw * scale) / 2, oy = (size - bh * scale) / 2;
        int w = a.GetLength(0), h = a.GetLength(1);
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Rectangle(0, 0, size, size), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        var bytes = new byte[data.Stride * size];
        for (int py = 0; py < size; py++)
            for (int px = 0; px < size; px++)
            {
                // the sheet area this output pixel covers
                double sx0 = x0 + (px - ox) / scale, sx1 = x0 + (px + 1 - ox) / scale;
                double sy0 = y0 + (py - oy) / scale, sy1 = y0 + (py + 1 - oy) / scale;
                double sum = 0; int n = 0;
                for (int sy = (int)Math.Floor(sy0); sy < (int)Math.Ceiling(sy1); sy++)
                    for (int sx = (int)Math.Floor(sx0); sx < (int)Math.Ceiling(sx1); sx++)
                    {
                        n++;
                        if (sx < box[0] - pad || sx > box[2] + pad || sy < box[1] - pad || sy > box[3] + pad) continue;
                        if (sx < 0 || sy < 0 || sx >= w || sy >= h) continue;
                        sum += a[sx, sy];
                    }
                double alpha = n > 0 ? sum / n : 0;
                int i = py * data.Stride + px * 4;
                bytes[i] = 255; bytes[i + 1] = 255; bytes[i + 2] = 255;                      // B, G, R: white
                bytes[i + 3] = (byte)Math.Round(Math.Max(0, Math.Min(1, alpha)) * 255);
            }
        Marshal.Copy(bytes, 0, data.Scan0, bytes.Length);
        bmp.UnlockBits(data);
        return bmp;
    }

    // A check sheet: every icon tinted dark kraft (#433B2D) on kraft (#DFC497), 5 across.
    public static Bitmap Preview(List<Bitmap> icons, int cols)
    {
        int cell = icons[0].Width + 24, rows = (icons.Count + cols - 1) / cols;
        var sheet = new Bitmap(cols * cell, rows * cell, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(0xDF, 0xC4, 0x97));
            var tint = new ColorMatrix(new float[][] {
                new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 }, new float[] { 0x43 / 255f, 0x3B / 255f, 0x2D / 255f, 0, 1 } });
            var attrs = new ImageAttributes();
            attrs.SetColorMatrix(tint);
            for (int k = 0; k < icons.Count; k++)
            {
                int x = (k % cols) * cell + 12, y = (k / cols) * cell + 12;
                g.DrawImage(icons[k], new Rectangle(x, y, icons[k].Width, icons[k].Height), 0, 0, icons[k].Width, icons[k].Height, GraphicsUnit.Pixel, attrs);
            }
        }
        return sheet;
    }
}
"@

$names = @("Play", "Pause", "Skip", "Back", "Next",
           "Restart", "Check", "Cross", "Help", "Info",
           "Gear", "House", "Door", "Bin", "Menu",
           "Star", "Trophy", "Podium", "Book", "SnowflakeLine")

$OutDir = (Resolve-Path $OutDir).Path
if ($ArchiveTo -ne "") {
    New-Item -ItemType Directory -Force $ArchiveTo | Out-Null
    foreach ($n in $names) {
        $f = Join-Path $OutDir "Px_Icon$n.png"
        if (Test-Path $f) { Copy-Item $f (Join-Path $ArchiveTo "Px_Icon$n.png") -Force }
    }
    Write-Output "old icons copied to $ArchiveTo"
}

$src = New-Object System.Drawing.Bitmap $Sheet
$alpha = [IconSheet]::Alpha($src)
$src.Dispose()
$boxes = [IconSheet]::Boxes($alpha, 4, 5)
$icons = New-Object 'System.Collections.Generic.List[System.Drawing.Bitmap]'
for ($k = 0; $k -lt $names.Count; $k++) {
    $b = $boxes[$k]
    $icon = [IconSheet]::Icon($alpha, $b, $Size, $Margin)
    $out = Join-Path $OutDir ("Px_Icon" + $names[$k] + ".png")
    $icon.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
    $icons.Add($icon)
    Write-Output ("{0,-14} box {1},{2} - {3},{4} -> {5}" -f $names[$k], $b[0], $b[1], $b[2], $b[3], (Split-Path $out -Leaf))
}
if ($Preview -ne "") {
    $sheetPreview = [IconSheet]::Preview($icons, 5)
    $sheetPreview.Save($Preview, [System.Drawing.Imaging.ImageFormat]::Png)
    Write-Output "preview: $Preview"
}
