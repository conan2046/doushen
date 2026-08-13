using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    /// <summary>
    /// Hard gate for the standalone Role/Bag vertical slice. A formal UI may only be assembled
    /// from the imported Cocos prefabs whose source chain is pinned below.
    /// </summary>
    public static class ProjectXOriginalUiSourceGate
    {
        private sealed class SourceRow
        {
            public string lua;
            public string luaSha256;
            public string prefab;
            public string prefabSha256;
            public string[] requiredNodePaths;
        }

        private static readonly SourceRow[] Rows =
        {
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/MainUI.lua",
                luaSha256 = "7D99420F6D99B61C1EBD3028137AA363308BD036F10E7D89E5AE6D77733BE175",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_UImainLayer.prefab",
                prefabSha256 = "802FD8B573C7C444F1DA385A0CEF241F9D3ACC185F5A81E5BACB8DDAEE92E0EA",
                requiredNodePaths = new[]
                {
                    "Layer/Main_UI/Head",
                    "Layer/Main_UI/Head/Icon",
                    "Layer/Main_UI/ButtonGroup4/btn_Bag",
                    "Layer/Main_UI/ButtonGroup3/btn_shenjiang",
                    "Layer/Main_UI/Head/bg_Level/Value",
                    "Layer/Main_UI/Head/bg_CombatEffetiveness/Value",
                    "Layer/Main_UI/Head/bg_VIP/Value",
                    "Layer/Main_UI/EXPBar",
                    "Layer/Main_UI/Map/MapName",
                    "Layer/Main_UI/Map/Coordinate",
                    "Layer/Main_UI/Map/Time",
                    "Layer/Main_UI/Panel_QuestAndTeam",
                    "Layer/Main_UI/ButtonGroup2",
                    "Layer/Main_UI/ButtonGroup7",
                    "Layer/Main_UI/xingongneng",
                    "Layer/Main_UI/ShortcutButtonGroup/Team",
                    "Layer/Main_UI/BuffList",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Background/FirstClassBg.lua",
                luaSha256 = "1F6A0D5BDC1792981FF55151C4216C46CAACB88E1CC70EF7D601A2A9DD90F2DA",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_OneLevelLayer.prefab",
                prefabSha256 = "A4DC25EFF89916EA815180C1CCC4AE9792F50327D1077CEF14AE8A47C2041FB0",
                requiredNodePaths = new[]
                {
                    "Layer/Panel_12/Title/CloseBtn",
                    "Layer/Panel_12/Title/TitleName",
                    "Layer/Panel_12/Btn_ListView/Panel_10/Button1",
                    "Layer/GoldCheck/GoldIcon1/GoldNumBg/Num",
                    "Layer/GoldCheck/GoldIcon3/GoldNumBg/Num",
                    "Layer/GoldCheck/GoldIcon4/GoldNumBg/Num",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Role/RoleAttrUI.lua",
                luaSha256 = "1A2BED1530AA1AEB70783728CD164C3FB1C2D325B4808AB58E7C2741ED46DBC0",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleLayer.prefab",
                prefabSha256 = "DE82CB9D408F472F5AFD26A467986A88F6EC74B155E181AD2C80FF5AA9D9B52B",
                requiredNodePaths = new[]
                {
                    "Layer/Panel_12/RoleEquip",
                    "Layer/Panel_12/RoleEquip/Role/RoleNode",
                    "Layer/Panel_12/RoleEquip/EquipIcon1",
                    "Layer/Panel_12/RoleAttribute/Attribute1/IDNum",
                    "Layer/Panel_12/RoleAttribute/Attribute2/BasicBtn",
                    "Layer/Panel_12/RoleAttribute/Attribute2/AdvancBtn",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Role/RoleBagUI.lua",
                luaSha256 = "0102B5E18D885D5BBA1F189AF5E1673BEB6C61321F4183591AAF36507BDD8BCD",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_BagLayer.prefab",
                prefabSha256 = "8FA0D65164A772F2FB5A4FD4BB9A1B73344C12926C4B3FC987BFB2FDED05579E",
                requiredNodePaths = new[]
                {
                    "Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row",
                    "Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row/BagIcon1",
                    "Layer/Panel_12/RoleBag/BtnCheck/ArrangeBtn",
                    "Layer/Panel_12/RoleBag/BtnCheck/DiscardBtn",
                    "Layer/Panel_12/RoleEquip/EquipIcon1",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Pet/PetEquipSubUI.lua",
                luaSha256 = "B7686EB35B9381AA996481CC7E36E3BCC9EB2EF618F7D835B217CDA2872C6E78",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_shenjiangEquipLayer.prefab",
                prefabSha256 = "7A4AFA76466FE7EFF74C2647B9A115B270E2C4E7E5B2D7C3A71A3FA67E9570C0",
                requiredNodePaths = new[]
                {
                    "Layer/EquipUI/Bg/bg/EquipIcon1",
                    "Layer/EquipUI/Bg/Equip/ListView",
                    "Layer/EquipUI/Bg/Equip/ListView/Type_1/Equip_1",
                    "Layer/EquipUI/Bg/Equip/EquipType/Btn_1",
                    "Layer/EquipUI/Bg/Equip/CheckBox_1",
                    "Layer/EquipUI/Bg/Equip/CheckBox_2",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Common/PetEquipTipsUI.lua",
                luaSha256 = "5017F848B34410A50D18ED2C21D14451EE7F4917AD2E6931E051F9A4C9FFB7F8",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_ItemInfoLayer.prefab",
                prefabSha256 = "F96FB4FEFC1AE275E3C574E4CB39686B392BED54D1FDDD7258286A675F031CEC",
                requiredNodePaths = new[]
                {
                    "Layer/Panel",
                    "Layer/Panel_1/Panel_1_0/Image_2",
                    "Layer/Panel_1/Panel_1_0/nameLabel",
                    "Layer/Panel_1/Panel_1_0/infoListView",
                    "Layer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1",
                    "Layer/Panel_1/Panel_1_0/closeBtn",
                },
            },
        };

        private static readonly string[] ForbiddenSyntheticMarkers =
        {
            "CreatePanel(root.transform, \"TopHud\"",
            "CreatePanel(window.transform, \"EquipmentFrame\"",
            "CreateButton(root.transform, \"OpenEquipmentButton\"",
            "ProjectXStandaloneGameUI.prefab",
        };

        [MenuItem("ProjectX/Standalone Game/Validate Original UI Source Gate")]
        public static void ValidateMenu()
        {
            ValidateOrThrow();
            Debug.Log("Original UI source gate passed: OneLevelLayer + RoleLayer + BagLayer.");
        }

        public static void ValidateOrThrow()
        {
            foreach (SourceRow row in Rows)
            {
                string luaPath = ResolveUnityRootRelative(row.lua);
                RequireSha(luaPath, row.luaSha256, "Lua source");
                RequireSha(ResolveAssetPath(row.prefab), row.prefabSha256, "imported Cocos prefab");

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(row.prefab);
                if (prefab == null) throw new InvalidOperationException("Missing original imported prefab: " + row.prefab);
                HashSet<string> paths = prefab.GetComponentsInChildren<CocosNodeMetadata>(true)
                    .Select(value => value.path).Where(value => !string.IsNullOrWhiteSpace(value))
                    .ToHashSet(StringComparer.Ordinal);
                foreach (string required in row.requiredNodePaths)
                    if (!paths.Contains(required))
                        throw new InvalidOperationException($"Original node path missing: {row.prefab} :: {required}");
            }

            string roleMain = ResolveUnityRootRelative("../client/ProjectX/src/View/Role/RoleMainUI.lua");
            RequireSha(roleMain, "F11543F20A04182BDA8AF0B8233D9032254F8D3F25187243C76BE2949A320126", "RoleMainUI source");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/Data/LRoleDataMgr.lua"),
                "EFDB4A23AB99D68AEB2C21870161ADB69BD74F62EE7494FAA2B0D4E087646A42", "role protocol reader");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/Data/LDataConstMgr.lua"),
                "E43312F9B0674BB31B20A698D0F3D47D0FDE03A350F5AEFD35D62DE17ACCC2A3", "function config reader");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/View/PreView/PreViewCheckControl.lua"),
                "87D2B200465A223D3E737EA5B9E9FDE23E8CF6AAA550706AD9C04C743FEECEC5", "function condition evaluator");
            RequireSha(ResolveUnityRootRelative("../server/config/xml/Function_Level.xml"),
                "1799C4FA2AA55260309806C7362BB1BBDA57C2C52746D017E2021354A8AA3F6D", "function level config");
            ValidateHeadIcons();
            RejectSyntheticUiBuilders();
        }

        private static void ValidateHeadIcons()
        {
            string[] hashes =
            {
                "A97F541F2FB970AD8C680EFF9A7323E586058CB201AFD6F9EE39260337217825",
                "8983A25DC80A38165401492E67BA5B6F7EA1F1563421DE6B99CD4D1B55467A5F",
                "B33077014FD890C2618D09FEB3BD8CA29849480FBBCD0C83EA8D84BD1A06A3D7",
                "1C843784F11DDF24FFC0CC040490C5658FE18F96490EAA4002B7A18D15598E24",
                "E70236CAFAF233248906F924113D21352D289AD19DCB8CACC0783E755695AA91",
                "B473A9BAB5FC26833661BA9A8F7B1635136A1C968D47E610BCF93B6B46D59F20",
            };
            for (int professional = 1; professional <= hashes.Length; professional++)
            {
                string file = professional + "_touxiang.png";
                RequireSha(ResolveUnityRootRelative("../client/ProjectX/res/res2/Role_Bust/" + file),
                    hashes[professional - 1], "source role bust");
                RequireSha(ResolveAssetPath("Assets/ProjectX/CocosAssets/Runtime/RoleBust/" + file),
                    hashes[professional - 1], "Unity-owned role bust");
            }
        }

        private static void RejectSyntheticUiBuilders()
        {
            string editorRoot = ResolveAssetPath("Assets/ProjectX/Migration/Editor");
            foreach (string path in Directory.GetFiles(editorRoot, "ProjectXStandalone*Builder.cs", SearchOption.TopDirectoryOnly))
            {
                string source = File.ReadAllText(path);
                foreach (string marker in ForbiddenSyntheticMarkers)
                    if (source.Contains(marker, StringComparison.Ordinal))
                        throw new InvalidOperationException($"Synthetic formal UI is forbidden: {path} contains '{marker}'.");
            }
        }

        private static string ResolveUnityRootRelative(string relative) =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", relative));

        private static string ResolveAssetPath(string assetPath) =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));

        private static void RequireSha(string path, string expected, string label)
        {
            if (!File.Exists(path)) throw new FileNotFoundException(label + " missing", path);
            using SHA256 sha = SHA256.Create();
            using FileStream stream = File.OpenRead(path);
            string actual = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
            if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"{label} SHA drift: {path}; expected={expected}; actual={actual}");
        }
    }
}
