$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "WpfApp\WpfApp.csproj"
$localDotNet = Join-Path $root ".dotnet\dotnet.exe"
$dotnet = $null

function Has-Sdk([string]$path) {
    if ([string]::IsNullOrWhiteSpace($path) -or -not (Test-Path $path)) { return $false }
    try {
        $list = & $path --list-sdks 2>$null
        return ($LASTEXITCODE -eq 0 -and $null -ne $list -and @($list).Count -gt 0)
    }
    catch { return $false }
}

$command = Get-Command dotnet.exe -ErrorAction SilentlyContinue
if ($command -and (Has-Sdk $command.Source)) {
    $dotnet = $command.Source
}
elseif (Has-Sdk $localDotNet) {
    $dotnet = $localDotNet
}
else {
    $installDir = Join-Path $root ".dotnet"
    New-Item -ItemType Directory -Path $installDir -Force | Out-Null
    $installer = Join-Path $env:TEMP "dotnet-install-wpfapp.ps1"
    Write-Host "Instalando o compilador .NET localmente. Aguarde..." -ForegroundColor Yellow
    Invoke-WebRequest -UseBasicParsing -Uri "https://dot.net/v1/dotnet-install.ps1" -OutFile $installer
    & powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File $installer -Channel "8.0" -Architecture "x64" -InstallDir $installDir -NoPath
    if ($LASTEXITCODE -ne 0 -or -not (Has-Sdk $localDotNet)) {
        throw "Nao foi possivel instalar o .NET SDK automaticamente."
    }
    $dotnet = $localDotNet
}

$env:DOTNET_ROOT = Split-Path -Parent $dotnet
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:DOTNET_NOLOGO = "1"
$env:NUGET_PACKAGES = Join-Path $root ".packages"

Write-Host "Restaurando e compilando..." -ForegroundColor Cyan
& $dotnet build $project -c Debug --nologo --configfile (Join-Path $root "NuGet.Config")
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$exe = Join-Path $root "WpfApp\bin\Debug\net46\WpfApp.exe"
if (-not (Test-Path $exe)) {
    throw "A compilacao terminou sem gerar WpfApp.exe."
}

Write-Host "" 
Write-Host "COMPILADO COM SUCESSO" -ForegroundColor Green
Write-Host $exe -ForegroundColor Green
exit 0
