[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot
$sourceRoot = Join-Path $projectRoot 'client\ProjectX'
$sourceResRoot = Join-Path $sourceRoot 'res'
$unityAnimationRoot = Join-Path $PSScriptRoot 'game\kapai\Assets\StreamingAssets\ProjectX\CocosAnimations'
$inventoryRoot = Join-Path $PSScriptRoot 'Generated\CocosAni\CharacterCoverage'
$outputRoot = Join-Path $PSScriptRoot 'Generated\CocosAni\SourceDefects'
$inventoryPath = Join-Path $inventoryRoot 'character_animation_inventory_report.json'

if (!(Test-Path -LiteralPath $inventoryPath)) {
    throw "Required inventory is missing: $inventoryPath"
}

New-Item -ItemType Directory -Force -Path $outputRoot | Out-Null
$inventory = Get-Content -LiteralPath $inventoryPath -Raw -Encoding UTF8 | ConvertFrom-Json
$records = [System.Collections.Generic.List[object]]::new()

function Test-RelativeFile([string]$root, [string]$relativePath) {
    return Test-Path -LiteralPath (Join-Path $root $relativePath.Replace('/', '\'))
}

foreach ($defect in @($inventory.sourceDefects)) {
    $resource = [string]$defect.resource
    $cluster = $resource
    $classification = 'UNCLASSIFIED_SOURCE_DEFECT'
    $impact = 'REVIEW_REQUIRED'
    $referenceState = 'NO_DIRECT_REFERENCE_FOUND'
    $canonicalAni = ''
    $canonicalPng = ''
    $canonicalAniSourceExists = $false
    $canonicalPngSourceExists = $false
    $canonicalAniUnityExists = $false
    $canonicalPngUnityExists = $false
    $evidence = ''
    $recovery = ''

    if ($defect.type -eq 'MISSING_PNG' -and $resource -match '^Ride/(?<profession>[BHJKYZ])_(?<weapon>[1-4])_(?<mount>\d+)_qc(?<state>zd|pb)$') {
        $classification = 'INACTIVE_LEGACY_RIDE_WEAPON_ANI'
        $impact = 'NO_CURRENT_RUNTIME_IMPACT'
        $referenceState = 'NOT_CONSTRUCTED_BY_CURRENT_COCOS_CPP'
        $canonicalAni = "Ride/$($Matches.profession)_$($Matches.weapon)_d_$($Matches.mount)_qc$($Matches.state).ani"
        $canonicalPng = "Ride/$($Matches.profession)_$($Matches.weapon)_d_qc$($Matches.state).png"
        $canonicalAniSourceExists = Test-RelativeFile $sourceResRoot $canonicalAni
        $canonicalPngSourceExists = Test-RelativeFile $sourceResRoot $canonicalPng
        $canonicalAniUnityExists = Test-RelativeFile $unityAnimationRoot $canonicalAni
        $canonicalPngUnityExists = Test-RelativeFile $unityAnimationRoot $canonicalPng
        $evidence = 'Cocos ModelAni..cpp:1416-1424 always inserts _d_ for mounted weapon ANI/PNG; the non-_d ANI is not selected. A complete _d_ sibling pair exists.'
        $recovery = 'Keep frozen as an unused source orphan. Do not synthesize a PNG or alias it in Unity.'
    }
    elseif ($resource -eq 'Skill/skill_5_h_l') {
        $classification = 'UNREFERENCED_SKILL_ANI_WITHOUT_PNG'
        $impact = 'BUSINESS_FROZEN_DYNAMIC_RISK'
        $referenceState = 'NO_LITERAL_REFERENCE;_SKILL_PATHS_ARE_DYNAMIC'
        $cluster = 'Skill/skill_5_h_l'
        $evidence = 'ANI exists, matching PNG does not exist, no literal Lua/C++ reference was found, and battle skill resource selection is dynamic.'
        $recovery = 'Source owner must identify the intended texture/config binding before migration. Do not guess a substitute PNG.'
    }
    elseif ($resource -in @('res2/fx/jishourenwu', 'res2/fx/jieshourenwu')) {
        $classification = 'ACTIVE_LITERAL_SPELLING_MISMATCH'
        $impact = 'ACTIVE_SOURCE_REFERENCE_BROKEN'
        $referenceState = 'LUA_LITERAL_AT_LUILOGIC_498;PNG_PRELOAD_AT_510'
        $cluster = 'res2/fx/jieshourenwu-jishourenwu'
        $canonicalAni = 'res2/fx/jishourenwu.ani'
        $canonicalPng = 'res2/fx/jieshourenwu.png'
        $canonicalAniSourceExists = Test-RelativeFile $sourceResRoot $canonicalAni
        $canonicalPngSourceExists = Test-RelativeFile $sourceResRoot $canonicalPng
        $canonicalAniUnityExists = Test-RelativeFile $unityAnimationRoot $canonicalAni
        $canonicalPngUnityExists = Test-RelativeFile $unityAnimationRoot $canonicalPng
        $evidence = 'LUILogic.lua:498 loads res2/fx/jieshourenwu, line 510 preloads jieshourenwu.png, but the ANI filename is jishourenwu.ani.'
        $recovery = 'Fix the source naming/reference atomically, then rerun inventory and migration. No Unity-only alias is generated.'
    }

    $records.Add([pscustomobject][ordered]@{
        rawType = [string]$defect.type
        resource = $resource
        issueCluster = $cluster
        classification = $classification
        runtimeImpact = $impact
        referenceState = $referenceState
        sourceAniExists = Test-RelativeFile $sourceResRoot ($resource + '.ani')
        sourcePngExists = Test-RelativeFile $sourceResRoot ($resource + '.png')
        canonicalAni = $canonicalAni
        canonicalPng = $canonicalPng
        canonicalAniSourceExists = $canonicalAniSourceExists
        canonicalPngSourceExists = $canonicalPngSourceExists
        canonicalAniUnityExists = $canonicalAniUnityExists
        canonicalPngUnityExists = $canonicalPngUnityExists
        sourceFile = if ($defect.file) { [string]$defect.file } else { '' }
        sourceLine = if ($defect.line) { [int]$defect.line } else { 0 }
        evidence = $evidence
        recovery = $recovery
    })
}

$classificationCounts = @($records | Group-Object classification | Sort-Object Name | ForEach-Object {
    [ordered]@{ classification = $_.Name; count = $_.Count }
})
$impactCounts = @($records | Group-Object runtimeImpact | Sort-Object Name | ForEach-Object {
    [ordered]@{ runtimeImpact = $_.Name; count = $_.Count }
})
$clusterCount = @($records.issueCluster | Sort-Object -Unique).Count
$rideCanonicalPairFailures = @($records | Where-Object {
    $_.classification -eq 'INACTIVE_LEGACY_RIDE_WEAPON_ANI' -and
    (!$_.canonicalAniSourceExists -or !$_.canonicalPngSourceExists -or !$_.canonicalAniUnityExists -or !$_.canonicalPngUnityExists)
}).Count

$errors = [System.Collections.Generic.List[string]]::new()
if (@($records).Count -ne @($inventory.sourceDefects).Count) { $errors.Add('Deep-audit record count differs from source inventory.') }
if ($rideCanonicalPairFailures -ne 0) { $errors.Add("$rideCanonicalPairFailures inactive Ride records lack a complete canonical source/Unity sibling pair.") }
if (@($records | Where-Object classification -eq 'UNCLASSIFIED_SOURCE_DEFECT').Count -ne 0) { $errors.Add('One or more source defects remain unclassified.') }

$report = [ordered]@{
    generatedAtUtc = [DateTime]::UtcNow.ToString('o')
    policy = 'Read-only Cocos source audit; Unity-only reporting; no business integration and no source aliases.'
    sourceInventory = $inventoryPath.Replace('\', '/')
    summary = [ordered]@{
        rawDefectRecords = @($records).Count
        uniqueIssueClusters = $clusterCount
        inactiveLegacyRideRecords = @($records | Where-Object classification -eq 'INACTIVE_LEGACY_RIDE_WEAPON_ANI').Count
        unreferencedSkillRecords = @($records | Where-Object classification -eq 'UNREFERENCED_SKILL_ANI_WITHOUT_PNG').Count
        activeSpellingMismatchRecords = @($records | Where-Object classification -eq 'ACTIVE_LITERAL_SPELLING_MISMATCH').Count
        activeBrokenReferenceClusters = @($records | Where-Object runtimeImpact -eq 'ACTIVE_SOURCE_REFERENCE_BROKEN' | Select-Object -ExpandProperty issueCluster -Unique).Count
        rideCanonicalPairFailures = $rideCanonicalPairFailures
        unclassified = @($records | Where-Object classification -eq 'UNCLASSIFIED_SOURCE_DEFECT').Count
    }
    sourceRules = @(
        [ordered]@{ source = 'client/ProjectX/frameworks/runtime-src/Classes/Game/MapObj/ModelAni..cpp:1416-1424'; rule = 'Mounted weapon paths insert _d_ and then append mount png/ani affixes.' },
        [ordered]@{ source = 'client/ProjectX/src/Logic/LUILogic.lua:498,510'; rule = 'Task receive effect literally loads jieshourenwu and preloads jieshourenwu.png.' },
        [ordered]@{ source = 'client/ProjectX/src/View/Battle/BattleUnitNode.lua:823,1002'; rule = 'Skill/buff animation paths can be selected dynamically; missing files stay business-frozen.' }
    )
    classificationCounts = $classificationCounts
    impactCounts = $impactCounts
    records = $records
    errors = $errors
    warnings = @()
}

$jsonPath = Join-Path $outputRoot 'animation_source_defect_deep_audit.json'
$csvPath = Join-Path $outputRoot 'animation_source_defect_deep_audit.csv'
$markdownPath = Join-Path $outputRoot 'animation_source_defect_deep_audit.md'
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $jsonPath -Encoding UTF8
$records | Export-Csv -LiteralPath $csvPath -NoTypeInformation -Encoding UTF8

$markdown = @"
# Cocos ANI 源缺陷深度审计

- 原始缺陷记录：$($report.summary.rawDefectRecords)
- 唯一问题簇：$($report.summary.uniqueIssueClusters)
- 当前 C++ 不会选中的旧坐骑武器 ANI：$($report.summary.inactiveLegacyRideRecords)
- 无 PNG、无直接引用的技能 ANI：$($report.summary.unreferencedSkillRecords)
- 活跃拼写错配记录：$($report.summary.activeSpellingMismatchRecords)（唯一活跃断链 $($report.summary.activeBrokenReferenceClusters) 条）
- 坐骑规范兄弟 ANI/PNG 在源与 Unity 均完整：$($report.summary.inactiveLegacyRideRecords - $report.summary.rideCanonicalPairFailures)/$($report.summary.inactiveLegacyRideRecords)
- 未分类：$($report.summary.unclassified)
- 错误：$(@($report.errors).Count)

## 结论

1. 240 条 Ride/* 缺 PNG 记录属于非 _d_ 的旧坐骑武器 ANI。Cocos ModelAni..cpp:1416-1424 当前只构造 _d_ 路径；对应规范 _d_ ANI/PNG 在源目录和 Unity 中均完整，因此冻结，不生成别名。
2. Skill/skill_5_h_l.ani 没有同名 PNG，也没有字面引用；技能路径存在动态构造，只标记为业务冻结风险，禁止猜测贴图。
3. res2/fx/jieshourenwu 是唯一已证实的活跃断链：Lua/PNG 为 jieshou...，ANI 为 jishou...。应在源侧统一命名后再迁移，Unity 不制造兼容别名。

## 输出

- JSON：animation_source_defect_deep_audit.json
- CSV：animation_source_defect_deep_audit.csv
"@
$markdown | Set-Content -LiteralPath $markdownPath -Encoding UTF8

if ($errors.Count -gt 0) {
    throw ($errors -join ' ')
}

$report.summary | ConvertTo-Json -Compress
