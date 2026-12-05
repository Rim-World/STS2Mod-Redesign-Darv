param(
    # 主程序集编译时引用的 sts2.dll 目录。正式单包体应传 111.1 参考程序集目录。
    [string]$MainSts2DataDir = '',
    # 愚者可选程序集编译时引用的 sts2.dll 目录，默认使用已安装的 0.114。
    [string]$FoolSts2DataDir = ''
)

$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$game = 'C:\Game\Steam\steamapps\common\Slay the Spire 2'
$godot = 'C:\Godot&GDRE\Godot_v4.5.1-stable_mono_win64\Godot_v4.5.1-stable_mono_win64_console.exe'
$modId = 'DarvRelicPoolMod'
$foolRoot = Join-Path (Split-Path $root -Parent) "$modId.Fool"
$modOut = Join-Path $game "mods\$modId"

if (-not $MainSts2DataDir) {
    throw 'MainSts2DataDir is required: point it at the 0.111.1 reference directory containing sts2.dll and 0Harmony.dll.'
}
if (-not $FoolSts2DataDir) { $FoolSts2DataDir = Join-Path $game 'data_sts2_windows_x86_64' }
if (-not (Test-Path (Join-Path $MainSts2DataDir 'sts2.dll'))) { throw "sts2.dll not found under MainSts2DataDir: $MainSts2DataDir" }
if (-not (Test-Path (Join-Path $FoolSts2DataDir 'sts2.dll'))) { throw "sts2.dll not found under FoolSts2DataDir: $FoolSts2DataDir" }

# dotnet resolves relative Sts2DataDir against the project directory, not the shell location.
# Convert after the existence checks so callers may pass paths relative to the repository root.
$MainSts2DataDir = (Resolve-Path -LiteralPath $MainSts2DataDir).Path
$FoolSts2DataDir = (Resolve-Path -LiteralPath $FoolSts2DataDir).Path
Write-Host "MainSts2DataDir: $MainSts2DataDir"
Write-Host "FoolSts2DataDir: $FoolSts2DataDir"

Write-Host '==> Build main assembly (111.1-compatible surface)'
dotnet build (Join-Path $root "$modId.csproj") -t:Rebuild -c Debug -p:NuGetAudit=false "-p:Sts2DataDir=$MainSts2DataDir"
if ($LASTEXITCODE -ne 0) { throw 'main dotnet build failed' }

$mainDll = Join-Path $root ".godot\mono\temp\bin\Debug\$modId.dll"
$mainPdb = Join-Path $root ".godot\mono\temp\bin\Debug\$modId.pdb"
if (-not (Test-Path $mainDll)) { throw "DLL not found: $mainDll" }

Write-Host '==> Build optional Fool assembly (114 only)'
dotnet build (Join-Path $foolRoot "$modId.Fool.csproj") -t:Rebuild -c Debug -p:NuGetAudit=false "-p:Sts2DataDir=$FoolSts2DataDir"
if ($LASTEXITCODE -ne 0) { throw 'Fool dotnet build failed' }

$foolDll = Join-Path $foolRoot ".godot\mono\temp\bin\Debug\$modId.Fool.dll"
$foolPdb = Join-Path $foolRoot ".godot\mono\temp\bin\Debug\$modId.Fool.pdb"
if (-not (Test-Path $foolDll)) { throw "Fool DLL not found: $foolDll" }

Write-Host '==> Godot import (generate .import/.ctex metadata)'
Push-Location $root
try {
    & $godot '--headless' '--import' '--path' $root 2>&1 | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "Godot import failed: $LASTEXITCODE" }

    Write-Host '==> Godot export pck'
    New-Item -ItemType Directory -Force -Path $modOut | Out-Null
    $pck = Join-Path $modOut "$modId.pck"
    & $godot '--headless' '--export-pack' 'Windows Desktop' $pck '--path' $root 2>&1 | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "Godot export-pack failed: $LASTEXITCODE" }
}
finally {
    Pop-Location
}

Write-Host "==> Copy files to $modOut"
Copy-Item $mainDll (Join-Path $modOut "$modId.dll") -Force
if (Test-Path $mainPdb) { Copy-Item $mainPdb (Join-Path $modOut "$modId.pdb") -Force }
Copy-Item $foolDll (Join-Path $modOut "$modId.Fool.dll") -Force
if (Test-Path $foolPdb) { Copy-Item $foolPdb (Join-Path $modOut "$modId.Fool.pdb") -Force }
Copy-Item (Join-Path $root "$modId.json") (Join-Path $modOut "$modId.json") -Force

Write-Host '==> Done'
