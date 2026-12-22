# Renders header.html and search.html to opaque PNGs with headless Edge, then writes preview-devices.png with the
# crops App Store Connect showed for Outdoor Kitchen Kit's header, plus the search card at a small size.
# Usage: powershell -ExecutionPolicy Bypass -File AppStoreAssets/source/render.ps1
$ErrorActionPreference = 'Stop'
$src = $PSScriptRoot; $out = Split-Path $src -Parent
$work = Join-Path $env:TEMP "nga-appstore-render"
New-Item -ItemType Directory -Force $work | Out-Null
Add-Type -AssemblyName System.Drawing

$jobs = [ordered]@{ "header.html" = "NGA-header-universal-5244x2950.png"; "search.html" = "NGA-search-results-3840x2560.png" }
$nodeArgs = foreach ($k in $jobs.Keys) { (Join-Path $src $k); (Join-Path $work $jobs[$k]) }
node (Join-Path $src "render.mjs") $work @nodeArgs
if ($LASTEXITCODE -ne 0) { throw "Rendering failed" }
foreach ($name in $jobs.Values) {
    # Re-save without an alpha channel, which App Store Connect rejects
    $b = [System.Drawing.Bitmap]::FromFile((Join-Path $work $name))
    $o = $b.Clone([System.Drawing.Rectangle]::new(0, 0, $b.Width, $b.Height), [System.Drawing.Imaging.PixelFormat]::Format24bppRgb)
    $o.Save((Join-Path $out $name), [System.Drawing.Imaging.ImageFormat]::Png); $b.Dispose(); $o.Dispose()
    Write-Host "$name rendered"
}

$header = [System.Drawing.Bitmap]::FromFile((Join-Path $out "NGA-header-universal-5244x2950.png"))
$search = [System.Drawing.Bitmap]::FromFile((Join-Path $out "NGA-search-results-3840x2560.png"))
$rows = @(
    @("iPhone portrait", $header, 1336, 44, 2520, 1664), @("iPad landscape", $header, 249, 310, 4755, 1429),
    @("iPad portrait", $header, 506, 167, 4242, 1697), @("iPhone Duo unfolded", $header, 850, 404, 3577, 1540),
    @("iPhone Duo landscape", $header, 670, 419, 3890, 1428), @("Search results card", $search, 0, 0, 3840, 2560))
$pad = 30; $rowH = 420
$sheet = New-Object System.Drawing.Bitmap 1360, ($rows.Count * ($rowH + $pad) + $pad)
$g = [System.Drawing.Graphics]::FromImage($sheet); $g.Clear([System.Drawing.Color]::WhiteSmoke); $g.InterpolationMode = "HighQualityBicubic"
$font = New-Object System.Drawing.Font "Segoe UI", 18; $y = $pad
foreach ($r in $rows) {
    $w = [int](380 * $r[4] / $r[5])
    $g.DrawString($r[0], $font, [System.Drawing.Brushes]::Black, $pad, $y)
    $g.DrawImage($r[1], [System.Drawing.Rectangle]::new($pad, $y + 36, $w, 380), [System.Drawing.Rectangle]::new($r[2], $r[3], $r[4], $r[5]), [System.Drawing.GraphicsUnit]::Pixel)
    $y += $rowH + $pad
}
$g.Dispose(); $header.Dispose(); $search.Dispose()
$sheet.Save((Join-Path $out "preview-devices.png"), [System.Drawing.Imaging.ImageFormat]::Png); $sheet.Dispose()
Write-Host "preview-devices.png written"
