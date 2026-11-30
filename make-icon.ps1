param(
    [string]$OutIco = (Join-Path $PSScriptRoot 'app.ico')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$N = 256
$canvas = New-Object System.Drawing.Bitmap $N, $N, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($canvas)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.Clear([System.Drawing.Color]::Transparent)

function Add-RoundedRect([System.Drawing.Graphics]$gfx, [System.Drawing.Brush]$br, [System.Drawing.Pen]$pen, [float]$x, [float]$y, [float]$w, [float]$h, [float]$rad) {
    $gp = New-Object System.Drawing.Drawing2D.GraphicsPath
    $dd = [Math]::Min($rad * 2, [Math]::Min($w, $h))
    if ($dd -lt 2) {
        if ($br) { $gfx.FillRectangle($br, $x, $y, $w, $h) }
        if ($pen) { $gfx.DrawRectangle($pen, $x, $y, $w, $h) }
        $gp.Dispose()
        return
    }
    $gp.AddArc($x, $y, $dd, $dd, 180, 90)
    $gp.AddArc($x + $w - $dd, $y, $dd, $dd, 270, 90)
    $gp.AddArc($x + $w - $dd, $y + $h - $dd, $dd, $dd, 0, 90)
    $gp.AddArc($x, $y + $h - $dd, $dd, $dd, 90, 90)
    $gp.CloseFigure()
    if ($br) { $gfx.FillPath($br, $gp) }
    if ($pen) { $gfx.DrawPath($pen, $gp) }
    $gp.Dispose()
}

# Subtle crisp drop shadow behind factory-fresh 1984 Macintosh
$shadowBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(135, 20, 20, 24))
Add-RoundedRect $g $shadowBr $null 36 22 192 220 20
$shadowBr.Dispose()

# Macintosh 128K base pedestal (fresh warm Platinum putty, no yellowing)
$baseBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 212, 206, 194))
$outlinePen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(255, 20, 20, 22)), 8
Add-RoundedRect $g $baseBr $outlinePen 38 206 180 30 8
$baseBr.Dispose()

# Macintosh 128K main factory-fresh Platinum chassis
$bodyBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 238, 234, 224))
Add-RoundedRect $g $bodyBr $outlinePen 28 14 200 198 20
$bodyBr.Dispose()

# Lower bezel shading line (recessed chin)
$shadeBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 218, 212, 200))
Add-RoundedRect $g $shadeBr $null 34 156 188 50 10
$shadeBr.Dispose()
$chinPen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(255, 148, 144, 134)), 4
$g.DrawLine($chinPen, 34, 156, 222, 156)
$chinPen.Dispose()

# Dark CRT bezel + fresh dark CRT screen
$bezelBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 42, 44, 46))
Add-RoundedRect $g $bezelBr $outlinePen 50 32 156 112 12
$bezelBr.Dispose()

$crtBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 22, 26, 24))
Add-RoundedRect $g $crtBr $null 58 40 140 96 8
$crtBr.Dispose()

# Two clean glowing retro quota bars inside CRT screen
$trackBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 40, 48, 44))
Add-RoundedRect $g $trackBr $null 72 56 112 24 6
Add-RoundedRect $g $trackBr $null 72 94 112 24 6
$trackBr.Dispose()

$barTopBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 56, 209, 106))
Add-RoundedRect $g $barTopBr $null 72 56 72 24 6
$barTopBr.Dispose()

$barBotBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 76, 184, 250))
Add-RoundedRect $g $barBotBr $null 72 94 94 24 6
$barBotBr.Dispose()

# Clean neutral CRT scanlines on screen
$scanPen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(65, 16, 18, 20)), 2
for ($sy = 44; $sy -le 132; $sy += 7) {
    $g.DrawLine($scanPen, 58, $sy, 198, $sy)
}
$scanPen.Dispose()

# Floppy disk drive slot on right chin
$slotBr = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 28, 28, 30))
Add-RoundedRect $g $slotBr $null 132 174 72 10 3
$slotBr.Dispose()

# Clean vibrant 6-color Apple rainbow badge on left chin
$rainbowColors = @(
    [System.Drawing.Color]::FromArgb(255, 97, 187, 70),
    [System.Drawing.Color]::FromArgb(255, 253, 184, 39),
    [System.Drawing.Color]::FromArgb(255, 245, 130, 31),
    [System.Drawing.Color]::FromArgb(255, 224, 58, 62),
    [System.Drawing.Color]::FromArgb(255, 150, 61, 151),
    [System.Drawing.Color]::FromArgb(255, 0, 157, 220)
)
for ($ri = 0; $ri -lt 6; $ri++) {
    $rb = New-Object System.Drawing.SolidBrush ($rainbowColors[$ri])
    $g.FillRectangle($rb, 56, 168 + $ri * 4, 20, 4)
    $rb.Dispose()
}
$badgePen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(255, 20, 20, 22)), 3
$g.DrawRectangle($badgePen, 55, 167, 22, 26)
$badgePen.Dispose()

