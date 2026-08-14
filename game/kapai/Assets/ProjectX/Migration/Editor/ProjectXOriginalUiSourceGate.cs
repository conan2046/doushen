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
            public string csb;
            public string csbSha256;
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
                csb = "../client/ProjectX/res/csd/UImainLayer.csb",
                csbSha256 = "FE912ADCB4A73A49F4BD24763CC2DC777A6CE05D3E2D000D754DA4E06D9CED35",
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
                csb = "../client/ProjectX/res/csd/OneLevelLayer.csb",
                csbSha256 = "A02CA5DAAB5950F4905EF4C76E85E17AD6428F605D327BBB281937ADA8244C0B",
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
                csb = "../client/ProjectX/res/csd/RoleLayer.csb",
                csbSha256 = "50CEC87ED8ED57A58D9D76EB4096C4B08F01B3B3368DE1B664F0AF3F8238CCA6",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleLayer.prefab",
                prefabSha256 = "D230BCF655154E0FE906C545F771CECA0C6BF75FAD03553E55382D9812B9D535",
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
                csb = "../client/ProjectX/res/csd/BagLayer.csb",
                csbSha256 = "4B38DF28F2750E28104C4864453E5BE4A72DB5DBF4FC36E01BE2BAE28B761A4E",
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
                lua = "../client/ProjectX/src/View/Role/RoleSynthesisUI.lua",
                luaSha256 = "28AF13B3CBE21CC17A63847E007AEECF4F54543D22D525DCB8EC9779FAF6481E",
                csb = "../client/ProjectX/res/csd/PropSynthesis.csb",
                csbSha256 = "DA1F0E2C0DA9182CB53BB6B89C9F402ACFB596549D77D854695F6D9409479B63",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_PropSynthesis.prefab",
                prefabSha256 = "C5756874CAE598B16BD7646013BD3612EF749AB19CFBACB2F54906D16A888088",
                requiredNodePaths = new[]
                {
                    "Layer/Panel_12/RoleBag/BagCheck/BagCheck/Row/BagIcon1",
                    "Layer/Panel_12/RoleBag/BtnCheck/ArrangeBtn",
                    "Layer/Panel_12/Synthesis/SynthesisBtn_1",
                    "Layer/Panel_12/Synthesis/SynthesisBtn_2",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Role/RoleResolve.lua",
                luaSha256 = "35472F4AE6A20374507524578DC522EC3C1DE41D128ADAFB2C33CCFA49123062",
                csb = "../client/ProjectX/res/csd/FenjieLayer.csb",
                csbSha256 = "6D68D7CE2B17228502DD39E6FFF86242BFAD779F3AC436F1598C89B38DC5A141",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_FenjieLayer.prefab",
                prefabSha256 = "0AD31B4279B5ABD06ADF89F89F1D1AC5FD4A839F0D8BC0B54FE5DBB16DBE47B9",
                requiredNodePaths = new[]
                {
                    "Layer/Panel/RoleBag/BagCheck/BagCheck/Row/BagIcon1",
                    "Layer/Panel/RoleBag/Screen/CheckBox_1",
                    "Layer/Panel/Fenjie/Btn",
                    "Layer/Panel/Fenjie/RewardBg/List",
                },
            },
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Role/PetEquipResolveUI.lua",
                luaSha256 = "BD37A6290EFFFA92CB7F44578B4513B4EF5A390EFCD023E2829802BB15ADD796",
                csb = "../client/ProjectX/res/csd/Fenjie2Layer.csb",
                csbSha256 = "3E0C25BD65BB72A3764DC479E0AA355848DC1DD021E9A61289973673F1A6FB3C",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_Fenjie2Layer.prefab",
                prefabSha256 = "9A4568735E6EB6AF46CD6AE57F6BDB1B6631B7C9A35BF78AF6595F16ED3CEF53",
                requiredNodePaths = new[]
                {
                    "Layer/Panel/RoleBag/BagCheck/BagCheck/Row/BagIcon1",
                    "Layer/Panel/RoleBag/SuitBtn",
                    "Layer/Panel/RoleBag/PositionBtn",
                    "Layer/Panel/Fenjie/Btn",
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
            new SourceRow
            {
                lua = "../client/ProjectX/src/View/Common/InputNumUI.lua",
                luaSha256 = "D9120CA26FA901B9188B05BB91B756C3272FF9AD0DA56B6DA1AE6DF2BDC69B1F",
                csb = "../client/ProjectX/res/csd/EnterNumLayer.csb",
                csbSha256 = "3E31CF756C838791F0D71D4C942E852E3D63F49BEDE1A5267567D97DB3F3B426",
                prefab = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_EnterNumLayer.prefab",
                prefabSha256 = "1F2492EDA82C2E26C0900993C1C327791C39ACBECB6DDDFE45EDAC7F490B6C06",
                requiredNodePaths = new[]
                {
                    "Layer/Panel/Bg/Close",
                    "Layer/Panel/Bg/Num/TextField",
                    "Layer/Panel/Bg/BtnList/Btn0",
                    "Layer/Panel/Bg/BtnList/Btn9",
                    "Layer/Panel/Bg/BtnList/Btn10",
                    "Layer/Panel/Bg/BtnList/Btn12",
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
                if (!string.IsNullOrWhiteSpace(row.csb))
                    RequireSha(ResolveUnityRootRelative(row.csb), row.csbSha256, "CSB source");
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
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/Data/Player/LRoleData.lua"),
                "1395166A22E7AE5114D8943E2ABAAEA88FBDA7A2069A7F0543108F6BF9576599", "protagonist equipment slot model");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/core/AppDef.lua"),
                "D566B0E9F16F05356C4867E068F9FE8E26FC35ED6743A5226E4527401E2E889F", "protagonist equipment slot enum");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/Common/Tips.lua"),
                "DF9D02435D87099AB2CADAADED24993098EACF23391A4285EB791FC68370AB8D", "original UI text table");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/NetWork/LuaNetSendMsg.lua"),
                "5911D99A311C51ED03DDC422D436BF41A56E95FE5801435FDE8FD8A7A750651B", "protagonist inventory requests");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/src/NetWork/LuaNetRecvdMsg.lua"),
                "CFE829C9797D2B83A20C027C7FBF2C342AC6F1BA9F5BBF69F8E5B6C9D5454D59", "protagonist inventory replies");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/frameworks/runtime-src/Classes/Game/Local/LocalGmData.h"),
                "6790A40AFA3ADC5E12A5C12C2ED8B97D8ADBB618D613DDA5B3A165B3B0B8B001", "single-player protagonist inventory persistence");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/frameworks/runtime-src/Classes/Game/Local/LocalServer.cpp"),
                "BB8D0CE4D15F27A3B0068B2E03DBE7E0A5243743570FD99276BC2D728B42D9D6", "single-player protagonist inventory behavior");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/res/ConfigData/item_template.dat"),
                "978F9FF8642F2131CB82302679CB4B565AE44A01EC89A410E35EB314868D3ED8", "main-character item table");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/res/ConfigData/arrt_type.dat"),
                "6C1043F5292C5E8778387E1D75AF6C027566E27D719E028E78B02A71BF294B76", "attribute name and combat-power table");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/res/ConfigData/hecheng.dat"),
                "CB9DE5E6C037D101A206F95BC4F32FDCE207BC66737998CA302AA93AE1DFADFF", "item synthesis and resolve table");
            RequireSha(ResolveUnityRootRelative("../server/config/xml/drop_matching.xml"),
                "1E9AEAA3993F176AC1C590621D3493E3B268BB11E8D81EEAC6FDAA7D51F201A0", "usable item drop mapping");
            RequireSha(ResolveUnityRootRelative("../server/config/xml/level_reward.xml"),
                "DC4C63AC0FFE92DF5969E46110EEAEDC5F06F79CDBD5170352FD7D20DF8E7C71", "level reward mapping");
            RequireSha(ResolveUnityRootRelative("../server/config/xml/reward.xml"),
                "DCF5FDB90E4DB511D5DF47ADE15B5A698187D4B28D26901B8C25AB6B43736058", "weighted reward table");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/res/csd/Plist/ui_commonPlist.plist"),
                "DAB19E3D31244F868C0A361569900C8A69F9A5505D2813FB8290703B2A0666C8", "quality-frame atlas metadata");
            RequireSha(ResolveUnityRootRelative("../client/ProjectX/res/csd/Plist/ui_commonPlist.png"),
                "C7B9DEB981026C51FAD075D81BC5856D56BF688E044529AB1135F821BA4B05DA", "quality-frame atlas texture");
            RequireSha(ResolveAssetPath("Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_03__17d520bcf3b4.png"),
                "5CF9A8516E7C61FBF41F80700FBC629B67C63B2FAFCB91489984C29EAB77A064", "quality-3 extracted frame");
            RequireSha(ResolveAssetPath("Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_06__ce4185c109cd.png"),
                "0ADF7FC9D5D78334D96C9C6C1A8F550FA63D498C21D64D38E624C24F9D8D7789", "quality-6 extracted frame");
            RequireSha(ResolveAssetPath("Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist/ui_dikuang_icon_07__9d77d1182b2a.png"),
                "9425695B813F0A8B5A09202674F99BE893547E5EA86CA7D0A78A15D3E6284DE2", "quality-7 extracted frame");
            RequireSha(ResolveAssetPath("Assets/ProjectX/Migration/Data/RoleWindow/role_window_profile.json"),
                "468DA7FC25A3D9470734AA0802F73A882CE0C314B7A334B30237BAD922858A02", "RoleWindow profile");
            RequireSha(ResolveAssetPath("Assets/ProjectX/Migration/Data/RoleWindow/main_character_inventory_seed.json"),
                "EE30F3C3F5D983F7EE07DC8F320CC2FBBE360364C4DEF1DF2CE671EBB282405A", "main-character inventory seed");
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
