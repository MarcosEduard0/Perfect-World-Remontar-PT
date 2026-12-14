$ErrorActionPreference = 'Stop'
$rootParty = Split-Path $PSScriptRoot -Parent
$ghidraParty = [IO.Path]::GetFullPath((Join-Path $rootParty '../../Ferramentas/Ghidra/investigation/tools/ghidra_11.0.3_PUBLIC'))
$projectParty = Join-Path $rootParty 'investigacao/ghidra'
if (Test-Path -LiteralPath (Join-Path $projectParty 'PTBetaStatic.gpr')) { throw 'Projeto já existe; preserve-o. Use -process em nova consulta somente leitura.' }
$env:JAVA_HOME = 'C:\Program Files\Java\jdk-17'
$cacheParty = Join-Path $projectParty 'cache'
$env:APPDATA = $cacheParty
$env:LOCALAPPDATA = $cacheParty
$env:_JAVA_OPTIONS = '-Duser.home="' + $cacheParty + '"'
$scriptPathsParty = $PSScriptRoot + ';' + (Join-Path $env:USERPROFILE '.codex/skills/automacao-windows-ghidra/scripts')
$nativeArgumentsParty = @($projectParty, 'PTBetaStatic', '-import', (Join-Path $rootParty 'entradas/binarios/elementclient_64_beta.exe'),
    '-noanalysis', '-max-cpu', '2', '-scriptPath', $scriptPathsParty,
    '-postScript', 'PrepareParty.java', (Join-Path $rootParty 'evidencias/cliente/funcoes-pdata.tsv'),
    '-postScript', 'ExportAutomationEvidence.java', (Join-Path $rootParty 'evidencias/cliente/ghidra'), (Join-Path $rootParty 'investigacao/ghidra/alvos-pt.txt'))
$ErrorActionPreference = 'Continue'
& (Join-Path $ghidraParty 'support/analyzeHeadless.bat') @nativeArgumentsParty 2>&1 | ForEach-Object { $_.ToString() } | Tee-Object -FilePath (Join-Path $projectParty 'analise-pt-beta.log')
if ($LASTEXITCODE) { throw "Ghidra encerrou com código $LASTEXITCODE" }
exit 0
