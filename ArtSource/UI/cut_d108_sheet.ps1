<#
D108 (16 Dec 2026): cuts one of the developer's Nano Banana 3 sheets into the cardboard UI's pictures.

The sheets: ArtSource/UI/D108/D108_<sheet>*.jpg, made by the developer in Google Flow from the prompts in
ArtSource/UI/D108_Cardboard_Prompts.md, each drawn over a layout guide (make_d108_layouts.ps1): light-grey crumpled
cardboard pieces on flat magenta, in rows, in the order of -Sizes.

What it does:
  1. keys the magenta off. The pieces are grey, so a pixel's magenta amount m = min(R, B) - G gives its coverage
     (alpha = 1 - m / 255, with a little slack for JPEG noise) and its grey is G / alpha;
  2. finds the pieces (connected areas), groups them into rows (pieces whose heights overlap) and reads them left to
     right, top to bottom, to match -Sizes;
  3. writes each piece at -Scale times its size in the game (UI units) as a grey PNG with alpha. The piece is scaled
     evenly to the target height; its two ends (-Cap of its width each, where the creases are) stay as drawn, and only
     the calm middle takes up the few percent the drawing is off. That is the developer's choice of 16 Dec ("Use
     take 2"); a piece more than -MaxOff percent off is reported and skipped;
  4. prints each piece's size and how far its proportions were off.

Files: Assets/_Project/Art/UI/Cardboard/Cb_<Kind>_<W>x<H>.png (a square: Cb_<Kind>_Square.png). Unity imports them
with the kit's rule (UiKitTool.PixelUiImport): sprite, uncompressed, bilinear, no borders. CardboardKitTool puts them on
the buttons and tints them (green, blue, red, kraft), so they stay grey here.

