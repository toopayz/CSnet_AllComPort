$ErrorActionPreference = "Stop"

# Resolve repository paths
$repoRoot = Split-Path -Parent $PSScriptRoot
$solution = Join-Path $repoRoot "CSnet_AllComPort.slnx"
$artifactsRoot = Join-Path $repoRoot "artifacts"

# Publishing configuration
$runtime = "win-x64"

$packages = @(
    @{
        Name = "ComCore.Console"
        Project = "ComCore.Console\ComCore.Console.csproj"
    },
    @{
        Name = "ComWinForm.Apps"
        Project = "ComWinForm.Apps\ComWinForm.Apps.csproj"
        Config = "Config\ComConfig.json"
    },
    @{
        Name = "ComWinForm.Demo"
        Project = "ComWinForm.Demo\ComWinForm.Demo.csproj"
        Config = "Config\ComConfig.json"
    }
)

function Invoke-DotNet {
    param(
        [string[]]$Arguments
    )

    & dotnet @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet command failed with exit code $LASTEXITCODE"
    }
}

Write-Host "`n=== Building solution ===" -ForegroundColor Cyan

Invoke-DotNet @(
    "build",
    $solution,
    "--configuration", "Release",
    "-p:EnableWindowsTargeting=true",
	"-p:RestoreSources=https://api.nuget.org/v3/index.json"
)

New-Item -ItemType Directory -Force $artifactsRoot | Out-Null

foreach ($package in $packages) {
    $name = $package.Name
    $project = Join-Path $repoRoot $package.Project
    $publishDir = Join-Path $artifactsRoot $name
    $zipPath = Join-Path $artifactsRoot "$name-$runtime.zip"
	if ($package.ContainsKey("Config")) {
		$configPath = Join-Path $publishDir $package.Config
	}

    Write-Host "`n=== Publishing $name ===" -ForegroundColor Cyan

    if (Test-Path $publishDir) {
        Remove-Item $publishDir -Recurse -Force
    }

    if (Test-Path $zipPath) {
        Remove-Item $zipPath -Force
    }

    Invoke-DotNet @(
        "publish",
        $project,
        "--configuration", "Release",
        "--runtime", $runtime,
        "--self-contained", "true",
        "-p:PublishSingleFile=true",
        "-p:IncludeNativeLibrariesForSelfExtract=true",
        "-p:EnableWindowsTargeting=true",
        "-p:RestoreSources=https://api.nuget.org/v3/index.json",
        "-o", $publishDir
    )
	
	if ($configPath -and -not (Test-Path $configPath)) {
		throw "Configuration file missing: $configPath"
	}

    # Remove debug symbols from distribution
    Get-ChildItem $publishDir -Filter "*.pdb" -File -Recurse |
        Remove-Item -Force

    Write-Host "=== Creating ZIP: $name-$runtime.zip ===" -ForegroundColor Cyan

    Compress-Archive `
        -Path (Join-Path $publishDir "*") `
        -DestinationPath $zipPath `
        -CompressionLevel Optimal `
        -Force

    Write-Host "Created: $zipPath" -ForegroundColor Green
}

Write-Host "`n=== RELEASE PACKAGES READY ===" -ForegroundColor Green

Get-ChildItem $artifactsRoot -Filter "*-$runtime.zip" |
    Select-Object Name, Length
