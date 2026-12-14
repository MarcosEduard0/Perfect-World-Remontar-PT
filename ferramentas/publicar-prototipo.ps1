$ErrorActionPreference = 'Stop'
$rootPrototype = Split-Path $PSScriptRoot -Parent
$destinationPrototype = Join-Path $rootPrototype 'app'
$projectPrototype = Join-Path $rootPrototype 'dotnet/RemontarPT/RemontarPT.csproj'
$executablePrototype = Join-Path $destinationPrototype 'RemontarPT.exe'
$openPrototype = @(Get-Process -Name 'RemontarPT' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $executablePrototype })
if ($openPrototype.Count) { throw 'Feche o prototipo antes de publicar uma nova compilacao.' }
& dotnet publish $projectPrototype -c Release -r win-x64 --self-contained false -o $destinationPrototype --nologo
if ($LASTEXITCODE) { throw "Falha ao publicar: $LASTEXITCODE" }
Write-Output $executablePrototype
