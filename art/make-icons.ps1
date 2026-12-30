# Draws the two icons: a board with three columns of cards, cut corners. Dark tile and light tile, as every Spoke has.
# Windows PowerShell; no other tool is needed.
Add-Type -AssemblyName System.Drawing

function Draw-Png($size, $tile, $edge, $ink, $accent) {
    $bmp = [Drawing.Bitmap]::new($size, $size)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $g.ScaleTransform($size / 1024.0, $size / 1024.0)
    function C($hex) { [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml($hex)) }
    $c = 150; $a = 24; $b = 1000
    $points = [Drawing.Point[]]@(@($c, $a), @(($b - $c + $a), $a), @($b, $c), @($b, ($b - $c + $a)), @(($b - $c + $a), $b), @($c, $b), @($a, ($b - $c + $a)), @($a, $c) | ForEach-Object { [Drawing.Point]::new($_[0], $_[1]) })
    $g.FillPolygon((C $tile), $points)
    $g.DrawPolygon([Drawing.Pen]::new([Drawing.ColorTranslator]::FromHtml($edge), 20), $points)
    foreach ($i in 0..2) {
        $x = 190 + $i * 232
        $g.FillRectangle((C $ink), $x, 210, 180, 40)
        foreach ($j in 0..(2 - $i)) { $g.FillRectangle((C $(if ($i -eq 2) { $accent } else { $ink })), $x, (300 + $j * 180), 180, 140) }
    }
    $g.Dispose()
    $stream = [IO.MemoryStream]::new()
    $bmp.Save($stream, [Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    , $stream.ToArray()
}

function Save-Icon($path, $tile, $edge, $ink, $accent) {
    $sizes = 16, 24, 32, 48, 64, 128, 256
    $pictures = foreach ($s in $sizes) { , (Draw-Png $s $tile $edge $ink $accent) }
    $out = [IO.BinaryWriter]::new([IO.File]::Create($path))
    $out.Write([uint16]0); $out.Write([uint16]1); $out.Write([uint16]$sizes.Count)
    $at = 6 + 16 * $sizes.Count
    for ($n = 0; $n -lt $sizes.Count; $n++) {
        $byte = [byte]($sizes[$n] % 256)   # 256 is written as 0
        $out.Write($byte); $out.Write($byte); $out.Write([byte]0); $out.Write([byte]0)
        $out.Write([uint16]1); $out.Write([uint16]32)
        $out.Write([uint32]$pictures[$n].Length); $out.Write([uint32]$at)
        $at += $pictures[$n].Length
    }
    foreach ($p in $pictures) { $out.Write([byte[]]$p) }
    $out.Dispose()
}

Save-Icon "$PSScriptRoot\..\src\Tabula\Tabula.ico" '#171C27' '#313B4F' '#E6E9EF' '#E8A33D'
Save-Icon "$PSScriptRoot\..\src\Tabula\Tabula-light.ico" '#FFFFFF' '#8E949C' '#1D2330' '#3C5F86'
