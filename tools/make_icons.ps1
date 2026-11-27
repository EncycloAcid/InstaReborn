param(
    [Parameter(Mandatory)] [string]$Source,   # original square icon (navy background, white shape)
    [Parameter(Mandatory)] [string]$OutDir
)
# Builds Android adaptive icon layers from the original InstLife icon:
#   app_icon_background.png  - 432x432 solid background colour sampled from the original
#   app_icon_foreground.png  - 432x432 transparent, white shape scaled to the adaptive safe zone
#   app_icon.png             - 432x432 upscaled copy of the original (legacy/round/default icon)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Force $OutDir | Out-Null

$src  = [System.Drawing.Bitmap]::FromFile($Source)
$bg   = $src.GetPixel(4, 4)
$size = 432

function New-Canvas { param($w, $h) $b = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb); $b }
function Get-Graphics { param($b) $g = [System.Drawing.Graphics]::FromImage($b); $g.InterpolationMode = 'HighQualityBicubic'; $g.SmoothingMode = 'HighQuality'; $g.PixelOffsetMode = 'HighQuality'; $g }

# Background layer
$bgBmp = New-Canvas $size $size
$g = Get-Graphics $bgBmp; $g.Clear($bg); $g.Dispose()
$bgBmp.Save((Join-Path $OutDir 'app_icon_background.png'), [System.Drawing.Imaging.ImageFormat]::Png)

# Legacy / default icon (full square, upscaled)
$full = New-Canvas $size $size
$g = Get-Graphics $full; $g.DrawImage($src, 0, 0, $size, $size); $g.Dispose()
$full.Save((Join-Path $OutDir 'app_icon.png'), [System.Drawing.Imaging.ImageFormat]::Png)

# Foreground layer: scale the original to 60% of the canvas (inside the 66% safe zone), then turn
# background-coloured pixels transparent and keep the white shape with anti-aliased alpha.
$inner = [int]($size * 0.60)
$scaled = New-Canvas $inner $inner
$g = Get-Graphics $scaled; $g.DrawImage($src, 0, 0, $inner, $inner); $g.Dispose()
$bgLum = ($bg.R + $bg.G + $bg.B) / 3.0
$fg = New-Canvas $size $size
$off = [int](($size - $inner) / 2)
for ($y = 0; $y -lt $inner; $y++) {
    for ($x = 0; $x -lt $inner; $x++) {
        $p = $scaled.GetPixel($x, $y)
        $lum = ($p.R + $p.G + $p.B) / 3.0
        $a = [Math]::Max(0, [Math]::Min(255, [int](255 * ($lum - $bgLum) / (255 - $bgLum))))
        if ($a -gt 0) { $fg.SetPixel($x + $off, $y + $off, [System.Drawing.Color]::FromArgb($a, 255, 255, 255)) }
    }
}
$fg.Save((Join-Path $OutDir 'app_icon_foreground.png'), [System.Drawing.Imaging.ImageFormat]::Png)

"background colour: #{0:X2}{1:X2}{2:X2}" -f $bg.R, $bg.G, $bg.B
$src.Dispose(); $bgBmp.Dispose(); $full.Dispose(); $scaled.Dispose(); $fg.Dispose()
Get-ChildItem $OutDir -Filter 'app_icon*.png' | ForEach-Object { "{0}  {1} bytes" -f $_.Name, $_.Length }