$outlinePen.Dispose()
$g.Dispose()

# Gentle 256 -> 184 -> 256 bilinear soften pass for clean factory-fresh CRT feel
$loBmp = New-Object System.Drawing.Bitmap 184, 184, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$lg = [System.Drawing.Graphics]::FromImage($loBmp)
$lg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::Bilinear
$lg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$lg.Clear([System.Drawing.Color]::Transparent)
$lg.DrawImage($canvas, 0, 0, 184, 184)
$lg.Dispose()

$softCanvas = New-Object System.Drawing.Bitmap $N, $N, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$sg = [System.Drawing.Graphics]::FromImage($softCanvas)
$sg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::Bilinear
$sg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$sg.Clear([System.Drawing.Color]::Transparent)
$sg.DrawImage($loBmp, 0, 0, $N, $N)
$sg.Dispose()
$loBmp.Dispose()
$canvas.Dispose()
$canvas = $softCanvas

function Get-Dib([System.Drawing.Bitmap]$bmp) {
    $s = $bmp.Width
    $ms = New-Object System.IO.MemoryStream
    $bw = New-Object System.IO.BinaryWriter($ms)
    $bw.Write([uint32]40); $bw.Write([int32]$s); $bw.Write([int32]($s * 2))
    $bw.Write([uint16]1); $bw.Write([uint16]32); $bw.Write([uint32]0)
    $bw.Write([uint32]($s * $s * 4)); $bw.Write([int32]0); $bw.Write([int32]0)
    $bw.Write([uint32]0); $bw.Write([uint32]0)
    for ($y = $s - 1; $y -ge 0; $y--) {
        for ($x = 0; $x -lt $s; $x++) {
            $c = $bmp.GetPixel($x, $y)
            $bw.Write([byte]$c.B); $bw.Write([byte]$c.G); $bw.Write([byte]$c.R); $bw.Write([byte]$c.A)
        }
    }
    $rowBytes = [int]([math]::Ceiling($s / 32.0) * 4)
    for ($y = $s - 1; $y -ge 0; $y--) {
        $row = New-Object byte[] $rowBytes
        for ($x = 0; $x -lt $s; $x++) {
            if ($bmp.GetPixel($x, $y).A -lt 40) {
                $row[[int][math]::Floor($x / 8)] = $row[[int][math]::Floor($x / 8)] -bor (0x80 -shr ($x % 8))
            }
        }
        $bw.Write($row)
    }
    $bw.Flush()
    $bytes = $ms.ToArray()
    $bw.Dispose(); $ms.Dispose()
    return ,$bytes
}

function Get-Png([System.Drawing.Bitmap]$bmp) {
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bytes = $ms.ToArray()
    $ms.Dispose()
    return ,$bytes
}

$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
$entries = @()
foreach ($s in $sizes) {
    $bmp = New-Object System.Drawing.Bitmap $s, $s, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $gg = [System.Drawing.Graphics]::FromImage($bmp)
    $gg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $gg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $gg.Clear([System.Drawing.Color]::Transparent)
    $gg.DrawImage($canvas, 0, 0, $s, $s)
    $gg.Dispose()
    if ($s -ge 256) { $data = Get-Png $bmp } else { $data = Get-Dib $bmp }
    $entries += ,@($s, $data)
    $bmp.Dispose()
}
$canvas.Dispose()

$fs = [System.IO.File]::Create($OutIco)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([uint16]0)
$bw.Write([uint16]1)
$bw.Write([uint16]$entries.Count)
$offset = 6 + 16 * $entries.Count
foreach ($e in $entries) {
    $s = $e[0]; $data = $e[1]
    $bw.Write([byte]$(if ($s -ge 256) { 0 } else { $s }))
    $bw.Write([byte]$(if ($s -ge 256) { 0 } else { $s }))
    $bw.Write([byte]0)
    $bw.Write([byte]0)
    $bw.Write([uint16]1)
    $bw.Write([uint16]32)
    $bw.Write([uint32]$data.Length)
    $bw.Write([uint32]$offset)
    $offset += $data.Length
}
foreach ($e in $entries) { $bw.Write($e[1]) }
$bw.Flush(); $bw.Dispose(); $fs.Dispose()

Write-Host ("Generated 1984 Macintosh icon: {0} ({1} bytes)" -f $OutIco, (Get-Item $OutIco).Length)