Run (Windows PowerShell 5.1, nothing to install):
  powershell -ExecutionPolicy Bypass -File ArtSource/UI/cut_d108_sheet.ps1 -Sheet ArtSource/UI/D108/D108_A_Buttons_take2.jpg -Kind Button `
    -Sizes 560x150,520x130,440x110,400x110,370x110,340x120,320x110,300x110,300x100,270x150,270x110,240x74,112x112
#>
param(
    [Parameter(Mandatory = $true)][string]$Sheet,
    [Parameter(Mandatory = $true)][string]$Kind,
    [Parameter(Mandatory = $true)][string[]]$Sizes,
    [string]$OutDir = "",
    [double]$Scale = 1.5,
    [double]$Cap = 0.28,
    [double]$MaxOff = 8
)
$ErrorActionPreference = "Stop"

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

public static class D108Cut
{
    class Piece { public int X0, Y0, X1, Y1, Area; public int W { get { return X1 - X0 + 1; } } public int H { get { return Y1 - Y0 + 1; } } }

    static float Clamp(float v) { return v < 0 ? 0 : (v > 1 ? 1 : v); }

    public static string Cut(string path, string outDir, string kind, int[] tw, int[] th, double scale, double capFraction, double maxOff)
    {
        var src = new Bitmap(path);
        int W = src.Width, H = src.Height;
        var data = src.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var buf = new byte[data.Stride * H];
        Marshal.Copy(data.Scan0, buf, 0, buf.Length);
        int stride = data.Stride;
        src.UnlockBits(data);
        src.Dispose();

        var alpha = new float[W * H];
        var grey = new float[W * H];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                int i = y * stride + x * 4;
                float b = buf[i], g = buf[i + 1], r = buf[i + 2];
                float m = Math.Min(r, b) - g;
                float a = 1f - Clamp((m - 20f) / 215f);
                int k = y * W + x;
                alpha[k] = a;
                float lum = (0.299f * r + 0.587f * g + 0.114f * b) / 255f;
                // fully covered: the pixel's own brightness; on the edge: unmix the magenta; outside: a mid grey, so
                // that scaling never pulls a dark or pink fringe into the edge
                grey[k] = a >= 0.98f ? lum : (a > 0.05f ? Clamp(g / (255f * a)) : 0.5f);
            }

        var pieces = new List<Piece>();
        var seen = new bool[W * H];
        var stack = new Stack<int>();
        for (int s = 0; s < W * H; s++)
        {
            if (seen[s] || alpha[s] < 0.5f) continue;
            var p = new Piece { X0 = int.MaxValue, Y0 = int.MaxValue, X1 = -1, Y1 = -1 };
            stack.Push(s); seen[s] = true;
            while (stack.Count > 0)
            {
                int k = stack.Pop(); int x = k % W, y = k / W; p.Area++;
                if (x < p.X0) p.X0 = x; if (x > p.X1) p.X1 = x; if (y < p.Y0) p.Y0 = y; if (y > p.Y1) p.Y1 = y;
                if (x > 0 && !seen[k - 1] && alpha[k - 1] >= 0.5f) { seen[k - 1] = true; stack.Push(k - 1); }
                if (x < W - 1 && !seen[k + 1] && alpha[k + 1] >= 0.5f) { seen[k + 1] = true; stack.Push(k + 1); }
                if (y > 0 && !seen[k - W] && alpha[k - W] >= 0.5f) { seen[k - W] = true; stack.Push(k - W); }
                if (y < H - 1 && !seen[k + W] && alpha[k + W] >= 0.5f) { seen[k + W] = true; stack.Push(k + W); }
            }
            if (p.Area > 3000) pieces.Add(p);
        }
        var rows = new List<List<Piece>>();
        foreach (var q in pieces.OrderBy(q => q.Y0))
        {
            var row = rows.FirstOrDefault(r => r.Any(o => q.Y0 < o.Y1 && q.Y1 > o.Y0));
            if (row == null) { row = new List<Piece>(); rows.Add(row); }
            row.Add(q);
        }
        pieces = rows.SelectMany(r => r.OrderBy(q => q.X0)).ToList();

        var sb = new StringBuilder();
        sb.AppendLine(string.Format("{0}: {1} pieces in rows {2}; {3} sizes given", System.IO.Path.GetFileName(path), pieces.Count, string.Join("/", rows.Select(r => r.Count)), tw.Length));
        if (pieces.Count != tw.Length) { sb.AppendLine("the number of pieces does not match the sizes: nothing written"); return sb.ToString(); }

        for (int n = 0; n < pieces.Count; n++)
        {
            var q = pieces[n];
            // the piece, cut out as grey with alpha (2 px of margin so the edge's antialiasing survives)
            int pad = 2, cw = q.W + 2 * pad, ch = q.H + 2 * pad;
            var cut = new Bitmap(cw, ch, PixelFormat.Format32bppArgb);
            var cd = cut.LockBits(new Rectangle(0, 0, cw, ch), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            var ob = new byte[cd.Stride * ch];
            for (int y = 0; y < ch; y++)
                for (int x = 0; x < cw; x++)
                {
                    int sx = q.X0 - pad + x, sy = q.Y0 - pad + y;
                    int o = y * cd.Stride + x * 4;
                    float gv = 0.5f, av = 0f;
                    if (sx >= 0 && sy >= 0 && sx < W && sy < H) { int k = sy * W + sx; gv = grey[k]; av = alpha[k] < 0.03f ? 0f : alpha[k]; }
                    byte gb = (byte)(gv * 255f + 0.5f);
                    ob[o] = gb; ob[o + 1] = gb; ob[o + 2] = gb; ob[o + 3] = (byte)(av * 255f + 0.5f);
                }
            Marshal.Copy(ob, 0, cd.Scan0, ob.Length);
            cut.UnlockBits(cd);

            // judged on the piece itself, not its 2 px margin (the margin weighs more on a small piece)
            double aspect = (double)q.W / q.H, target = (double)tw[n] / th[n];
            double off = (aspect / target - 1) * 100;
            bool square = tw[n] == th[n];
            string name = "Cb_" + kind + "_" + (square ? "Square" : tw[n] + "x" + th[n]) + ".png";
            if (Math.Abs(off) > maxOff)
            {
                sb.AppendLine(string.Format("  {0,-26} piece {1}x{2} is {3:+0.0;-0.0}% off: skipped (ask for a retake)", name, q.W, q.H, off));
                cut.Dispose(); continue;
            }

            int ow = (int)Math.Round(tw[n] * scale), oh = (int)Math.Round(th[n] * scale);
            var outBmp = new Bitmap(ow, oh, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(outBmp))
            using (var ia = new ImageAttributes())
            {
                g.Clear(Color.FromArgb(0, 128, 128, 128));
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingMode = CompositingMode.SourceCopy;
                ia.SetWrapMode(WrapMode.TileFlipXY);
                float s = (float)oh / ch;
                if (square || Math.Abs(cw * s - ow) < 1.5f)
                    g.DrawImage(cut, new Rectangle(0, 0, ow, oh), 0, 0, cw, ch, GraphicsUnit.Pixel, ia);
                else
                {
                    int capSrc = (int)Math.Round(cw * capFraction);
                    int capDst = (int)Math.Round(capSrc * s);
                    g.DrawImage(cut, new Rectangle(0, 0, capDst, oh), 0, 0, capSrc, ch, GraphicsUnit.Pixel, ia);
                    g.DrawImage(cut, new Rectangle(capDst, 0, ow - 2 * capDst, oh), capSrc, 0, cw - 2 * capSrc, ch, GraphicsUnit.Pixel, ia);
                    g.DrawImage(cut, new Rectangle(ow - capDst, 0, capDst, oh), cw - capSrc, 0, capSrc, ch, GraphicsUnit.Pixel, ia);
                }
            }
            outBmp.Save(System.IO.Path.Combine(outDir, name), ImageFormat.Png);
            sb.AppendLine(string.Format("  {0,-26} piece {1}x{2}, {3:+0.0;-0.0}% off -> {4}x{5} px", name, q.W, q.H, off, ow, oh));
            outBmp.Dispose(); cut.Dispose();
        }
        return sb.ToString();
    }
}
"@

# $PSScriptRoot can be empty in a param default under Windows PowerShell 5.1 (16 Dec: the files landed in D:\Assets),
# so the default folder is worked out here from the script's own path
if ([string]::IsNullOrEmpty($OutDir)) {
    $here = Split-Path -Parent $MyInvocation.MyCommand.Path
    $OutDir = Join-Path $here "..\..\Assets\_Project\Art\UI\Cardboard"
}
$OutDir = [IO.Path]::GetFullPath($OutDir)
New-Item -ItemType Directory -Force $OutDir | Out-Null
$sheetPath = [IO.Path]::GetFullPath($Sheet)
$tw = @(); $th = @()
foreach ($s in ($Sizes -join ",").Split(",")) { $p = $s.Trim().Split("x"); $tw += [int]$p[0]; $th += [int]$p[1] }
[D108Cut]::Cut($sheetPath, $OutDir, $Kind, [int[]]$tw, [int[]]$th, $Scale, $Cap, $MaxOff)
