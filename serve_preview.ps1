# Serve unity_game as a local static preview root.
# Usage: pwsh -NoProfile -ExecutionPolicy Bypass -File serve_preview.ps1

param(
    [int]$Port = 8765
)

$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
$LogOut = Join-Path $Root 'preview_server.out.log'
$LogErr = Join-Path $Root 'preview_server.err.log'
$Url = "http://127.0.0.1:$Port/Generated/CocosUi/preview/ui_layout_validation.html"

$existing = Get-NetTCPConnection -LocalPort $Port -ErrorAction SilentlyContinue
if ($existing) {
    Write-Host "[INFO] port already in use: $Port"
    Write-Host $Url
    exit 0
}

$args = @('-m', 'http.server', [string]$Port, '--bind', '127.0.0.1', '--directory', $Root)
$proc = Start-Process -FilePath 'python' -ArgumentList $args -WindowStyle Hidden -RedirectStandardOutput $LogOut -RedirectStandardError $LogErr -PassThru
Start-Sleep -Milliseconds 800
Write-Host ("[OK] preview server pid=" + $proc.Id)
Write-Host $Url
