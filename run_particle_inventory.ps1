param()

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$sourceRes = Join-Path $projectRoot 'client\ProjectX\res'
$sourceLua = Join-Path $projectRoot 'client\ProjectX\src'
$sourceCsb = Join-Path $sourceRes 'csd'
$outputRoot = Join-Path $PSScriptRoot 'Generated\CocosParticles\Inventory'
$targetRoot = Join-Path $PSScriptRoot 'game\kapai\Assets\StreamingAssets\ProjectX\CocosParticles'

New-Item -ItemType Directory -Force -Path $outputRoot, $targetRoot | Out-Null

function Relative-Path([string]$base, [string]$path) {
    return [IO.Path]::GetRelativePath($base, $path).Replace('\', '/')
}

function Read-PlistDictionary([string]$path) {
    [xml]$xml = Get-Content -LiteralPath $path -Raw -Encoding UTF8
    $dict = $xml.plist.dict
    $result = @{}
    for ($i = 0; $i -lt $dict.ChildNodes.Count; $i += 2) {
        $key = $dict.ChildNodes[$i].InnerText
        $valueNode = $dict.ChildNodes[$i + 1]
        $result[$key] = $valueNode.InnerText
    }
    return $result
}

$particlePlists = @()
foreach ($file in Get-ChildItem -LiteralPath $sourceRes -Recurse -File -Filter '*.plist') {
    $raw = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8
    if ($raw -notmatch '<key>maxParticles</key>') { continue }
    $dict = Read-PlistDictionary $file.FullName
    $rel = Relative-Path $sourceRes $file.FullName
    $textureName = [string]$dict['textureFileName']
    $texturePath = if ([string]::IsNullOrWhiteSpace($textureName)) { $null } else { Join-Path $file.DirectoryName $textureName }
    $embedded = -not [string]::IsNullOrWhiteSpace([string]$dict['textureImageData'])
    $external = $texturePath -and (Test-Path -LiteralPath $texturePath -PathType Leaf)
    $particlePlists += [pscustomobject]@{
        plist = $rel
        textureFileName = $textureName
        texture = if ($external) { Relative-Path $sourceRes $texturePath } else { $null }
        textureComplete = [bool]($external -or $embedded)
        textureSource = if ($external) { 'external' } elseif ($embedded) { 'embedded' } else { 'missing' }
        embeddedTextureBytes = if ($embedded) { [Convert]::FromBase64String(([string]$dict['textureImageData'] -replace '\s', '')).Length } else { 0 }
        maxParticles = [int][double]$dict['maxParticles']
        duration = [double]$dict['duration']
        emitterType = [int][double]$dict['emitterType']
        plistSha256 = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
        textureSha256 = if ($external) { (Get-FileHash -LiteralPath $texturePath -Algorithm SHA256).Hash } else { $null }
    }
}

$references = @(
    [pscustomobject]@{ plist='CopyRes/jinbi.plist'; source='src/View/Activity/MoneyTreeUI.lua'; line=178; kind='LUA_LITERAL'; chain='MoneyTreeUI -> cc.ParticleSystemQuad:create(str)'; behavior='duration-overridden-3s; auto-remove' },
    [pscustomobject]@{ plist='CopyRes/yuanbao.plist'; source='src/View/Activity/MoneyTreeUI.lua'; line=180; kind='LUA_LITERAL'; chain='MoneyTreeUI -> type==2 -> cc.ParticleSystemQuad:create(str)'; behavior='duration-overridden-3s; auto-remove' },
    [pscustomobject]@{ plist='effect/par2986.plist'; source='src/Data/LSocialData.lua'; line=615; kind='LUA_DYNAMIC_FAMILY_RESOLVED'; chain='LCSocial:getSrcByID(2986) -> effect/par2986.plist -> cc.ParticleSystemQuad:create'; behavior='duration-overridden-8s; auto-remove; x=-frameWidth/4' },
    [pscustomobject]@{ plist='effect/par2987.plist'; source='src/Data/LSocialData.lua'; line=615; kind='LUA_DYNAMIC_FAMILY_RESOLVED'; chain='LCSocial:getSrcByID(2987) -> effect/par2987.plist -> cc.ParticleSystemQuad:create'; behavior='duration-overridden-8s; auto-remove' },
    [pscustomobject]@{ plist='effect/par2988.plist'; source='src/Data/LSocialData.lua'; line=615; kind='LUA_DYNAMIC_FAMILY_RESOLVED'; chain='LCSocial:getSrcByID(2988) -> effect/par2988.plist -> cc.ParticleSystemQuad:create'; behavior='duration-overridden-8s; auto-remove; rotation=90; y=+frameHeight/4' },
    [pscustomobject]@{ plist='res/UI/ui_common/huo.plist'; source='csd/DrawCardsLayer.csb'; line=$null; kind='CSB_STATIC'; chain='DrawCardsLayer/Position1/Particle_1 -> getResourceFile -> LuckyDrawUI duplicate'; behavior='CSB position and scale; looping plist' },
    [pscustomobject]@{ plist='Default/defaultParticle.plist'; source='csd/fanpai.csb; csd/FenjieLayer.csb; csd/Fenjie2Layer.csb; csd/PlatinumLayer.csb'; line=$null; kind='CSB_STATIC'; chain='CSB Particle nodes -> defaultParticle.plist'; behavior='CSB position and scale; looping plist' }
)

$referencedSet = @{}
foreach ($ref in $references) { $referencedSet[$ref.plist.ToLowerInvariant()] = $true }
$migrated = @()
$defects = @()
$unreferenced = @()

foreach ($item in $particlePlists) {
    $isReferenced = $referencedSet.ContainsKey($item.plist.ToLowerInvariant())
    if (-not $isReferenced) { $unreferenced += $item; continue }
    if (-not $item.textureComplete) {
        $defects += [pscustomobject]@{
            code = 'MISSING_PARTICLE_TEXTURE'
            plist = $item.plist
            textureFileName = $item.textureFileName
            detail = 'Cocos C++ resolves textureFileName relative to the plist and falls back only to textureImageData; neither source exists.'
        }
        continue
    }
    $plistSource = Join-Path $sourceRes $item.plist.Replace('/', '\')
    $plistTarget = Join-Path $targetRoot $item.plist.Replace('/', '\')
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $plistTarget) | Out-Null
    Copy-Item -LiteralPath $plistSource -Destination $plistTarget -Force
    $textureTargetSha = $null
    if ($item.textureSource -eq 'external') {
        $textureSource = Join-Path $sourceRes $item.texture.Replace('/', '\')
        $textureTarget = Join-Path $targetRoot $item.texture.Replace('/', '\')
        New-Item -ItemType Directory -Force -Path (Split-Path -Parent $textureTarget) | Out-Null
        Copy-Item -LiteralPath $textureSource -Destination $textureTarget -Force
        $textureTargetSha = (Get-FileHash -LiteralPath $textureTarget -Algorithm SHA256).Hash
    }
    $migrated += [pscustomobject]@{
        plist = $item.plist
        texture = $item.texture
        textureSource = $item.textureSource
        embeddedTextureBytes = $item.embeddedTextureBytes
        plistSha256 = $item.plistSha256
        textureSha256 = $item.textureSha256
        targetPlistSha256 = (Get-FileHash -LiteralPath $plistTarget -Algorithm SHA256).Hash
        targetTextureSha256 = $textureTargetSha
    }
}

$errors = @()
$warnings = @()
foreach ($item in $migrated) {
    if ($item.plistSha256 -ne $item.targetPlistSha256 -or ($item.textureSource -eq 'external' -and $item.textureSha256 -ne $item.targetTextureSha256)) {
        $errors += "SHA mismatch: $($item.plist)"
    }
}

$report = [ordered]@{
    generatedAtUtc = [DateTime]::UtcNow.ToString('o')
    sourceParticlePlists = $particlePlists.Count
    referencedParticlePlists = $references.Count
    completeReferencedParticlePlists = $migrated.Count
    migratedParticlePlists = $migrated.Count
    shaMatchedPlists = @($migrated | Where-Object { $_.plistSha256 -eq $_.targetPlistSha256 }).Count
    externalTextures = @($migrated | Where-Object { $_.textureSource -eq 'external' }).Count
    embeddedTextures = @($migrated | Where-Object { $_.textureSource -eq 'embedded' }).Count
    shaMatchedExternalTextures = @($migrated | Where-Object { $_.textureSource -eq 'external' -and $_.textureSha256 -eq $_.targetTextureSha256 }).Count
    sourceDefects = $defects.Count
    unreferencedParticlePlists = $unreferenced.Count
    cppSemantics = 'CCParticleSystem.cpp initWithFile/initWithDictionary: plist-relative textureFileName, then textureImageData fallback'
    errors = $errors
    warnings = $warnings
}

$jsonOptions = @{ Depth=8 }
$particlePlists | ConvertTo-Json @jsonOptions | Set-Content -LiteralPath (Join-Path $outputRoot 'particle_inventory.json') -Encoding UTF8
$references | ConvertTo-Json @jsonOptions | Set-Content -LiteralPath (Join-Path $outputRoot 'particle_references.json') -Encoding UTF8
$migrated | ConvertTo-Json @jsonOptions | Set-Content -LiteralPath (Join-Path $outputRoot 'migrated_particles.json') -Encoding UTF8
$defects | ConvertTo-Json @jsonOptions | Set-Content -LiteralPath (Join-Path $outputRoot 'particle_source_defects.json') -Encoding UTF8
$unreferenced | ConvertTo-Json @jsonOptions | Set-Content -LiteralPath (Join-Path $outputRoot 'unreferenced_particles.json') -Encoding UTF8
$report | ConvertTo-Json @jsonOptions | Set-Content -LiteralPath (Join-Path $outputRoot 'particle_inventory_report.json') -Encoding UTF8

$report | ConvertTo-Json -Depth 8
if ($errors.Count -gt 0) { exit 1 }
