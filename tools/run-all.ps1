param(
    [switch]$SkipRestore,
    [switch]$SkipBuild,
    [switch]$SkipMigrate,
    [switch]$NoStart,
    [string]$WebProject = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
Set-Location $repoRoot

$solutionPath = Join-Path $repoRoot "CorpTemplate.sln"
$apiProjectPath = Join-Path $repoRoot "src/CorpTemplate.Api/CorpTemplate.Api.csproj"
$adminProjectPath = Join-Path $repoRoot "ui/admin/Admin.csproj"

if (-not (Test-Path $solutionPath)) {
    throw "Solution bulunamadi: $solutionPath"
}

if (-not (Test-Path $apiProjectPath)) {
    throw "API projesi bulunamadi: $apiProjectPath"
}

if (-not (Test-Path $adminProjectPath)) {
    throw "Admin projesi bulunamadi: $adminProjectPath"
}

if (-not $SkipRestore) {
    Write-Host ">> dotnet tool restore"
    dotnet tool restore

    Write-Host ">> dotnet restore CorpTemplate.sln"
    dotnet restore CorpTemplate.sln
}

if (-not $SkipBuild) {
    Write-Host ">> dotnet build CorpTemplate.sln -c Debug"
    dotnet build CorpTemplate.sln -c Debug
}

if (-not $SkipMigrate) {
    Write-Host ">> dotnet ef database update (API startup project ile)"
    dotnet tool run dotnet-ef database update -p src/CorpTemplate.Infrastructure -s src/CorpTemplate.Api
}

if ($NoStart) {
    Write-Host "Hazirlik tamamlandi. Servisler baslatilmadi (-NoStart)."
    return
}

function Start-ProjectWindow {
    param(
        [string]$Title,
        [string]$RunCommand
    )

    Write-Host ">> Baslatiliyor: $Title"
    Start-Process powershell -WorkingDirectory $repoRoot -ArgumentList @(
        "-NoExit",
        "-Command",
        "`$Host.UI.RawUI.WindowTitle = '$Title'; $RunCommand"
    ) | Out-Null
}

function Test-LocalPortListening {
    param([int]$Port)

    $client = $null
    $asyncResult = $null

    try {
        $client = New-Object System.Net.Sockets.TcpClient
        $asyncResult = $client.BeginConnect("127.0.0.1", $Port, $null, $null)

        if (-not $asyncResult.AsyncWaitHandle.WaitOne(500)) {
            return $false
        }

        $client.EndConnect($asyncResult) | Out-Null
        return $client.Connected
    }
    catch {
        return $false
    }
    finally {
        if ($asyncResult -and $asyncResult.AsyncWaitHandle) {
            $asyncResult.AsyncWaitHandle.Close()
        }

        if ($client) {
            $client.Close()
        }
    }
}

function Wait-LocalPortListening {
    param(
        [int]$Port,
        [int]$TimeoutSeconds = 30
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        if (Test-LocalPortListening -Port $Port) {
            return $true
        }

        Start-Sleep -Milliseconds 500
    }

    return $false
}

$apiRun = 'dotnet run --project "src/CorpTemplate.Api/CorpTemplate.Api.csproj" --launch-profile https'
$adminRun = 'dotnet run --project "ui/admin/Admin.csproj" --launch-profile https'

if (Test-LocalPortListening -Port 7135) {
    Write-Host ">> CorpTemplate API zaten calisiyor (https://localhost:7135). Yeni process baslatilmadi."
}
else {
    Start-ProjectWindow -Title "CorpTemplate API" -RunCommand $apiRun
}

if (-not (Wait-LocalPortListening -Port 7135 -TimeoutSeconds 40)) {
    throw "CorpTemplate API (7135) belirtilen surede acilamadi. API penceresindeki hatayi kontrol edin."
}

Write-Host ">> CorpTemplate API hazir (https://localhost:7135)."

if (Test-LocalPortListening -Port 7271) {
    Write-Host ">> CorpTemplate Admin UI zaten calisiyor (https://localhost:7271). Yeni process baslatilmadi."
}
else {
    Start-ProjectWindow -Title "CorpTemplate Admin UI" -RunCommand $adminRun
}

if (-not [string]::IsNullOrWhiteSpace($WebProject)) {
    $webProjectFullPath = if ([System.IO.Path]::IsPathRooted($WebProject)) {
        $WebProject
    }
    else {
        Join-Path $repoRoot $WebProject
    }

    if (-not (Test-Path $webProjectFullPath)) {
        throw "Web projesi bulunamadi: $webProjectFullPath"
    }

    $webProjectRelative = [System.IO.Path]::GetRelativePath($repoRoot, $webProjectFullPath).Replace("\", "/")
    $webRun = "dotnet run --project `"$webProjectRelative`" --launch-profile https"
    Start-ProjectWindow -Title "CorpTemplate Web UI" -RunCommand $webRun
}

Write-Host ""
Write-Host "Tum servisler baslatildi."
Write-Host "API:      https://localhost:7135"
Write-Host "Admin UI: https://localhost:7271/admin"
Write-Host ""
Write-Host "Web UI eklendiginde tek komutla acmak icin:"
Write-Host "  .\tools\run-all.ps1 -WebProject ""ui/web/Web.csproj"""
