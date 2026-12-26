# PowerShell Script to run the AppHost with proper configuration
Write-Host "Starting CloudNative Application Host..." -ForegroundColor Cyan
Write-Host ""
Write-Host "Using HTTP mode to avoid port conflicts and certificate issues" -ForegroundColor Yellow
Write-Host ""

# Kill only Aspire-related processes (NOT all dotnet — that kills VS Code tooling)
Write-Host "Stopping existing Aspire/AppHost processes..." -ForegroundColor Magenta

# Kill by known Aspire process names
$aspireNames = @("CloudNative.AppHost", "aspire-dashboard", "dcp", "dcpctrl")
$killed = 0
foreach ($name in $aspireNames) {
    $procs = Get-Process -Name $name -ErrorAction SilentlyContinue
    if ($procs) {
        $procs | Stop-Process -Force -ErrorAction SilentlyContinue
        $killed += $procs.Count
        Write-Host "  Stopped $($procs.Count) $name process(es)" -ForegroundColor Yellow
    }
}

# Kill dotnet processes whose command line references this AppHost project
$appHostPath = "$PSScriptRoot\src\Orchestrator\CloudNative.AppHost"
$dotnetProcs = Get-Process -Name "dotnet" -ErrorAction SilentlyContinue
foreach ($proc in $dotnetProcs) {
    try {
        $cmdLine = (Get-CimInstance Win32_Process -Filter "ProcessId = $($proc.Id)" -ErrorAction SilentlyContinue).CommandLine
        if ($cmdLine -and $cmdLine -match "CloudNative\.AppHost|CloudNative\.ApiService|CloudNative\.Web|CloudNative\.Agent|CloudNative\.AIService|CloudNative\.BrowserAgent|CloudNative\.KnowledgeSearch|CloudNative\.WebCrawler|CloudNative\.Gateway") {
            Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
            $killed++
            Write-Host "  Stopped dotnet AppHost child (PID $($proc.Id))" -ForegroundColor Yellow
        }
    } catch { }
}

if ($killed -eq 0) {
    Write-Host "  No existing Aspire processes found." -ForegroundColor Green
} else {
    Write-Host "  Cleanup done ($killed process(es) stopped)." -ForegroundColor Green
    Start-Sleep -Seconds 2
}

# Build solution before launching AppHost
Write-Host "Building solution (CloudNative.slnx)..." -ForegroundColor Magenta
Push-Location $PSScriptRoot
try {
    dotnet build "CloudNative.slnx" --no-restore --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Solution build failed. Please fix the build errors and try again." -ForegroundColor Red
        exit $LASTEXITCODE
    }
}
finally {
    Pop-Location
}

# Free Aspire ports that may still be bound after killing dotnet processes
$aspirePorts = @(20078, 15271, 17052, 19247)
Write-Host "Checking Aspire ports ($($aspirePorts -join ', '))..." -ForegroundColor Magenta
foreach ($port in $aspirePorts) {
    $conns = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    $procIds = $conns | Select-Object -ExpandProperty OwningProcess -Unique
    foreach ($procId in $procIds) {
        if ($procId -gt 0) {
            $procName = (Get-Process -Id $procId -ErrorAction SilentlyContinue).Name
            Stop-Process -Id $procId -Force -ErrorAction SilentlyContinue
            Write-Host "  Freed port $port (PID $procId / $procName)" -ForegroundColor Yellow
        }
    }
}
# Wait until ports are actually released
$waited = 0
$maxWait = 15
while ($waited -lt $maxWait) {
    $busy = $aspirePorts | Where-Object { Get-NetTCPConnection -LocalPort $_ -ErrorAction SilentlyContinue }
    if (-not $busy) { break }
    Start-Sleep -Seconds 1
    $waited++
}
if ($waited -gt 0) { Write-Host "  Waited ${waited}s for ports to release." -ForegroundColor Yellow }
if ($waited -ge $maxWait) {
    $stillBusy = $aspirePorts | Where-Object { Get-NetTCPConnection -LocalPort $_ -ErrorAction SilentlyContinue }
    Write-Host ""
    Write-Host "  ERROR: Ports still in use after ${maxWait}s: $($stillBusy -join ', ')" -ForegroundColor Red
    Write-Host "  Please close the application(s) using those ports and try again." -ForegroundColor Red
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}

# Wait until ports are actually released
$waited = 0
$maxWait = 15
while ($waited -lt $maxWait) {
    $busy = $aspirePorts | Where-Object { Get-NetTCPConnection -LocalPort $_ -ErrorAction SilentlyContinue }
    if (-not $busy) { break }
    Start-Sleep -Seconds 1
    $waited++
}
if ($waited -gt 0) { Write-Host "  Waited ${waited}s for ports to release." -ForegroundColor Yellow }
if ($waited -ge $maxWait) {
    $stillBusy = $aspirePorts | Where-Object { Get-NetTCPConnection -LocalPort $_ -ErrorAction SilentlyContinue }
    Write-Host ""
    Write-Host "  ERROR: Ports still in use after ${maxWait}s: $($stillBusy -join ', ')" -ForegroundColor Red
    Write-Host "  Please close the application(s) using those ports and try again." -ForegroundColor Red
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}
