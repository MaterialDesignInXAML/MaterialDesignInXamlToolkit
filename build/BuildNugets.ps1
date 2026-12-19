param(
  [string]$MDIXVersion = "1.0.0",
  [string]$MDIXColorsVersion = "1.0.0",
  [string]$MDIXMahAppsVersion = "1.0.0"
)

$year = [System.DateTime]::Now.ToString("yyyy")
$copyright = "Copyright $year James Willock/Mulholland Software Ltd"
$configuration = "Release"

# A global PackageVersion would also override the versions of referenced projects.
$packOptions = @(
  "-p:MDIXPackageVersion=$MDIXVersion"
  "-p:MDIXColorsPackageVersion=$MDIXColorsVersion"
  "-p:MDIXMahAppsPackageVersion=$MDIXMahAppsVersion"
  "-p:Copyright=$copyright"
)

Push-Location (Join-Path $PSScriptRoot "..")
try {
  foreach ($project in @(
    "src/MaterialDesignColors.Wpf/MaterialDesignColors.Wpf.csproj"
    "src/MaterialDesign3.MaterialColorUtilities/MaterialColorUtilities.csproj"
    "src/MaterialDesignThemes.Wpf/MaterialDesignThemes.Wpf.csproj"
    "src/MaterialDesignThemes.MahApps/MaterialDesignThemes.MahApps.csproj"
  )) {
    dotnet pack $project -c $configuration @packOptions --no-build -o "."
    if ($LASTEXITCODE -ne 0) { throw "Failed to pack $project" }
  }
}
finally {
  Pop-Location
}
