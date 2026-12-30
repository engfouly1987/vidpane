# Draws the icon and the setup pictures in the AF4AI colours.
$ErrorActionPreference = 'Stop'; $root = Split-Path $PSScriptRoot
Add-Type -AssemblyName System.Drawing
function New-Color($r, $g, $b) { [Drawing.Color]::FromArgb($r, $g, $b) }
$dark = New-Color 14 12 10; $gold = New-Color 197 165 108; $cream = New-Color 245 240 232
function New-Round($x, $y, $w, $h, $r) {
  $g = New-Object Drawing.Drawing2D.GraphicsPath; $d = 2 * $r
  $g.AddArc($x, $y, $d, $d, 180, 90); $g.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
  $g.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90); $g.AddArc($x, $y + $h - $d, $d, $d, 90, 90); $g.CloseFigure(); , $g
}
function New-Points($list) { $p = New-Object 'Drawing.PointF[]' ($list.Count / 2); for ($i = 0; $i -lt $p.Length; $i++) { $p[$i] = New-Object Drawing.PointF $list[2 * $i], $list[2 * $i + 1] }; , $p }
# The AF mark from af4ai.com, drawn $w wide
function Add-Mark($g, $x, $y, $w, $color) {
  $s = $g.Save(); $k = $w / 234; $g.TranslateTransform($x, $y); $g.ScaleTransform($k, $k); $g.TranslateTransform(-8, 0)
  $b = New-Object Drawing.SolidBrush $color
  $g.FillPolygon($b, (New-Points @(14, 190, 103, 12, 236, 12, 222, 40, 140.3, 40, 158, 190, 132, 190, 115.2, 47.6, 44, 190)))
  $g.FillPolygon($b, (New-Points @(81, 104, 224, 104, 212, 128, 69, 128))); $g.FillEllipse($b, 91, 0, 24, 24); $g.Restore($s)
}
function Add-Icon($g, $x, $y, $size, $mark) {
  $s = $g.Save(); $g.TranslateTransform($x, $y); $g.ScaleTransform($size / 256, $size / 256)
  $g.FillPath((New-Object Drawing.SolidBrush (New-Color 27 23 18)), (New-Round 6 6 244 244 54))
  $g.DrawPath((New-Object Drawing.Pen $cream, 13), (New-Round 40 54 158 118 18))
  $g.FillPath((New-Object Drawing.SolidBrush (New-Color 27 23 18)), (New-Round 112 76 112 148 28))
  $g.FillPath((New-Object Drawing.SolidBrush $gold), (New-Round 124 88 88 124 16))
  if ($mark) { Add-Mark $g 136 125 64 $dark }
  $g.Restore($s)
}
function New-Canvas($w, $h) { $b = New-Object Drawing.Bitmap $w, $h; $g = [Drawing.Graphics]::FromImage($b); $g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAlias'; $b; $g }

$sizes = 16, 20, 24, 32, 48, 64, 256; $imgs = New-Object Collections.ArrayList
foreach ($n in $sizes) {
  $b, $g = New-Canvas $n $n; Add-Icon $g 0 0 $n ($n -ge 48); $g.Dispose()
  $m = New-Object IO.MemoryStream; $b.Save($m, [Drawing.Imaging.ImageFormat]::Png); [void]$imgs.Add($m.ToArray())
  if ($n -eq 256) { $b.Save("$PSScriptRoot\icon.png") }
}
$o = New-Object IO.MemoryStream; $w = New-Object IO.BinaryWriter $o
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count); $off = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
  $d = [byte]($sizes[$i] % 256); $w.Write($d); $w.Write($d); $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]32)
  $w.Write([uint32]$imgs[$i].Length); $w.Write([uint32]$off); $off += $imgs[$i].Length
}
foreach ($m in $imgs) { $w.Write([byte[]]$m) }
[IO.File]::WriteAllBytes("$root\src\icon.ico", $o.ToArray())

$mid = New-Object Drawing.StringFormat; $mid.Alignment = 'Center'
$b, $g = New-Canvas 328 628; $g.Clear($dark); Add-Icon $g 84 150 160 $true
$g.DrawString('Vidpane', (New-Object Drawing.Font 'Segoe UI Semibold', 44, 'Regular', 'Pixel'), (New-Object Drawing.SolidBrush $cream), 164, 330, $mid)
$g.DrawString('by AF4AI', (New-Object Drawing.Font 'Segoe UI', 24, 'Regular', 'Pixel'), (New-Object Drawing.SolidBrush $gold), 164, 392, $mid)
Add-Mark $g 134 540 60 $gold; $g.Dispose(); $b.Save("$root\installer\wizard.bmp", [Drawing.Imaging.ImageFormat]::Bmp)
$b, $g = New-Canvas 138 138; $g.Clear([Drawing.Color]::White); Add-Icon $g 5 5 128 $true; $g.Dispose(); $b.Save("$root\installer\wizard-small.bmp", [Drawing.Imaging.ImageFormat]::Bmp)

# Picture for the top of the README and for link previews (1280 x 640)
$b, $g = New-Canvas 1280 640; $g.Clear($dark)
$g.DrawString('Vidpane', (New-Object Drawing.Font 'Segoe UI Semibold', 104, 'Regular', 'Pixel'), (New-Object Drawing.SolidBrush $cream), 72, 190)
$g.DrawString('Videos in a phone-sized window', (New-Object Drawing.Font 'Segoe UI', 34, 'Regular', 'Pixel'), (New-Object Drawing.SolidBrush (New-Color 190 182 170)), 80, 326)
$g.DrawString('that stays on top while you work', (New-Object Drawing.Font 'Segoe UI', 34, 'Regular', 'Pixel'), (New-Object Drawing.SolidBrush (New-Color 190 182 170)), 80, 372)
Add-Mark $g 82 482 62 $gold; $g.DrawString('AF4AI', (New-Object Drawing.Font 'Segoe UI Semibold', 32, 'Regular', 'Pixel'), (New-Object Drawing.SolidBrush $gold), 154, 484)
$g.FillPath((New-Object Drawing.SolidBrush (New-Color 34 30 25)), (New-Round 700 110 500 350 18))
foreach ($l in @(740, 170, 260), @(740, 206, 190), @(740, 242, 230), @(740, 278, 150)) { $g.FillPath((New-Object Drawing.SolidBrush (New-Color 58 52 44)), (New-Round $l[0] $l[1] $l[2] 12 6)) }
$g.FillPath((New-Object Drawing.SolidBrush $dark), (New-Round 988 158 224 424 36))
$g.FillPath((New-Object Drawing.SolidBrush $gold), (New-Round 1000 170 200 400 26))
Add-Mark $g 1052 334 96 $dark
$g.Dispose(); $b.Save("$PSScriptRoot\banner.png")
