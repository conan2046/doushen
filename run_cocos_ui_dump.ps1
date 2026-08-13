# Run Cocos2d-x once in UI dump mode and copy JSON dumps here.
# Keep this file ASCII-only.

param(
    [int]$Seconds = 120,
    [string]$Whitelist = "",
    [switch]$All
)

$ErrorActionPreference = 'Stop'
$UnityRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$RepoRoot = Split-Path -Parent $UnityRoot
$GameDir = Join-Path $RepoRoot 'client\ProjectX\simulator\win32'
$SourceResRoot = Join-Path $RepoRoot 'client\ProjectX\res'
$Exe = Join-Path $GameDir 'ProjectX.exe'
$Request = Join-Path $GameDir 'ui_dump_request.lua'
$DumpDir = Join-Path $UnityRoot 'Generated\CocosUi\Dumps'
$StageDir = Join-Path $UnityRoot 'Generated\CocosUi\Dumps.full-stage'
if ([string]::IsNullOrWhiteSpace($Whitelist)) {
    $Whitelist = Join-Path $UnityRoot 'ImporterV2\config\first_batch_ui_whitelist.json'
}

if (-not (Test-Path $Exe)) {
    Write-Host "[FAIL] client simulator ProjectX.exe not found: $Exe"
    exit 1
}

New-Item -ItemType Directory -Force -Path $DumpDir | Out-Null
if (Test-Path $StageDir) {
    Remove-Item -LiteralPath $StageDir -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $StageDir | Out-Null
Get-ChildItem -LiteralPath $GameDir -Filter 'ui_dump_*.json' -File -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item -LiteralPath $_.FullName -Force -ErrorAction SilentlyContinue
}
Remove-Item -LiteralPath (Join-Path $GameDir 'ui_dump_summary.lua.txt') -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath (Join-Path $GameDir 'ui_dump_load_error.txt') -Force -ErrorAction SilentlyContinue
$files = @()
if ($All) {
    $sourceRootPath = (Resolve-Path -LiteralPath $SourceResRoot).Path
    $files = @(Get-ChildItem -LiteralPath (Join-Path $SourceResRoot 'csd') -Recurse -File -Filter '*.csb' |
        ForEach-Object { $_.FullName.Substring($sourceRootPath.Length + 1).Replace('\', '/') })
} elseif (Test-Path $Whitelist) {
    $white = Get-Content -LiteralPath $Whitelist -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($white.csbFiles) {
        foreach ($item in $white.csbFiles) {
            $files += [string]$item
        }
    }
    if ($white.modules) {
        foreach ($module in $white.modules) {
            foreach ($item in $module.csb) {
                $files += [string]$item
            }
        }
    }
} else {
    Write-Host "[FAIL] whitelist not found: $Whitelist"
    exit 1
}

$files = $files |
    ForEach-Object { $_.Replace('\', '/').Trim() } |
    Where-Object { $_ -ne "" } |
    Sort-Object -Unique

if ($files.Count -eq 0) {
    Write-Host "[FAIL] whitelist has no CSB files: $Whitelist"
    exit 1
}

$luaFiles = ($files | ForEach-Object { '    "' + $_.Replace('"', '\"') + '",' }) -join "`n"
$requestText = @"
return {
  outputPrefix = "ui_dump_",
  files = {
$luaFiles
  }
}
"@
[System.IO.File]::WriteAllText($Request, $requestText, [System.Text.Encoding]::ASCII)

Get-Process -Name 'ProjectX' -ErrorAction SilentlyContinue | ForEach-Object {
    Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue
}

$proc = Start-Process -FilePath $Exe -WorkingDirectory $GameDir -PassThru
$deadline = (Get-Date).AddSeconds($Seconds)
$summary = Join-Path $GameDir 'ui_dump_summary.lua.txt'

while ((Get-Date) -lt $deadline) {
    Start-Sleep -Milliseconds 500
    if (Test-Path $summary) { break }
    if ($proc.HasExited) { break }
}

if (-not $proc.HasExited) {
    Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
}

Remove-Item -LiteralPath $Request -Force -ErrorAction SilentlyContinue

$files = Get-ChildItem -LiteralPath $GameDir -Filter 'ui_dump_*.json' -File -ErrorAction SilentlyContinue
if ($files.Count -eq 0) {
    $loadError = Join-Path $GameDir 'ui_dump_load_error.txt'
    if (Test-Path $loadError) {
        Write-Host "[FAIL] dump runner load error:"
        Get-Content -LiteralPath $loadError -Encoding UTF8
    }
    Write-Host "[FAIL] no dump json produced."
    exit 2
}

foreach ($file in $files) {
    Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $StageDir $file.Name) -Force
}

if (Test-Path $summary) {
    Copy-Item -LiteralPath $summary -Destination (Join-Path $StageDir 'ui_dump_summary.lua.txt') -Force
}

$summaryText = Get-Content -LiteralPath $summary -Raw -Encoding UTF8
$okMatch = [regex]::Match($summaryText, '(?m)^ok=(\d+)$')
$failMatch = [regex]::Match($summaryText, '(?m)^fail=(\d+)$')
$okCount = if ($okMatch.Success) { [int]$okMatch.Groups[1].Value } else { -1 }
$failCount = if ($failMatch.Success) { [int]$failMatch.Groups[1].Value } else { -1 }
if ($okCount -ne $files.Count -or $failCount -ne 0) {
    Write-Host "[FAIL] dump gate failed: expected=$($files.Count) ok=$okCount fail=$failCount"
    Write-Host "[INFO] staged output preserved at $StageDir"
    exit 3
}

Get-ChildItem -LiteralPath $DumpDir -Filter 'ui_dump_*.json' -File -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item -LiteralPath $_.FullName -Force
}
Remove-Item -LiteralPath (Join-Path $DumpDir 'ui_dump_summary.lua.txt') -Force -ErrorAction SilentlyContinue
Get-ChildItem -LiteralPath $StageDir -File | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $DumpDir $_.Name) -Force
}

Get-ChildItem -LiteralPath $GameDir -Filter 'ui_dump_*.json' -File -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item -LiteralPath $_.FullName -Force -ErrorAction SilentlyContinue
}
Remove-Item -LiteralPath $summary -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $StageDir -Recurse -Force -ErrorAction SilentlyContinue

Write-Host ("[OK] copied " + $files.Count + " dump files from client/ProjectX to " + $DumpDir)
exit 0
