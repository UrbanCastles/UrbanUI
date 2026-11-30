# Checks that a GitHub release tag matches the package version in the project file.
# RELEASE_TAG is empty for runs that are not releases (branch pushes and manual runs).
param(
   [string]$Tag = $env:RELEASE_TAG,
   [string]$Project = (Join-Path $PSScriptRoot '..\..\src\UrbanUI.WPF\UrbanUI.WPF.csproj')
)

$ErrorActionPreference = 'Stop'

[xml]$xml = Get-Content -LiteralPath $Project -Raw
$version = @($xml.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ }) | Select-Object -First 1
if (-not $version) {
   throw "No <Version> in $Project."
}
$version = $version.Trim()

if ($Tag) {
   $tagVersion = $Tag.Trim() -replace '^[vV]', ''
   if ($tagVersion -ne $version) {
      throw "The release tag '$Tag' does not match <Version>$version</Version> in src/UrbanUI.WPF/UrbanUI.WPF.csproj. Bump the version or fix the tag."
   }
   Write-Host "Release tag $Tag matches version $version."
}
else {
   Write-Host "No release tag; publishing version $version from the project file."
}
