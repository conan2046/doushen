param(
    [string]$WorkspaceRoot = 'D:\xuancai\Project-kapai'
)

$ErrorActionPreference = 'Stop'
$sourceRes = Join-Path $WorkspaceRoot 'client\ProjectX\res'
$sourceLua = Join-Path $WorkspaceRoot 'client\ProjectX\src'
$soundRoot = Join-Path $sourceRes 'res2\Sound'
$unityRoot = Join-Path $WorkspaceRoot 'unity_game\game\kapai'
$destinationRoot = Join-Path $unityRoot 'Assets\StreamingAssets\ProjectX\CocosAudio\res2\Sound'
$outputRoot = Join-Path $WorkspaceRoot 'unity_game\Generated\CocosAudio\Inventory'
New-Item -ItemType Directory -Force -Path $outputRoot,$destinationRoot | Out-Null

function Normalize-Key([string]$value) {
    if ([string]::IsNullOrWhiteSpace($value)) { return '' }
    $key = $value.Trim().Replace('\','/')
    $key = $key -replace '^res2/Sound/',''
    $key = $key -replace '\.(mp3|ogg|wav)$',''
    return $key
}

function Relative-Path([string]$basePath, [string]$fullPath) {
    return [IO.Path]::GetRelativePath($basePath,$fullPath).Replace('\','/')
}

$assets = @()
$assetByKey = @{}
foreach ($file in Get-ChildItem -LiteralPath $soundRoot -Recurse -File | Where-Object Extension -Match '^\.(mp3|ogg|wav)$') {
    $relative = Relative-Path $soundRoot $file.FullName
    $key = Normalize-Key $relative
    $record = [ordered]@{
        key = $key
        source = 'res2/Sound/' + $relative
        extension = $file.Extension.ToLowerInvariant()
        bytes = $file.Length
        sha256 = (Get-FileHash -Algorithm SHA256 -LiteralPath $file.FullName).Hash
        referenced = $false
        migrated = $false
        destination = ''
        destinationSha256 = ''
    }
    $assets += $record
    $assetByKey[$key.ToLowerInvariant()] = $record
}

$references = @()
$seenReference = @{}
foreach ($file in Get-ChildItem -LiteralPath $sourceLua -Recurse -Filter '*.lua' -File) {
    $relativeFile = Relative-Path $WorkspaceRoot $file.FullName
    $lineNumber = 0
    foreach ($line in Get-Content -LiteralPath $file.FullName -Encoding UTF8) {
        $lineNumber++
        if ($line -match '^\s*--') { continue }
        foreach ($match in [regex]::Matches($line, '["'']([^"'']+)["'']')) {
            foreach ($piece in $match.Groups[1].Value.Split('|')) {
                $key = Normalize-Key $piece
                if (-not $key) { continue }
                $lookup = $key.ToLowerInvariant()
                if (-not $assetByKey.ContainsKey($lookup)) { continue }
                $id = "$relativeFile|$lineNumber|$lookup"
                if ($seenReference.ContainsKey($id)) { continue }
                $seenReference[$id] = $true
                $assetByKey[$lookup].referenced = $true
                $references += [ordered]@{
                    kind = 'literal-or-config'
                    file = $relativeFile
                    line = $lineNumber
                    key = $assetByKey[$lookup].key
                    source = $assetByKey[$lookup].source
                }
            }
        }
    }
}

$migratedCount = 0
foreach ($asset in $assets | Where-Object referenced) {
    $source = Join-Path $sourceRes $asset.source.Replace('/','\')
    $relative = $asset.source.Substring('res2/Sound/'.Length)
    $destination = Join-Path $destinationRoot $relative.Replace('/','\')
    New-Item -ItemType Directory -Force -Path ([IO.Path]::GetDirectoryName($destination)) | Out-Null
    Copy-Item -LiteralPath $source -Destination $destination -Force
    $asset.destination = Relative-Path $unityRoot $destination
    $asset.destinationSha256 = (Get-FileHash -Algorithm SHA256 -LiteralPath $destination).Hash
    $asset.migrated = $asset.sha256 -eq $asset.destinationSha256
    if ($asset.migrated) { $migratedCount++ }
}

$referenced = @($assets | Where-Object referenced)
$unreferenced = @($assets | Where-Object { -not $_.referenced })
$errors = @()
if ($migratedCount -ne $referenced.Count) { $errors += "SHA migration mismatch: $migratedCount/$($referenced.Count)" }
$report = [ordered]@{
    generatedAtUtc = [DateTime]::UtcNow.ToString('o')
    sourceRoot = 'client/ProjectX/res/res2/Sound'
    sourceAudio = $assets.Count
    literalReferencedAudio = $referenced.Count
    unreferencedAudio = $unreferenced.Count
    migratedAudio = $migratedCount
    references = $references.Count
    dynamicReferenceFamilies = @(
        [ordered]@{ file='client/ProjectX/src/Logic/LSoundLogic.lua'; line=7; rule='res2/Sound/<key>.mp3'; disposition='addressable-family-not-counted-as-literal-reference' },
        [ordered]@{ file='client/ProjectX/src/Logic/LBattleLogic.lua'; line=3903; rule='BattlePreloadLogic.AudioResArr -> res2/Sound/<key>.mp3'; disposition='runtime-data-family-frozen' }
    )
    errors = $errors
    warnings = @()
}

$assets | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'audio_inventory.json') -Encoding UTF8
$references | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'audio_references.json') -Encoding UTF8
$unreferenced | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'audio_unreferenced.json') -Encoding UTF8
$report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $outputRoot 'audio_inventory_report.json') -Encoding UTF8
if ($errors.Count -gt 0) { throw ($errors -join ' | ') }
$report | ConvertTo-Json -Depth 8
