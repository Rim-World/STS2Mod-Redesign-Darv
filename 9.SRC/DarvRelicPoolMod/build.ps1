param(
    # 可选：指定含 sts2.dll / 0Harmony.dll 的目录。默认使用 csproj 中的游戏目录。
    [string]$Sts2DataDir = '',
    # 0.113+ 才编译愚者专属内容；107/111 构建传 false。
    [ValidateSet('true', 'false')]
    [string]$Sts2HasFool = 'true'
)

$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$game = 'C:\Game\Steam\steamapps\common\Slay the Spire 2'
$godot = 'C:\Godot&GDRE\Godot_v4.5.1-stable_mono_win64\Godot_v4.5.1-stable_mono_win64_console.exe'
$modId = 'DarvRelicPoolMod'
$modOut = Join-Path $game "mods\$modId"

Write-Host '==> Build .NET assembly'
$buildArgs = @((Join-Path $root "$modId.csproj"), '-c', 'Debug', '-p:NuGetAudit=false',
    "-p:Sts2HasFool=$Sts2HasFool")
if ($Sts2DataDir) { $buildArgs += "-p:Sts2DataDir=$Sts2DataDir" }
dotnet build @buildArgs
if ($LASTEXITCODE -ne 0) { throw 'dotnet build failed' }

$dll = Join-Path $root '.godot\mono\temp\bin\Debug\DarvRelicPoolMod.dll'
$pdb = Join-Path $root '.godot\mono\temp\bin\Debug\DarvRelicPoolMod.pdb'
if (-not (Test-Path $dll)) { throw "DLL not found: $dll" }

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
Copy-Item $dll (Join-Path $modOut "$modId.dll") -Force
if (Test-Path $pdb) { Copy-Item $pdb (Join-Path $modOut "$modId.pdb") -Force }
Copy-Item (Join-Path $root "$modId.json") (Join-Path $modOut "$modId.json") -Force

Write-Host '==> Done'
