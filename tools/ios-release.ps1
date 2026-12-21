# Hands the Unity iOS export to Codemagic, which turns it into a TestFlight build.
#
#   1. In Unity: Tools > iOS > Export Xcode Project for Codemagic  (writes build/ios-xcode)
#   2. Commit and push, then run:  powershell -File tools/ios-release.ps1
#
# The export is uploaded as a GitHub release asset (no LFS or 100 MB file limit there),
# then its tag is pushed. Codemagic's ios-testflight workflow starts on ios-export-* tags,
# downloads the asset and runs pods, signing and the TestFlight upload.
param(
    [string]$ExportDir = "build/ios-xcode",
    [int]$Keep = 3   # older export releases (and their tags) are deleted
)

$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

function Check($what) { if ($LASTEXITCODE -ne 0) { throw "$what failed (exit $LASTEXITCODE)" } }

if (-not (Test-Path (Join-Path $ExportDir "Unity-iPhone.xcodeproj"))) {
    throw "No Xcode project in $ExportDir. Export it first: Tools > iOS > Export Xcode Project for Codemagic."
}

# Codemagic reads codemagic.yaml from the tagged commit, so that commit must be on GitHub.
$sha = (git rev-parse HEAD).Trim()
git fetch origin --quiet; Check "git fetch"
if (-not (git branch -r --contains $sha)) {
    throw "Commit $($sha.Substring(0,7)) isn't pushed yet. Push it, then run this again."
}

$tag = "ios-export-" + (Get-Date -Format "yyyyMMdd-HHmmss")
$archive = Join-Path $env:TEMP "$tag.tar.gz"

Write-Host "Packing $ExportDir ..."
# Windows' own bsdtar: Git's GNU tar reads "C:\..." as a remote host.
& "$env:SystemRoot\System32\tar.exe" -czf $archive -C (Split-Path $ExportDir -Parent) (Split-Path $ExportDir -Leaf); Check "tar"
$mb = [math]::Round((Get-Item $archive).Length / 1MB)
Write-Host "  $archive ($mb MB)"
if ($mb -ge 2000) { throw "GitHub release assets must be under 2 GB." }

try {
    # Upload as a draft first: the tag push below starts Codemagic, and the asset must already be there.
    Write-Host "Uploading release $tag ..."
    gh release create $tag $archive --draft --target $sha --title $tag `
        --notes "Unity iOS export of $sha for Codemagic. Created by tools/ios-release.ps1."
    Check "gh release create"

    git tag $tag $sha; Check "git tag"
    git push origin $tag; Check "git push tag"
    gh release edit $tag --draft=false; Check "gh release edit"
}
finally {
    Remove-Item $archive -ErrorAction SilentlyContinue
}

Write-Host "Pushed $tag. Codemagic's ios-testflight build should start within a minute."

# Old exports are only useful for re-running a build; keep the newest few.
$old = gh release list --limit 100 --json tagName --jq '.[].tagName' |
    Where-Object { $_ -like "ios-export-*" } | Sort-Object -Descending | Select-Object -Skip $Keep
foreach ($t in $old) {
    Write-Host "Removing old export $t"
    gh release delete $t --cleanup-tag --yes
    # Only tags this PC created exist locally; Windows PowerShell reports git's "not found" as an error
    if (git tag -l $t) { git tag -d $t | Out-Null }
}
