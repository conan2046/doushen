[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
if ((Split-Path -Leaf $PSScriptRoot) -eq 'unity_game') {
    $projectRoot = Split-Path -Parent $PSScriptRoot
}
$sourceRoot = Join-Path $projectRoot 'client\ProjectX\res'
$luaRoot = Join-Path $projectRoot 'client\ProjectX\src'
$unityRoot = Join-Path $PSScriptRoot 'game\kapai\Assets\StreamingAssets\ProjectX\CocosAnimations'
$outputRoot = Join-Path $PSScriptRoot 'Generated\CocosAni\CharacterCoverage'
New-Item -ItemType Directory -Force -Path $outputRoot | Out-Null

$categories = @('hero', 'Monster', 'NPC', 'Ride', 'Wings', 'shenqi', 'Skill', 'UI', 'map/mapEffect', 'res2/fx', 'item')

function Normalize-RelativePath([string]$path, [string]$root) {
    return $path.Substring($root.Length + 1).Replace('\', '/')
}

function Resolve-TextureRelative([string]$aniRelative) {
    $base = $aniRelative.Substring(0, $aniRelative.Length - 4)
    $exact = Join-Path $sourceRoot ($base + '.png')
    if (Test-Path -LiteralPath $exact) { return $base + '.png' }

    if ($base -match '^Ride/(?<prefix>[BHJKYZ]_[0-4](?:_d)?)_\d+_qc(?<state>zd|pb)$') {
        return 'Ride/' + $Matches.prefix + '_qc' + $Matches.state + '.png'
    }
    if ($base -match '^Wings/[BHJKYZ]_(?<wing>\d+)_(?<state>zd|pb)$') {
        return 'Wings/W_' + $Matches.wing + '_' + $Matches.state + '.png'
    }
    if ($base -match '^Wings/[BHJKYZ]_(?<wing>\d+)_\d+_qc(?<state>zd|pb)$') {
        return 'Wings/W_' + $Matches.wing + '_' + $Matches.state + '.png'
    }
    return $null
}

$assets = [System.Collections.Generic.List[object]]::new()
$summaries = [System.Collections.Generic.List[object]]::new()
$defects = [System.Collections.Generic.List[object]]::new()

foreach ($category in $categories) {
    $sourceCategory = Join-Path $sourceRoot $category
    if (!(Test-Path -LiteralPath $sourceCategory)) { continue }
    $aniFiles = @(Get-ChildItem -LiteralPath $sourceCategory -Recurse -File -Filter '*.ani')
    $migrated = 0
    $functionalPairs = 0
    foreach ($aniFile in $aniFiles) {
        $aniRelative = Normalize-RelativePath $aniFile.FullName $sourceRoot
        $textureRelative = Resolve-TextureRelative $aniRelative
        $sourceTextureExists = $null -ne $textureRelative -and (Test-Path -LiteralPath (Join-Path $sourceRoot $textureRelative))
        $unityAniExists = Test-Path -LiteralPath (Join-Path $unityRoot $aniRelative)
        $unityTextureExists = $sourceTextureExists -and (Test-Path -LiteralPath (Join-Path $unityRoot $textureRelative))
        $isMigrated = $unityAniExists -and $unityTextureExists
        if ($sourceTextureExists) { $functionalPairs++ }
        if ($isMigrated) { $migrated++ }
        $assets.Add([ordered]@{
            category = $category
            ani = $aniRelative
            texture = if ($textureRelative) { $textureRelative } else { '' }
            pairMode = if ($textureRelative -and $textureRelative -eq ($aniRelative.Substring(0, $aniRelative.Length - 4) + '.png')) { 'exact' } elseif ($textureRelative) { 'shared-atlas' } else { 'missing' }
            sourceAniExists = $true
            sourceTextureExists = $sourceTextureExists
            unityAniExists = $unityAniExists
            unityTextureExists = $unityTextureExists
            migrated = $isMigrated
        })
        if (!$sourceTextureExists) {
            $defects.Add([ordered]@{
                type = 'MISSING_PNG'
                resource = $aniRelative.Substring(0, $aniRelative.Length - 4)
                detail = 'ANI has no exact or source-authored shared-atlas PNG mapping.'
            })
        }
    }
    $summaries.Add([ordered]@{
        category = $category
        ani = $aniFiles.Count
        functionalPairs = $functionalPairs
        migrated = $migrated
        unmigrated = $aniFiles.Count - $migrated
    })
}

$literalPattern = '(?i)(?:ImodAnim:createWithFileSync|ImodAnim:createWithFile|createAnimEffect)\s*\([^\r\n]*?["''](?<path>(?:hero|Monster|NPC|Ride|Wings|shenqi|Skill|UI|map/mapEffect|res2/fx|item)/[^"'']+)["'']'
$references = [System.Collections.Generic.List[object]]::new()
foreach ($lua in @(Get-ChildItem -LiteralPath $luaRoot -Recurse -File -Filter '*.lua')) {
    $lines = Get-Content -LiteralPath $lua.FullName -Encoding UTF8
    for ($index = 0; $index -lt $lines.Count; $index++) {
        if ($lines[$index].TrimStart().StartsWith('--')) { continue }
        foreach ($match in [regex]::Matches($lines[$index], $literalPattern)) {
            $resource = $match.Groups['path'].Value.Replace('\', '/').Replace('.ani', '').Replace('.png', '')
            $aniExists = Test-Path -LiteralPath (Join-Path $sourceRoot ($resource + '.ani'))
            $pngExists = Test-Path -LiteralPath (Join-Path $sourceRoot ($resource + '.png'))
            $references.Add([ordered]@{
                kind = 'literal-lua'
                file = Normalize-RelativePath $lua.FullName $projectRoot
                line = $index + 1
                resource = $resource
                sourceAniExists = $aniExists
                sourcePngExists = $pngExists
            })
            if (!$aniExists -or !$pngExists) {
                $defects.Add([ordered]@{
                    type = 'BROKEN_LITERAL_REFERENCE'
                    resource = $resource
                    file = Normalize-RelativePath $lua.FullName $projectRoot
                    line = $index + 1
                    detail = "Literal reference resolves to ANI=$aniExists PNG=$pngExists."
                })
            }
        }
    }
}

$dynamicChains = @(
    [ordered]@{ kind='dynamic-family'; source='client/ProjectX/src/Common/Utils.lua:2405-2445'; resourceFamily='Monster/btm{hero.pic}_{action}'; unityConsumer='CocosAniPlayer / HeroCharacterScreen'; status='migrated-runtime' },
    [ordered]@{ kind='dynamic-family'; source='client/ProjectX/src/View/Battle/BattleUnitNode.lua:316-394,1661-1741'; resourceFamily='hero|Monster/{model}_{action} plus weapon layer'; unityConsumer='CocosAniPlayer / CocosModelAniPlayer'; status='migrated-runtime' },
    [ordered]@{ kind='dynamic-family'; source='client/ProjectX/src/Common/Utils.lua:2411-2445'; resourceFamily='Ride/Wings/shenqi via ModelAni InitAni'; unityConsumer='CocosModelAniPlayer'; status='migrated-runtime' },
    [ordered]@{ kind='dynamic-family'; source='client/ProjectX/src/View/WorldMap/CurMapSubUI.lua:477-486'; resourceFamily='UI/renwuweijie|renwuweiwancheng|renwuyiwancheng'; unityConsumer='CocosUiAniBindingSet'; status='migrated-static-binding' },
    [ordered]@{ kind='dynamic-family'; source='client/ProjectX/src/View/Battle/BattleUnitNode.lua:823,1002'; resourceFamily='Skill/{runtime skill or buff path}'; unityConsumer='CocosAniPlayer'; status='player-capability-only-business-frozen' }
)

$knownTypoAni = Join-Path $sourceRoot 'res2\fx\jishourenwu.ani'
$knownTypoPng = Join-Path $sourceRoot 'res2\fx\jieshourenwu.png'
if ((Test-Path -LiteralPath $knownTypoAni) -and (Test-Path -LiteralPath $knownTypoPng)) {
    $defects.Add([ordered]@{
        type = 'SPELLING_MISMATCH'
        resource = 'res2/fx/jieshourenwu'
        detail = 'Lua and PNG use jieshourenwu; ANI is spelled jishourenwu. No substitute or rename generated.'
    })
}

$report = [ordered]@{
    generatedAtUtc = [DateTime]::UtcNow.ToString('o')
    sourceRoot = $sourceRoot.Replace('\', '/')
    unityRoot = $unityRoot.Replace('\', '/')
    policy = 'Pure frontend inventory; client/ProjectX only; steam_game excluded.'
    categories = $summaries
    totals = [ordered]@{
        ani = @($assets).Count
        functionalPairs = @($assets | Where-Object sourceTextureExists).Count
        migrated = @($assets | Where-Object migrated).Count
        unmigrated = @($assets | Where-Object { !$_.migrated }).Count
        defects = @($defects).Count
        literalLuaReferences = @($references).Count
        dynamicReferenceChains = $dynamicChains.Count
    }
    sourceDefects = $defects
    literalReferences = $references
    dynamicReferenceChains = $dynamicChains
}

$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $outputRoot 'character_animation_inventory_report.json') -Encoding UTF8
$assets | Where-Object migrated | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'migrated_animations.json') -Encoding UTF8
$assets | Where-Object { !$_.migrated } | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'unmigrated_animations.json') -Encoding UTF8
$references | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $outputRoot 'lua_animation_references.json') -Encoding UTF8

$report.totals | ConvertTo-Json -Compress
