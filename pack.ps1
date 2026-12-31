# Builds the files of a release into .\release: a zip with .NET in it, a small one (-net10) for a shared .NET 10,
# and SHA256SUMS with their checksums.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$version = "$(@(([xml](Get-Content Directory.Build.props)).Project.PropertyGroup)[0].Version)".Trim()
if (Test-Path release) { Remove-Item release -Recurse -Force }
foreach ($withDotNet in $true, $false) {
    $name = "Spoke-Tabula-$version-win-x64$(if (-not $withDotNet) { '-net10' })"
    $dir = "$PSScriptRoot\release\$name"
    dotnet publish src\Tabula\Tabula.csproj -c Release -r win-x64 --self-contained $withDotNet.ToString().ToLowerInvariant() -o $dir -p:DebugType=none @args
    if ($LASTEXITCODE -ne 0) { throw 'Building Tabula failed.' }
    Copy-Item README.md, LICENSE, THIRD-PARTY-NOTICES.md $dir
    if ($withDotNet) { Copy-Item "$(Split-Path (Get-Command dotnet).Source)\ThirdPartyNotices.txt" "$dir\DOTNET-THIRD-PARTY-NOTICES.txt" }
    Compress-Archive $dir "release\$name.zip"
    Remove-Item $dir -Recurse
}

# The form sha256sum writes: hash, two spaces, name, and a plain line feed.
$sums = Get-ChildItem release -File | ForEach-Object { "$((Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant())  $($_.Name)`n" }
[IO.File]::WriteAllText("$PSScriptRoot\release\SHA256SUMS", -join $sums)
Get-ChildItem release
