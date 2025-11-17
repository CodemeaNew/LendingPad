<#
Simple helper to build the solution and run the WebApi project using IIS Express.
Run this from Windows PowerShell (not supported on macOS):

PS> .\run-webapi.ps1 -SolutionRoot 'C:\path\to\LendingPad' -Port 49834

Prerequisites:
- Visual Studio (or Build Tools) installed so `msbuild` and `iisexpress.exe` are available.
#>

param(
    [string]$SolutionRoot = "$PSScriptRoot\..",
    [int]$Port = 49834
)

$solutionRootFull = (Resolve-Path -Path $SolutionRoot).ProviderPath
$webProjectPath = Join-Path $solutionRootFull 'WebApi'
$sln = Join-Path $solutionRootFull 'SampleProject.sln'

Write-Host "Solution: $sln"
Write-Host "Web project: $webProjectPath"

if (-not (Test-Path $sln)) {
    Write-Error "Solution file not found: $sln"
    exit 1
}

Write-Host "Building solution (Debug)..."
& msbuild $sln /p:Configuration=Debug
if ($LASTEXITCODE -ne 0) { Write-Error "Build failed"; exit $LASTEXITCODE }

$iisPath = Join-Path $env:ProgramFiles 'IIS Express\iisexpress.exe'
if (-not (Test-Path $iisPath)) {
    Write-Error "IIS Express not found at $iisPath. Install IIS Express or run from Visual Studio."
    exit 1
}

Write-Host "Starting IIS Express on port $Port (Ctrl+C to stop)"
& $iisPath /path:$webProjectPath /port:$Port
