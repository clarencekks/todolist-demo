param(
    [double]$Minutes = 10,
    [double]$WarmupSeconds = 30
)

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$dotnet = Join-Path $repoRoot '.tools/dotnet/dotnet.exe'
if (-not (Test-Path $dotnet)) { $dotnet = 'dotnet' }
$env:DOTNET_CLI_HOME = Join-Path $repoRoot '.tools/dotnet-home'
$env:NUGET_PACKAGES = Join-Path $repoRoot '.tools/nuget'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
& $dotnet run --project (Join-Path $repoRoot 'tests/Todolist.Performance') -c Release -- $Minutes $WarmupSeconds
exit $LASTEXITCODE
