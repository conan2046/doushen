$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    python "steam_game\tools\unity_migration\scan_cocos_ui_assets.py" `
        --res-root "client\ProjectX\res" `
        --out "unity_game\Generated\CocosUi"
} finally {
    Pop-Location
}
