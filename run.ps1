$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$apiProject = Join-Path $root "MyFirstApi\MyFirstApi.csproj"
$webProject = Join-Path $root "MyFirstApi.Web\MyFirstApi.Web.csproj"
$solution = Join-Path $root "MyFirstApi.slnx"

$apiUrl = "http://localhost:5252"
$webUrl = "http://localhost:5086"

Write-Host "Building solution..." -ForegroundColor Cyan
dotnet build $solution --nologo
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$env:ASPNETCORE_ENVIRONMENT = "Development"
$apiProc = $null
$webProc = $null

function Wait-ForUrl([string]$Url, [int]$TimeoutSeconds = 25) {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        try {
            $resp = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 2
            if ($resp.StatusCode -ge 200 -and $resp.StatusCode -lt 500) {
                return $true
            }
        }
        catch {
            Start-Sleep -Milliseconds 400
        }
    }
    return $false
}

try {
    Write-Host "Starting ASP.NET Core Web API at $apiUrl ..." -ForegroundColor Cyan
    $apiProc = Start-Process -FilePath "dotnet" `
        -ArgumentList "run --no-build --no-launch-profile --project `"$apiProject`" --urls `"$apiUrl`"" `
        -NoNewWindow -PassThru

    if (-not (Wait-ForUrl "$apiUrl/api/test/hello")) {
        Write-Warning "API did not respond in time; continuing to start frontend..."
    }

    Write-Host "Starting Blazor Student Portal at $webUrl ..." -ForegroundColor Cyan
    $webProc = Start-Process -FilePath "dotnet" `
        -ArgumentList "run --no-build --no-launch-profile --project `"$webProject`" --urls `"$webUrl`"" `
        -NoNewWindow -PassThru

    if (Wait-ForUrl $webUrl) {
        Write-Host ""
        Write-Host "Frontend ready: $webUrl" -ForegroundColor Green
        Write-Host "Swagger docs:   $apiUrl/swagger" -ForegroundColor Green
        Write-Host "Press Ctrl+C to stop both servers." -ForegroundColor Yellow
        Start-Process $webUrl
    }
    else {
        Write-Warning "Frontend started but did not respond within timeout. Open $webUrl manually."
    }

    while (-not $webProc.HasExited -and -not $apiProc.HasExited) {
        Start-Sleep -Seconds 1
    }
}
finally {
    Write-Host "`nStopping servers..." -ForegroundColor Yellow
    if ($webProc -and -not $webProc.HasExited) {
        Stop-Process -Id $webProc.Id -Force -ErrorAction SilentlyContinue
    }
    if ($apiProc -and -not $apiProc.HasExited) {
        Stop-Process -Id $apiProc.Id -Force -ErrorAction SilentlyContinue
    }
}
