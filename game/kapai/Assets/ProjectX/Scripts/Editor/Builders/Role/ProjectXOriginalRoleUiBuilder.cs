using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXOriginalRoleUiBuilder
    {
        public const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXOriginalRoleGame.unity";
        public const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXOriginalRoleScreen.prefab";
        public const string RoleWindowPrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXRoleWindow.prefab";
        public const string RoleModelPrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXRoleModelRuntime.prefab";
        private const string WorldScenePath = "Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity";
        private const string MainHudPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_UImainLayer.prefab";
        private const string FramePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_OneLevelLayer.prefab";
        private const string RolePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleLayer.prefab";
        private const string RoleCharacterPagePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleCharacterPage.prefab";
        private const string BagPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_BagLayer.prefab";
        private const string SynthesisPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_PropSynthesis.prefab";
        private const string ResolvePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_FenjieLayer.prefab";
        private const string PetEquipResolvePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_Fenjie2Layer.prefab";
        private const string PetListPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_shenjiangListLayer.prefab";
        private const string PetEquipPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_shenjiangEquipLayer.prefab";
        private const string ItemInfoPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_ItemInfoLayer.prefab";
        private const string QuantityInputPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_EnterNumLayer.prefab";
        private const string LockedTipBgPath = "Assets/ProjectX/CocosAssets/Images/Scale9/AtlasFrames/ui_commonPlist/ui_common_tipbg__c586a882d879__b10_12_10_12.png";
        private const string IconDirectory = "Assets/ProjectX/CocosAssets/Runtime/PetEquipmentIcons";
        private const string ProfilePath = "Assets/ProjectX/Migration/Data/MainWorld/main_character_profile.json";
        private const string MainHudProfilePath = "Assets/ProjectX/Migration/Data/MainHud/main_hud_profile.json";
        private const string MainHudCatalogPath = "Assets/ProjectX/Migration/Data/MainHud/main_hud_function_catalog.json";
        private const string RoleWindowProfilePath = "Assets/ProjectX/Migration/Data/RoleWindow/role_window_profile.json";
        private const string MainCharacterInventorySeedPath = "Assets/ProjectX/Migration/Data/RoleWindow/main_character_inventory_seed.json";
        private const string MainCharacterEquipmentIconDirectory = "Assets/ProjectX/CocosAssets/Runtime/MainCharacterEquipmentIcons";
        private const string ItemSourceIconDirectory = "Assets/ProjectX/CocosAssets/Runtime/ItemSourceIcons";
        private const string HeadIconDirectory = "Assets/ProjectX/CocosAssets/Runtime/RoleBust";
        private const string QualityFrameDirectory = "Assets/ProjectX/CocosAssets/Images/AtlasFrames/ui_commonPlist";
        private static readonly int[] MainCharacterEquipmentItemIds =
        {
            // 背包样本：原 AppDef 的八类主角装备 + 九类非装备物品，各保留一个真实条目。
            5001, 5021, 5041, 5061, 5081, 5101, 5121, 5141,
            475, 501, 2497, 1121, 2441, 580, 540, 2503, 1165,
            // 当前主角已穿戴的八个槽位，供 RoleEquip 点击详情使用。
            5011, 5031, 5051, 5071, 5091, 5111, 5131, 5151,
            // 当前代表配方的真实产物；合成后仍需立即可显示并继续持久化。
            502, 1817,
            // 当前真实可使用样本由服务端掉落表产生的确定奖励物。
            834, 2251,
        };
        private static readonly int[] MainCharacterEquipmentPictureIds =
        {
            201, 21200, 21300, 20400, 20500, 363, 20700, 301,
            292, 556, 3518, 5001, 10049, 580, 1802, 5008, 5010,
            205, 21205, 21305, 20405, 20505, 371, 20705, 309,
            557, 1800,
            3105, 3013,
        };
        private static readonly int[] InternalItemSourceIds = { 112, 113, 114 };
        private static readonly int[] ItemSourceIconIds =
            { 6, 9, 17, 29, 33, 34, 112, 113, 114, 210, 211, 216, 240 };
        private static readonly string[] ItemSourceIconRelativePaths =
        {
            "res2/Icon/ui_wanfa_icon/ui_icon_wanfa_diaoyu.png",
            "res2/Icon/ui_wanfa_icon/ui_icon_wanfa_nianshou.png",
            "res2/Icon/ui_wanfa_icon/ui_icon_wanfa_tiaozhanlingmo.png",
            "res2/Icon/ui_wanfa_icon/ui_icon_wanfa_cangbaotu.png",
            "res2/Icon/ui_wanfa_icon/ui_icon_wanfa_liujieshizhe.png",
            "res2/Icon/ui_wanfa_icon/ui_icon_wanfa_bangpailueduo.png",
            "res2/Icon/ui_main_icon/ui_main_icon_hecheng.png",
            "res2/Icon/ui_main_icon/ui_main_icon_lianhua.png",
            "res2/Icon/ui_main_icon/ui_main_icon_fenjie.png",
            "res2/Icon/ui_main_icon/ui_main_icon_shangcheng.png",
            "res2/Icon/ui_main_icon/ui_main_icon_shenmishangcheng.png",
            "res2/Icon/ui_main_icon/ui_main_icon_jifenshangcheng.png",
            "res2/Icon/ui_main_icon/ui_main_icon_fuben.png",
        };

        [MenuItem("ProjectX/Standalone Game/Build Original Role And Bag Scene")]
        public static void BuildMenu()
        {
            ConfigurePetIconImporters();
            ConfigureMainHudHeadImporters();
            ImportMainCharacterEquipmentIcons();
            ImportItemSourceIcons();
            ProjectXOriginalUiSourceGate.ValidateOrThrow();
            EnsureRoleModelPrefab();
            ValidateRoleCharacterPagePrefab();
            BuildScene();
            Debug.Log("Original standalone scene built from MainUI/Role/Bag/PetEquip/ItemInfo Cocos prefabs: " + ScenePath);
        }

        public static void BuildScene()
        {
            Scene scene = EditorSceneManager.OpenScene(WorldScenePath, OpenSceneMode.Single);
            GameObject previous = GameObject.Find("OriginalGameUI");
            if (previous != null) Object.DestroyImmediate(previous);
            if (Object.FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject root = new GameObject("OriginalGameUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(ProjectXLuaRuntime),
                typeof(ProjectXOriginalPetEquipmentController),
                typeof(ProjectXOriginalStandaloneGameController), typeof(ProjectXMainHudController),
                typeof(ProjectXStandaloneAcceptanceBot));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1334f, 750f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject mainHud = InstantiateOriginal(MainHudPath, "UImainLayer", root.transform);
            TextAsset mainHudProfileAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(MainHudProfilePath);
            TextAsset mainHudCatalogAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(MainHudCatalogPath);
            if (mainHudProfileAsset == null || mainHudCatalogAsset == null)
                throw new FileNotFoundException("Main HUD profile/catalog missing.");
            ProjectXMainHudProfile mainHudProfile = JsonUtility.FromJson<ProjectXMainHudProfile>(mainHudProfileAsset.text);
            root.GetComponent<ProjectXMainHudController>().Configure(mainHud, mainHudProfileAsset, mainHudCatalogAsset,
                LoadMainHudHeadSprites());

            GameObject roleWindow = CreateContainer("RoleWindow", root.transform);
            ProjectXOriginalRoleUiController roleController = roleWindow.AddComponent<ProjectXOriginalRoleUiController>();
            GameObject roleFrame = InstantiateOriginal(FramePath, "OneLevelLayer", roleWindow.transform);
            GameObject role = InstantiateOriginal(RoleCharacterPagePath, "RoleCharacterPage", roleWindow.transform);
            GameObject roleItemInfo = InstantiateOriginal(ItemInfoPath, "RoleItemInfoLayer", roleWindow.transform);
            GameObject quantityInput = InstantiateOriginal(QuantityInputPath, "RoleQuantityInputLayer", roleWindow.transform);
            Button[] roleTabs = BuildSourceTabs(roleFrame, new[] { "人物", "背包", "合成", "炼化", "分解" }, 1);
            Button roleClose = ComponentAt<Button>(roleFrame, "Layer/Panel_12/Title/CloseBtn");
            Text roleTitle = ComponentAt<Text>(roleFrame, "Layer/Panel_12/Title/TitleName");
            Button basicAttribute = EnsureButton(ProjectXOriginalRoleUiController.Find(role,
                "Layer/Panel_12/RoleAttribute/Attribute2/BasicBtn").gameObject);
            Button advancedAttribute = EnsureButton(ProjectXOriginalRoleUiController.Find(role,
                "Layer/Panel_12/RoleAttribute/Attribute2/AdvancBtn").gameObject);
            SharedRolePages sharedPages = ResolveSharedRolePages(role);
            BindFrameMoney(roleFrame, mainHudProfile);
            TextAsset roleWindowProfile = AssetDatabase.LoadAssetAtPath<TextAsset>(RoleWindowProfilePath);
            ProjectXRoleOriginalTextBindings originalText = LoadOriginalRoleTextBindings();
            if (roleWindowProfile == null) throw new FileNotFoundException("RoleWindow profile missing", RoleWindowProfilePath);
            ProjectXRoleWindowProfile roleWindowProfileData =
                JsonUtility.FromJson<ProjectXRoleWindowProfile>(roleWindowProfile.text);
            TextAsset mainCharacterInventorySeed = AssetDatabase.LoadAssetAtPath<TextAsset>(MainCharacterInventorySeedPath);
            if (mainCharacterInventorySeed == null)
                throw new FileNotFoundException("Main-character inventory seed missing", MainCharacterInventorySeedPath);

            GameObject roleModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RoleModelPrefabPath);
            if (roleModelPrefab == null) throw new FileNotFoundException("Role model runtime prefab missing", RoleModelPrefabPath);
            RectTransform roleModelAnchor = ProjectXOriginalRoleUiController.Find(role,
                "Layer/Panel_12/RoleEquip/Role/RoleNode").GetComponent<RectTransform>();
            MainCharacterEquipmentUi roleEquipmentUi = ResolveMainCharacterEquipmentViews(role);
            MainCharacterBagUi bagUi = ResolveMainCharacterBagViews(role);
            ApplyOriginalRoleTextStyle(roleFrame, role, roleTabs);
            Button arrangeBag = EnsureButton(ProjectXOriginalRoleUiController.Find(role,
                "Layer/Panel_12/RoleBag/BtnCheck/ArrangeBtn").gameObject);
            Button[] roleEquipmentButtons = Enumerable.Range(1, ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount)
                .Select(slot => EnsureButton(ProjectXOriginalRoleUiController.Find(role,
                    $"Layer/Panel_12/RoleEquip/EquipIcon{slot}").gameObject)).ToArray();
            Button roleItemInfoBackgroundClose = EnsureButton(ProjectXOriginalRoleUiController.Find(
                roleItemInfo, "Layer/Panel").gameObject);
            Button roleItemInfoClose = ComponentAt<Button>(roleItemInfo, "Layer/Panel_1/Panel_1_0/closeBtn");
            Text roleSourceButtonText = ComponentAt<Text>(roleItemInfo, "Layer/Panel_1/Panel_1_0/SystemBtn/Name");
            GameObject roleSourcePanel = ProjectXOriginalRoleUiController.Find(roleItemInfo,
                "Layer/Panel_1/Panel_1_0/Btn_ListView2").gameObject;
            RectTransform roleSourceList = ComponentAt<RectTransform>(roleItemInfo,
                "Layer/Panel_1/Panel_1_0/Btn_ListView2/List");
            Button roleSourceTemplate = ComponentAt<Button>(roleItemInfo,
                "Layer/Panel_1/Panel_1_0/SystemBtn");
            (Button[] roleItemInfoActions, Text[] roleItemInfoActionTexts) =
                BuildRoleItemInfoActionButtons(roleItemInfo, roleSourceButtonText);
            Text roleItemInfoName = ComponentAt<Text>(roleItemInfo, "Layer/Panel_1/Panel_1_0/nameLabel");
            Text roleItemInfoType = ComponentAt<Text>(roleItemInfo, "Layer/Panel_1/Panel_1_0/typeLabel");
            Text roleItemInfoPower = ComponentAt<Text>(roleItemInfo, "Layer/Panel_1/Panel_1_0/powerLabel");
            Text roleItemInfoDescription = BuildRoleItemInfoRuntimeDescription(roleItemInfo);
            (Image roleItemInfoIcon, Image roleItemInfoQualityFrame) =
                BuildRoleItemInfoIconViews(roleItemInfo);
            roleItemInfo.SetActive(false);
            Button quantityClose = ComponentAt<Button>(quantityInput, "Layer/Panel/Bg/Close");
            Button quantityDelete = EnsureButton(ProjectXOriginalRoleUiController.Find(quantityInput,
                "Layer/Panel/Bg/BtnList/Btn10").gameObject);
            Button quantityConfirm = EnsureButton(ProjectXOriginalRoleUiController.Find(quantityInput,
                "Layer/Panel/Bg/BtnList/Btn12").gameObject);
            Button[] quantityDigits = Enumerable.Range(0, 10).Select(digit => EnsureButton(
                ProjectXOriginalRoleUiController.Find(quantityInput,
                    $"Layer/Panel/Bg/BtnList/Btn{digit}").gameObject)).ToArray();
            Text quantityValue = ComponentAt<Text>(quantityInput, "Layer/Panel/Bg/Num/TextField");
            quantityInput.SetActive(false);
            Text synthesisDescription = ComponentAt<Text>(role,
                "Layer/Panel_12/Synthesis/DescribeBase/DataText");
            Text synthesisSourceName = ComponentAt<Text>(role,
                "Layer/Panel_12/Synthesis/Base1/NameBg/EquipName");
            Text synthesisSourceCount = ComponentAt<Text>(role,
                "Layer/Panel_12/Synthesis/Base1/EquipIconBg/EquipNum");
            Image synthesisSourceIcon = ComponentAt<Image>(role,
                "Layer/Panel_12/Synthesis/Base1/EquipIconBg/DataEquip");
            Text synthesisTargetName = ComponentAt<Text>(role,
                "Layer/Panel_12/Synthesis/Base2/NameBg/EquipName");
            Text synthesisTargetCount = ComponentAt<Text>(role,
                "Layer/Panel_12/Synthesis/Base2/EquipIconBg/EquipNum");
            Image synthesisTargetIcon = ComponentAt<Image>(role,
                "Layer/Panel_12/Synthesis/Base2/EquipIconBg/DataEquip");
            Button synthesisOne = EnsureButton(ProjectXOriginalRoleUiController.Find(role,
                "Layer/Panel_12/Synthesis/SynthesisBtn_1").gameObject);
            Button synthesisAll = EnsureButton(ProjectXOriginalRoleUiController.Find(role,
                "Layer/Panel_12/Synthesis/SynthesisBtn_2").gameObject);
            LockedTabTip lockedTabTip = BuildLockedTabTip(roleWindow, roleTitle);
            roleController.Configure(roleWindow, role,
                sharedPages.roleEquip,
                new[] { sharedPages.roleAttribute, sharedPages.roleBag, sharedPages.synthesis,
                    sharedPages.resolve, sharedPages.petEquipResolve }, roleClose,
                roleTabs, roleTitle, roleModelPrefab, roleModelAnchor, roleWindowProfile, originalText,
                basicAttribute, advancedAttribute,
                mainCharacterInventorySeed, roleEquipmentUi.icons, roleEquipmentUi.qualityFrames,
                MainCharacterEquipmentItemIds, LoadMainCharacterEquipmentSprites(),
                bagUi.buttons, bagUi.icons, bagUi.qualityFrames, bagUi.counts, bagUi.scroll, bagUi.layout,
                LoadQualityFrameSprites(), arrangeBag,
                roleEquipmentButtons, LoadMainCharacterItemDefinitions(roleWindowProfileData.level), LoadRoleAttributeRules(),
                roleItemInfo, roleItemInfoBackgroundClose,
                roleItemInfoClose, roleItemInfoActions, roleItemInfoActionTexts, roleItemInfoName, roleItemInfoType,
                roleItemInfoPower, roleItemInfoDescription, roleItemInfoIcon, roleItemInfoQualityFrame,
                quantityInput, quantityClose, quantityDelete, quantityConfirm, quantityDigits, quantityValue,
                synthesisDescription, synthesisSourceName, synthesisSourceCount, synthesisSourceIcon,
                synthesisTargetName, synthesisTargetCount, synthesisTargetIcon, synthesisOne, synthesisAll,
                lockedTabTip.root, lockedTabTip.label);
            ProjectXLuaRoleWindowController luaRoleWindow = roleWindow.AddComponent<ProjectXLuaRoleWindowController>();
            luaRoleWindow.Configure(roleController, roleFrame, role, roleItemInfo, quantityInput,
                roleClose, roleTabs, roleTitle);
            roleController.GetComponent<ProjectXRoleItemSourceController>().Configure(
                roleSourcePanel, roleSourceList, roleSourceTemplate,
                ItemSourceIconIds, LoadItemSourceSprites(), InternalItemSourceIds);
            roleSourceTemplate.gameObject.SetActive(false);

            PetUiBuild pet = BuildPetEquipment(root.transform);
            ProjectXOriginalPetEquipmentController petController = root.GetComponent<ProjectXOriginalPetEquipmentController>();
            petController.Configure(pet.window, pet.close, pet.partButtons, pet.itemButtons, pet.itemIcons,
                pet.itemNames, pet.itemRows, pet.equipSlots, pet.equipSlotIcons, pet.bagCount, pet.power,
                pet.detailPopup, pet.detailClose, pet.detailAction, pet.detailActionText, pet.detailName,
                pet.detailType, pet.detailDescription, pet.detailIcon, LoadCatalogIcons());

            Button openRole = EnsureButton(ProjectXOriginalRoleUiController.Find(mainHud, "Layer/Main_UI/Head").gameObject);
            Button openBag = EnsureButton(ProjectXOriginalRoleUiController.Find(mainHud, "Layer/Main_UI/ButtonGroup4/btn_Bag").gameObject);
            Button openPet = EnsureButton(ProjectXOriginalRoleUiController.Find(mainHud, "Layer/Main_UI/ButtonGroup3/btn_shenjiang").gameObject);
            AddBotAction(openRole, "open_original_role_ui");
            AddBotAction(openBag, "open_original_bag_ui");
            AddBotAction(openPet, "open_original_pet_equipment_ui");
            AddBotAction(roleTabs[0], "select_original_role_tab");
            AddBotAction(roleTabs[1], "select_original_bag_tab");
            AddBotAction(roleTabs[2], "select_original_synthesis_tab");
            AddBotAction(roleTabs[3], "select_original_resolve_tab");
            AddBotAction(roleTabs[4], "select_original_pet_equipment_resolve_tab");
            AddBotAction(basicAttribute, "select_original_role_basic_attributes");
            AddBotAction(advancedAttribute, "select_original_role_advanced_attributes");
            AddBotAction(arrangeBag, "arrange_original_role_bag");
            AddBotAction(roleEquipmentButtons[0], "open_original_role_equipped_item_info");
            AddBotAction(bagUi.buttons[0], "open_original_role_bag_item_info");
            for (int index = 0; index < roleItemInfoActions.Length; index++)
                AddBotAction(roleItemInfoActions[index], index == 0 ? "original_role_item_info_action" :
                    "original_role_item_info_action_" + index);
            AddBotAction(roleItemInfoClose, "close_original_role_item_info");
            AddBotAction(quantityDigits[1], "role_quantity_digit_1");
            AddBotAction(quantityDigits[0], "role_quantity_digit_0");
            AddBotAction(quantityDelete, "role_quantity_delete");
            AddBotAction(quantityConfirm, "role_quantity_confirm");
            AddBotAction(quantityClose, "role_quantity_close");
            AddBotAction(synthesisOne, "synthesize_selected_item_once");
            AddBotAction(synthesisAll, "synthesize_selected_item_all");
            AddBotAction(roleClose, "close_original_role_ui");
            Directory.CreateDirectory(Path.GetDirectoryName(RoleWindowPrefabPath));
            GameObject roleWindowPrefab = PrefabUtility.SaveAsPrefabAsset(roleWindow, RoleWindowPrefabPath);
            if (roleWindowPrefab == null) throw new InvalidOperationException("Failed to save dynamic RoleWindow prefab.");
            Object.DestroyImmediate(roleWindow);
            root.GetComponent<ProjectXOriginalStandaloneGameController>().Configure(mainHud, roleWindowPrefab, root.transform,
                petController, openRole, openBag, openPet, pet.close);
            AddBotAction(pet.partButtons[0], "select_original_equipment_part");
            AddBotAction(pet.itemButtons[0], "select_original_equipment_item");
            AddBotAction(pet.detailAction, "original_equipment_detail_action");
            AddBotAction(pet.equipSlots[0], "select_original_equipped_slot");
            AddBotAction(pet.close, "close_original_pet_equipment_ui");

            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(
                "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset");
            root.GetComponent<CocosUiCompatibilityRuntime>().Initialize(registry, null);
            root.GetComponent<ProjectXLuaRuntime>().ConfigureRoleBackpack(
                roleWindowProfile, mainCharacterInventorySeed,
                LoadMainCharacterItemDefinitions(roleWindowProfileData.level), LoadRoleAttributeRules(),
                MainCharacterEquipmentItemIds, LoadMainCharacterEquipmentSprites(), LoadQualityFrameSprites());
            ProjectXStandaloneAcceptanceBot bot = root.GetComponent<ProjectXStandaloneAcceptanceBot>();
            bot.compatibility = root.GetComponent<CocosUiCompatibilityRuntime>();
            bot.luaRuntime = root.GetComponent<ProjectXLuaRuntime>();
            bot.actionRoot = root.transform;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static PetUiBuild BuildPetEquipment(Transform parent)
        {
            var result = new PetUiBuild();
            result.window = CreateContainer("PetEquipmentWindow", parent);
            GameObject frame = InstantiateOriginal(FramePath, "PetOneLevelLayer", result.window.transform);
            GameObject list = InstantiateOriginal(PetListPath, "shenjiangListLayer", result.window.transform);
            GameObject equip = InstantiateOriginal(PetEquipPath, "shenjiangEquipLayer", result.window.transform);
            result.detailPopup = InstantiateOriginal(ItemInfoPath, "ItemInfoLayer", result.window.transform);
            BuildSourceTabs(frame, new[] { "信息", "技能", "升星", "装备", "修炼" }, 4);
            result.close = ComponentAt<Button>(frame, "Layer/Panel_12/Title/CloseBtn");
            ComponentAt<Text>(frame, "Layer/Panel_12/Title/TitleName").text = "装备";
            ProjectXMainHudProfile hudProfile = JsonUtility.FromJson<ProjectXMainHudProfile>(
                AssetDatabase.LoadAssetAtPath<TextAsset>(MainHudProfilePath).text);
            BindFrameMoney(frame, hudProfile);
            SetText(equip, "Layer/EquipUI/Bg/GoldIcon4/GoldNumBg/Num", "0");

            result.partButtons = Enumerable.Range(1, 6).Select(index => EnsureButton(ProjectXOriginalRoleUiController.Find(equip,
                $"Layer/EquipUI/Bg/Equip/EquipType/Btn_{index}").gameObject)).ToArray();
            result.equipSlots = Enumerable.Range(1, 6).Select(index => EnsureButton(ProjectXOriginalRoleUiController.Find(equip,
                $"Layer/EquipUI/Bg/bg/EquipIcon{index}").gameObject)).ToArray();
            result.equipSlotIcons = Enumerable.Range(1, 6).Select(index => ComponentAt<Image>(equip,
                $"Layer/EquipUI/Bg/bg/EquipIcon{index}/IconBase")).ToArray();
            result.itemRows = Enumerable.Range(1, 5).Select(index => ProjectXOriginalRoleUiController.Find(equip,
                $"Layer/EquipUI/Bg/Equip/ListView/Type_{index}").gameObject).ToArray();
            result.itemButtons = new Button[10];
            result.itemIcons = new Image[10];
            result.itemNames = new Text[10];
            for (int row = 1; row <= 5; row++)
            for (int column = 1; column <= 2; column++)
            {
                int index = (row - 1) * 2 + column - 1;
                string path = $"Layer/EquipUI/Bg/Equip/ListView/Type_{row}/Equip_{column}";
                result.itemButtons[index] = EnsureButton(ProjectXOriginalRoleUiController.Find(equip, path).gameObject);
                result.itemIcons[index] = ComponentAt<Image>(equip, path + "/Icon");
                result.itemNames[index] = ComponentAt<Text>(equip, path + "/Name/Value");
            }
            result.bagCount = ComponentAt<Text>(equip, "Layer/EquipUI/Bg/EquipHave/ValueBg/Text");
            result.power = ComponentAt<Text>(equip, "Layer/EquipUI/Bg/bg/bg_zhanli/Value");

            result.detailClose = ComponentAt<Button>(result.detailPopup, "Layer/Panel_1/Panel_1_0/closeBtn");
            result.detailAction = ComponentAt<Button>(result.detailPopup, "Layer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1");
            result.detailAction.gameObject.SetActive(true);
            Text sourceButtonText = ComponentAt<Text>(result.detailPopup, "Layer/Panel_1/Panel_1_0/SystemBtn/Name");
            GameObject actionTextObject = Object.Instantiate(sourceButtonText.gameObject, result.detailAction.transform, false);
            actionTextObject.name = "SourceButtonTitle_RuntimeClone";
            actionTextObject.SetActive(true);
            RectTransform actionTextRect = actionTextObject.GetComponent<RectTransform>();
            actionTextRect.anchorMin = Vector2.zero;
            actionTextRect.anchorMax = Vector2.one;
            actionTextRect.offsetMin = actionTextRect.offsetMax = Vector2.zero;
            result.detailActionText = actionTextObject.GetComponent<Text>();
            result.detailName = ComponentAt<Text>(result.detailPopup, "Layer/Panel_1/Panel_1_0/nameLabel");
            result.detailType = ComponentAt<Text>(result.detailPopup, "Layer/Panel_1/Panel_1_0/typeLabel");
            result.detailDescription = ComponentAt<Text>(result.detailPopup, "Layer/Panel_1/Panel_1_0/Type_2/DescribeText");
            GameObject iconNode = ProjectXOriginalRoleUiController.Find(result.detailPopup, "Layer/Panel_1/Panel_1_0/Image_2").gameObject;
            result.detailIcon = iconNode.GetComponent<Image>();
            result.detailPopup.SetActive(false);
            list.SetActive(true);
            return result;
        }

        private static Button[] BuildSourceTabs(GameObject frame, string[] names, int selectedIndex)
        {
            CocosNodeMetadata list = ProjectXOriginalRoleUiController.Find(frame, "Layer/Panel_12/Btn_ListView");
            CocosNodeMetadata template = ProjectXOriginalRoleUiController.Find(frame, "Layer/Panel_12/Btn_ListView/Panel_10");
            template.gameObject.SetActive(false);
            var result = new List<Button>();
            for (int i = 0; i < names.Length; i++)
            {
                GameObject tab = Object.Instantiate(template.gameObject, list.transform, false);
                tab.name = "Panel_10_SourceClone_" + (i + 1);
                tab.SetActive(true);
                RectTransform rect = tab.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, rect.anchoredPosition.y - i * rect.sizeDelta.y);
                Button button = tab.transform.Find("Button1").GetComponent<Button>();
                button.transform.Find("BtnName").GetComponent<Text>().text = names[i];
                button.transform.Find("ChooseBg/BtnName").GetComponent<Text>().text = names[i];
                button.transform.Find("ChooseBg").gameObject.SetActive(i == selectedIndex - 1);
                button.interactable = i != selectedIndex - 1;
                result.Add(button);
            }
            return result.ToArray();
        }

        private static void EnsureRoleModelPrefab()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RoleModelPrefabPath);
            bool existing = prefab != null;
            GameObject template = existing
                ? PrefabUtility.LoadPrefabContents(RoleModelPrefabPath)
                : new GameObject("ProjectXRoleModelRuntime", typeof(RectTransform), typeof(CocosModelAniPlayer));
            RectTransform rect = template.GetComponent<RectTransform>();
            CocosModelAniPlayer model = template.GetComponent<CocosModelAniPlayer>();
            if (rect == null || model == null || template.transform.childCount != 0)
                throw new InvalidOperationException("Role model runtime prefab must be a data-free CocosModelAniPlayer template.");
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = new Vector2(0f, 15f);
            rect.localScale = Vector3.one * 0.65f;
            SerializedObject serialized = new SerializedObject(model);
            foreach (string propertyName in new[] { "professional", "weaponEffectId", "mountId", "wingId", "artifactId" })
                serialized.FindProperty(propertyName).intValue = 0;
            serialized.FindProperty("loaded").boolValue = false;
            serialized.FindProperty("loadError").stringValue = string.Empty;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            try
            {
                if (PrefabUtility.SaveAsPrefabAsset(template, RoleModelPrefabPath) == null)
                    throw new InvalidOperationException("Failed to create role model runtime prefab.");
            }
            finally
            {
                if (existing) PrefabUtility.UnloadPrefabContents(template);
                else Object.DestroyImmediate(template);
            }
        }

        private static void ValidateRoleCharacterPagePrefab()
        {
            GameObject page = AssetDatabase.LoadAssetAtPath<GameObject>(RoleCharacterPagePath);
            if (page == null) throw new FileNotFoundException("RoleCharacterPage prefab missing", RoleCharacterPagePath);
            CocosNodeMetadata anchor = ProjectXOriginalRoleUiController.Find(page,
                "Layer/Panel_12/RoleEquip/Role/RoleNode");
            if (anchor.transform.childCount != 0)
                throw new InvalidOperationException("RoleCharacterPage RoleNode must be an empty runtime model anchor.");
            ResolveSharedRolePages(page);
            ResolveMainCharacterEquipmentViews(page);
            ResolveMainCharacterBagViews(page);
        }

        private static SharedRolePages ResolveSharedRolePages(GameObject role)
        {
            Transform panel = ProjectXOriginalRoleUiController.Find(role, "Layer/Panel_12").transform;
            Transform Required(string name) => panel.Find(name) ??
                throw new InvalidOperationException("RoleCharacterPage child missing: " + name);
            return new SharedRolePages
            {
                roleEquip = Required("RoleEquip").gameObject,
                roleAttribute = Required("RoleAttribute").gameObject,
                roleBag = Required("RoleBag").gameObject,
                synthesis = Required("Synthesis").gameObject,
                resolve = Required("RoleResolve").gameObject,
                petEquipResolve = Required("PetEquipResolve").gameObject,
            };
        }

        private static void ApplyOriginalRoleTextStyle(GameObject frame, GameObject role, Button[] tabs)
        {
            Color32 brown = new Color32(0x70, 0x3b, 0x33, 0xff);
            foreach (Text text in role.GetComponentsInChildren<Text>(true))
                text.color = text.name == "MainCharacterBagCount_Runtime" ? Color.white : brown;
            ComponentAt<Text>(frame, "Layer/Panel_12/Title/TitleName").color = new Color32(0xe6, 0xda, 0xd2, 0xff);
            foreach (Button tab in tabs)
            {
                Text normal = tab.transform.Find("BtnName")?.GetComponent<Text>();
                Text selected = tab.transform.Find("ChooseBg/BtnName")?.GetComponent<Text>();
                if (normal != null) normal.color = brown;
                if (selected != null) selected.color = brown;
            }
            ComponentAt<Text>(role, "Layer/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum").color = Color.white;
        }

        private static void BindFrameMoney(GameObject frame, ProjectXMainHudProfile profile)
        {
            SetText(frame, "Layer/GoldCheck/GoldIcon1/GoldNumBg/Num", profile.money.ToString());
            SetText(frame, "Layer/GoldCheck/GoldIcon3/GoldNumBg/Num", profile.tongBao.ToString());
            SetText(frame, "Layer/GoldCheck/GoldIcon4/GoldNumBg/Num", $"{profile.stamina}/{profile.staminaMaximum}");
        }

        private static LockedTabTip BuildLockedTabTip(GameObject roleWindow, Text fontSource)
        {
            GameObject root = new GameObject("LockedTabTip", typeof(RectTransform), typeof(Image));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.SetParent(roleWindow.transform, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(460f, 54f);
            rect.anchoredPosition = new Vector2(0f, -24f);
            Image background = root.GetComponent<Image>();
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(LockedTipBgPath);
            if (background.sprite == null) throw new FileNotFoundException("Original scroll-tip background missing", LockedTipBgPath);
            background.type = Image.Type.Sliced;
            background.raycastTarget = false;

            GameObject labelObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(18f, 6f);
            labelRect.offsetMax = new Vector2(-18f, -6f);
            Text label = labelObject.GetComponent<Text>();
            label.font = fontSource.font;
            label.fontSize = 26;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color32(0xff, 0xec, 0x00, 0xff);
            label.raycastTarget = false;
            root.transform.SetAsLastSibling();
            root.SetActive(false);
            return new LockedTabTip { root = root, label = label };
        }

        private static void ConfigurePetIconImporters()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            for (int suit = 10; suit <= 19; suit++)
            for (int part = 1; part <= 6; part++)
            {
                string path = $"{IconDirectory}/petequip_{suit * 100 + part}.png";
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) throw new FileNotFoundException("Pet equipment icon missing", path);
                if (importer.textureType == TextureImporterType.Sprite) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }

        private static void ConfigureMainHudHeadImporters()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            for (int professional = 1; professional <= 6; professional++)
            {
                string path = $"{HeadIconDirectory}/{professional}_touxiang.png";
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) throw new FileNotFoundException("Main HUD head icon missing", path);
                if (importer.textureType == TextureImporterType.Sprite) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }

        private static void ImportMainCharacterEquipmentIcons()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../.."));
            string desktopSource = Path.Combine(projectRoot, "client", "ProjectX", "res", "item");
            string packagedSource = Path.Combine(projectRoot, "client", "ProjectX", "frameworks", "runtime-src",
                "proj.android_ad1", "assets", "res", "item");
            string destinationDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "..",
                MainCharacterEquipmentIconDirectory));
            Directory.CreateDirectory(destinationDirectory);

            foreach (int pictureId in MainCharacterEquipmentPictureIds.Distinct())
            {
                string fileName = $"equip{pictureId}.png";
                string source = Path.Combine(desktopSource, fileName);
                if (!File.Exists(source)) source = Path.Combine(packagedSource, fileName);
                if (!File.Exists(source) && pictureId == 2400) continue;
                if (!File.Exists(source)) throw new FileNotFoundException("Original protagonist equipment icon missing", source);
                string destination = Path.Combine(destinationDirectory, fileName);
                if (!File.Exists(destination) || !File.ReadAllBytes(destination).SequenceEqual(File.ReadAllBytes(source)))
                    File.Copy(source, destination, true);
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (int pictureId in MainCharacterEquipmentPictureIds.Distinct())
            {
                string path = $"{MainCharacterEquipmentIconDirectory}/equip{pictureId}.png";
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (pictureId == 2400 && importer == null) continue;
                if (importer == null) throw new FileNotFoundException("Imported protagonist equipment icon missing", path);
                if (importer.textureType == TextureImporterType.Sprite) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }

        /// <summary>复制原 AppDef.FunctionIcon 中 RoleWindow 内部可直接跳转的三枚来源图标。</summary>
        private static void ImportItemSourceIcons()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../.."));
            string sourceDirectory = Path.Combine(projectRoot, "client", "ProjectX", "res");
            string destinationDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "..",
                ItemSourceIconDirectory));
            Directory.CreateDirectory(destinationDirectory);
            foreach (string relativePath in ItemSourceIconRelativePaths)
            {
                string fileName = Path.GetFileName(relativePath);
                string source = Path.Combine(sourceDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
                string destination = Path.Combine(destinationDirectory, fileName);
                if (!File.Exists(source)) throw new FileNotFoundException("Original item-source icon missing", source);
                if (!File.Exists(destination) || !File.ReadAllBytes(destination).SequenceEqual(File.ReadAllBytes(source)))
                    File.Copy(source, destination, true);
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (string relativePath in ItemSourceIconRelativePaths)
            {
                string path = $"{ItemSourceIconDirectory}/{Path.GetFileName(relativePath)}";
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) throw new FileNotFoundException("Imported item-source icon missing", path);
                if (importer.textureType == TextureImporterType.Sprite) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }

        private static Sprite[] LoadItemSourceSprites()
        {
            return ItemSourceIconRelativePaths.Select(relativePath =>
            {
                string path = $"{ItemSourceIconDirectory}/{Path.GetFileName(relativePath)}";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null) throw new FileNotFoundException("Item-source Sprite missing", path);
                return sprite;
            }).ToArray();
        }

        private static Sprite[] LoadMainCharacterEquipmentSprites()
        {
            Sprite[] result = new Sprite[MainCharacterEquipmentPictureIds.Length];
            for (int i = 0; i < result.Length; i++)
            {
                string path = $"{MainCharacterEquipmentIconDirectory}/equip{MainCharacterEquipmentPictureIds[i]}.png";
                result[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (MainCharacterEquipmentPictureIds[i] == 2400 && result[i] == null) continue;
                if (result[i] == null) throw new FileNotFoundException("Protagonist equipment Sprite missing", path);
            }
            return result;
        }

        private static ProjectXMainCharacterItemDefinition[] LoadMainCharacterItemDefinitions(int roleLevel)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../../client/ProjectX/res/ConfigData/item_template.dat"));
            if (!File.Exists(path)) throw new FileNotFoundException("Original item_template.dat missing", path);
            var definitions = new Dictionary<int, ProjectXMainCharacterItemDefinition>();
            using (var reader = new BinaryReader(File.OpenRead(path), System.Text.Encoding.UTF8))
            {
                uint count = reader.ReadUInt32();
                for (uint row = 0; row < count; row++)
                {
                    var definition = new ProjectXMainCharacterItemDefinition
                    {
                        id = (int)reader.ReadUInt32(),
                        type = (int)reader.ReadUInt32(),
                        position = (int)reader.ReadUInt32(),
                        quality = (int)reader.ReadUInt32(),
                        requiredLevel = (int)reader.ReadUInt32(),
                    };
                    reader.ReadUInt32(); // priority
                    reader.ReadUInt32(); // legacy discard flag
                    reader.ReadUInt32(); // sex
                    definition.baseAttributes = Enumerable.Range(0, 9)
                        .Select(_ => (long)reader.ReadUInt32()).ToArray();
                    reader.ReadUInt32(); // legacy durability/additional value
                    reader.ReadUInt32(); // price
                    definition.pictureId = (int)reader.ReadUInt32();
                    definition.name = ReadUtf8(reader);
                    definition.description = ReadUtf8(reader);
                    definition.origin = ReadUtf8(reader);
                    definition.structuredSource = ReadUtf8(reader);
                    definition.sell = reader.ReadInt32();
                    if (MainCharacterEquipmentItemIds.Contains(definition.id)) definitions.Add(definition.id, definition);
                }
            }
            ApplyOriginalItemRecipes(definitions);
            ApplyOriginalItemUseRewards(definitions, roleLevel);
            int[] missing = MainCharacterEquipmentItemIds.Where(id => !definitions.ContainsKey(id)).ToArray();
            if (missing.Length > 0)
                throw new InvalidDataException("Original item definitions missing: " + string.Join(",", missing));
            return MainCharacterEquipmentItemIds.Select(id => definitions[id]).ToArray();
        }

        /// <summary>按 LDataConstMgr:LoadItemCpdData 的二进制布局补齐当前背包物品的合成/炼化入口。</summary>
        private static void ApplyOriginalItemRecipes(Dictionary<int, ProjectXMainCharacterItemDefinition> definitions)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../../client/ProjectX/res/ConfigData/hecheng.dat"));
            if (!File.Exists(path)) throw new FileNotFoundException("Original hecheng.dat missing", path);
            using (var reader = new BinaryReader(File.OpenRead(path), System.Text.Encoding.UTF8))
            {
                uint count = reader.ReadUInt32();
                for (uint row = 0; row < count; row++)
                {
                    int recipeType = (int)reader.ReadUInt32();
                    int itemId = (int)reader.ReadUInt32();
                    int need = (int)reader.ReadUInt32();
                    string[] target = ReadUtf8(reader).Split('-');
                    if (!definitions.TryGetValue(itemId, out ProjectXMainCharacterItemDefinition definition)) continue;
                    int targetId = int.Parse(target[0]);
                    int targetNum = target.Length > 1 ? int.Parse(target[1]) : 1;
                    if (recipeType == 1)
                    {
                        definition.compoundTargetId = targetId;
                        definition.compoundNeed = need;
                        definition.compoundTargetNum = Mathf.Max(1, targetNum);
                    }
                    else if (recipeType == 3)
                    {
                        definition.resolveTargetId = targetId;
                        definition.resolveTargetNum = Mathf.Max(1, targetNum);
                    }
                }
            }
        }

        /// <summary>
        /// 等价 server NoLockUseItem 的普通掉落礼盒链：drop_matching → level_reward → reward。
        /// 只在三表能闭合且目标物定义已进入当前目录时启用“使用”，不以单纯扣数量代替奖励。
        /// </summary>
        private static void ApplyOriginalItemUseRewards(
            Dictionary<int, ProjectXMainCharacterItemDefinition> definitions, int roleLevel)
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../server/config/xml"));
            XDocument drops = XDocument.Load(Path.Combine(root, "drop_matching.xml"));
            XDocument levels = XDocument.Load(Path.Combine(root, "level_reward.xml"));
            XDocument rewards = XDocument.Load(Path.Combine(root, "reward.xml"));
            var rewardRows = rewards.Root.Elements("CONTENT").GroupBy(row => (int)row.Attribute("rewardid"))
                .ToDictionary(group => group.Key, group => group.ToArray());

            foreach (ProjectXMainCharacterItemDefinition definition in definitions.Values)
            {
                XElement drop = drops.Root.Elements("CONTENT").FirstOrDefault(row =>
                    (int)row.Attribute("type") == 3 && (int)row.Attribute("id") == definition.id);
                if (drop == null) continue;
                int levelRewardId = (int)drop.Attribute("level_reward_id");
                XElement levelRow = levels.Root.Elements("CONTENT").FirstOrDefault(row =>
                    (int)row.Attribute("level_reward_id") == levelRewardId &&
                    LevelRangeContains((string)row.Attribute("level"), roleLevel));
                if (levelRow == null) continue;
                string[] groupTokens = ((string)levelRow.Attribute("reward")).Split(
                    new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (groupTokens.Length != 1) continue;
                string[] groupFields = groupTokens[0].Split('-');
                int groupId = int.Parse(groupFields[0]);
                int groupCount = int.Parse(groupFields[1]);
                if (!rewardRows.TryGetValue(groupId, out XElement[] rows)) continue;

                var options = new List<ProjectXRoleItemUseRewardOption>();
                foreach (XElement row in rows)
                {
                    ProjectXRoleItemUseReward[] optionRewards = ((string)row.Attribute("reward"))
                        .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(token => token.Split('-'))
                        .Select(fields => new ProjectXRoleItemUseReward
                        {
                            type = int.Parse(fields[0]),
                            num = checked(int.Parse(fields[1]) * groupCount),
                        }).ToArray();
                    if (optionRewards.Any(value => value.type < 60000 && !definitions.ContainsKey(value.type)))
                        continue;
                    options.Add(new ProjectXRoleItemUseRewardOption
                    {
                        weight = (int)row.Attribute("weight"), rewards = optionRewards,
                    });
                }
                if (options.Count > 0) definition.useRewardOptions = options.ToArray();
            }
        }

        private static bool LevelRangeContains(string range, int level)
        {
            string[] fields = range.Split('-');
            return fields.Length == 2 && level >= int.Parse(fields[0]) && level <= int.Parse(fields[1]);
        }

        /// <summary>
        /// 直接读取原 Cocos Common/Tips.lua 的 GUITips 表。
        /// 这里只提取 RoleWindow 当前实际使用的键并写入 Prefab 序列化字段；不创建第二份 JSON 文案表。
        /// 原表 SHA 由 ProjectXOriginalUiSourceGate 固定，键丢失或源文件漂移都会阻止构建。
        /// </summary>
        private static ProjectXRoleOriginalTextBindings LoadOriginalRoleTextBindings()
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../../client/ProjectX/src/Common/Tips.lua"));
            if (!File.Exists(path)) throw new FileNotFoundException("Original GUITips table missing", path);
            string source = File.ReadAllText(path, System.Text.Encoding.UTF8);
            return new ProjectXRoleOriginalTextBindings
            {
                equipPutOff = ReadOriginalTip(source, "UI_Btn_Equip_PutOff"),
                equipPutOn = ReadOriginalTip(source, "UI_Btn_Equip_PutOn"),
                itemNeedProfession = ReadOriginalTip(source, "Item_Need_Zhongzu"),
                levelOpenSuffix = ReadOriginalTip(source, "UI_JiKaiqi"),
                itemUse = ReadOriginalTip(source, "UI_Btn_Item_Use"),
                itemDiscard = ReadOriginalTip(source, "UI_Btn_Item_Discard"),
                itemSale = ReadOriginalTip(source, "UI_Btn_Item_Sale"),
                itemFrom = ReadOriginalTip(source, "UI_Btn_Item_From"),
                itemSynthesis = ReadOriginalTip(source, "UI_Btn_Item_Hecheng"),
                itemResolve = ReadOriginalTip(source, "UI_Btn_Item_Fenjie"),
                itemPower = ReadOriginalTip(source, "Item_Power"),
                professionNames = new[] { string.Empty }.Concat(Enumerable.Range(1, 6)
                    .Select(index => ReadOriginalTip(source, "HeroPro" + index))).ToArray(),
            };
        }

        private static string ReadOriginalTip(string source, string key)
        {
            Match match = Regex.Match(source, @"(?m)^\s*" + Regex.Escape(key) + @"\s*=\s*""([^""\r\n]*)""");
            if (!match.Success) throw new InvalidDataException("Original GUITips key missing: " + key);
            return match.Groups[1].Value.Replace("\\n", "\n").Replace("\\\"", "\"");
        }

        private static string ReadUtf8(BinaryReader reader)
        {
            ushort length = reader.ReadUInt16();
            return System.Text.Encoding.UTF8.GetString(reader.ReadBytes(length));
        }

        private static ProjectXRoleAttributeRule[] LoadRoleAttributeRules()
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../../client/ProjectX/res/ConfigData/arrt_type.dat"));
            if (!File.Exists(path)) throw new FileNotFoundException("Original arrt_type.dat missing", path);
            using (var reader = new BinaryReader(File.OpenRead(path), System.Text.Encoding.UTF8))
            {
                uint count = reader.ReadUInt32();
                var result = new ProjectXRoleAttributeRule[count];
                for (int index = 0; index < result.Length; index++)
                    result[index] = new ProjectXRoleAttributeRule
                    {
                        type = (int)reader.ReadUInt32(),
                        name = ReadUtf8(reader),
                        powerRatio = reader.ReadUInt32() / 10f,
                    };
                return result;
            }
        }

        /// <summary>
        /// ItemInfoUI.lua 会把主操作压入 Btn_ListView、出售/丢弃压入 Btn_ListView_0。
        /// 这里保留两个原容器并从原 commonBtn1 克隆容量，运行时只显式启用实际动作。
        /// </summary>
        private static (Button[] buttons, Text[] texts) BuildRoleItemInfoActionButtons(
            GameObject itemInfo, Text sourceTitle)
        {
            Button template = ComponentAt<Button>(itemInfo,
                "Layer/Panel_1/Panel_1_0/Btn_ListView/commonBtn1");
            RectTransform primary = ComponentAt<RectTransform>(itemInfo,
                "Layer/Panel_1/Panel_1_0/Btn_ListView");
            RectTransform bottom = ComponentAt<RectTransform>(itemInfo,
                "Layer/Panel_1/Panel_1_0/Btn_ListView_0");
            ConfigureOriginalVerticalButtonList(primary);
            ConfigureOriginalVerticalButtonList(bottom);

            var buttons = new Button[5];
            var texts = new Text[5];
            for (int index = 0; index < buttons.Length; index++)
            {
                Transform parent = index < 3 ? primary : bottom;
                GameObject buttonObject = index == 0 ? template.gameObject :
                    Object.Instantiate(template.gameObject, parent, false);
                buttonObject.name = "RoleItemAction" + index;
                if (index == 0) buttonObject.transform.SetParent(parent, false);
                foreach (Transform inheritedTitle in buttonObject.transform.Cast<Transform>()
                             .Where(child => child.name == "RoleItemActionTitle_Runtime").ToArray())
                    Object.DestroyImmediate(inheritedTitle.gameObject);
                buttonObject.SetActive(false);
                RectTransform rect = buttonObject.GetComponent<RectTransform>();
                LayoutElement element = buttonObject.GetComponent<LayoutElement>() ?? buttonObject.AddComponent<LayoutElement>();
                element.preferredWidth = Mathf.Max(80f, rect.sizeDelta.x);
                element.preferredHeight = Mathf.Max(30f, rect.sizeDelta.y);

                GameObject titleObject = Object.Instantiate(sourceTitle.gameObject, buttonObject.transform, false);
                titleObject.name = "RoleItemActionTitle_Runtime";
                titleObject.SetActive(true);
                RectTransform titleRect = titleObject.GetComponent<RectTransform>();
                titleRect.anchorMin = Vector2.zero;
                titleRect.anchorMax = Vector2.one;
                titleRect.offsetMin = titleRect.offsetMax = Vector2.zero;
                buttons[index] = buttonObject.GetComponent<Button>();
                texts[index] = titleObject.GetComponent<Text>();
            }
            return (buttons, texts);
        }

        private static void ConfigureOriginalVerticalButtonList(RectTransform list)
        {
            VerticalLayoutGroup layout = list.GetComponent<VerticalLayoutGroup>() ??
                list.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            ContentSizeFitter fitter = list.GetComponent<ContentSizeFitter>() ??
                list.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        /// <summary>
        /// ItemInfoUI.lua 会把文本逐条 AddLabel 到 infoListView；CSD 的 Type_2 是屏外模板，
        /// 不能直接作为运行内容。这里克隆其原字体样式并放入真实可视 ListView。
        /// </summary>
        private static Text BuildRoleItemInfoRuntimeDescription(GameObject itemInfo)
        {
            Text source = ComponentAt<Text>(itemInfo, "Layer/Panel_1/Panel_1_0/Type_2/DescribeText");
            RectTransform list = ComponentAt<RectTransform>(itemInfo,
                "Layer/Panel_1/Panel_1_0/infoListView");
            GameObject clone = Object.Instantiate(source.gameObject, list, false);
            clone.name = "RoleItemInfoContentText_Runtime";
            clone.SetActive(true);
            Text text = clone.GetComponent<Text>();
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            RectTransform rect = clone.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(7f, -8f);
            rect.sizeDelta = new Vector2(300f, 360f);
            ComponentAt<RectTransform>(itemInfo, "Layer/Panel_1/Panel_1_0/Type_2").gameObject.SetActive(false);
            return text;
        }

        /// <summary>
        /// 原 ItemInfoUI 把 Image_2 当作 88×88 容器，再由 ItemCellUI 添加品质框和真实物品图标。
        /// 不能直接替换 Image_2 自带的 CSD 占位 Sprite，否则品质框缺失且图标层级与原版不一致。
        /// </summary>
        private static (Image icon, Image qualityFrame) BuildRoleItemInfoIconViews(GameObject itemInfo)
        {
            RectTransform panel = ComponentAt<RectTransform>(itemInfo,
                "Layer/Panel_1/Panel_1_0/Image_2");
            foreach (Transform child in panel.Cast<Transform>().Where(value =>
                         value.name == "RoleItemInfoIcon_Runtime" ||
                         value.name == "RoleItemInfoQualityFrame_Runtime").ToArray())
                Object.DestroyImmediate(child.gameObject);

            Image panelImage = panel.GetComponent<Image>();
            panelImage.enabled = false;
            Image qualityFrame = CreateStretchImage(panel, "RoleItemInfoQualityFrame_Runtime");
            Image icon = CreateStretchImage(panel, "RoleItemInfoIcon_Runtime");
            return (icon, qualityFrame);
        }

        private static Image CreateStretchImage(RectTransform parent, string name)
        {
            GameObject child = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image image = child.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            return image;
        }

        private static MainCharacterEquipmentUi ResolveMainCharacterEquipmentViews(GameObject page)
        {
            var result = new MainCharacterEquipmentUi
            {
                icons = new Image[ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount],
                qualityFrames = new Image[ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount],
            };
            for (int slot = 1; slot <= result.icons.Length; slot++)
            {
                CocosNodeMetadata anchor = ProjectXOriginalRoleUiController.Find(page,
                    $"Layer/Panel_12/RoleEquip/EquipIcon{slot}");
                Transform frame = anchor.transform.Find("MainCharacterQualityFrame_Runtime");
                Transform icon = anchor.transform.Find("MainCharacterEquipmentIcon_Runtime");
                result.qualityFrames[slot - 1] = frame != null ? frame.GetComponent<Image>() : null;
                result.icons[slot - 1] = icon != null ? icon.GetComponent<Image>() : null;
                if (result.qualityFrames[slot - 1] == null || result.icons[slot - 1] == null)
                    throw new InvalidOperationException("RoleCharacterPage equipment runtime views are incomplete at slot " + slot);
            }
            return result;
        }

        private static MainCharacterBagUi ResolveMainCharacterBagViews(GameObject bagPage)
        {
            CocosNodeMetadata viewportNode = ProjectXOriginalRoleUiController.Find(bagPage,
                "Layer/Panel_12/RoleBag/BagCheck/BagCheck");
            GameObject viewport = viewportNode.gameObject;
            RectMask2D mask = viewport.GetComponent<RectMask2D>();
            ScrollRect scroll = viewport.GetComponent<ScrollRect>();
            Transform content = viewport.transform.Find("MainCharacterBagRows_Runtime");
            GridLayoutGroup layout = content != null ? content.GetComponent<GridLayoutGroup>() : null;
            Transform cell = content != null ? content.Find("BagIcon") : null;
            if (mask == null || scroll == null || layout == null || cell == null || scroll.content != content)
                throw new InvalidOperationException("RoleCharacterPage 200-cell bag structure is invalid.");

            var result = new MainCharacterBagUi
            {
                buttons = new[] { cell.GetComponent<Button>() },
                icons = new[] { cell.Find("MainCharacterBagIcon_Runtime")?.GetComponent<Image>() },
                qualityFrames = new[] { cell.Find("MainCharacterBagQualityFrame_Runtime")?.GetComponent<Image>() },
                counts = new[] { cell.Find("MainCharacterBagCount_Runtime")?.GetComponent<Text>() },
                scroll = scroll,
                layout = layout,
            };
            if (result.buttons[0] == null || result.icons[0] == null || result.qualityFrames[0] == null || result.counts[0] == null)
                throw new InvalidOperationException("RoleCharacterPage BagIcon template runtime bindings are incomplete.");
            return result;
        }

        private static Sprite[] LoadMainHudHeadSprites()
        {
            Sprite[] sprites = new Sprite[6];
            for (int professional = 1; professional <= 6; professional++)
            {
                string path = $"{HeadIconDirectory}/{professional}_touxiang.png";
                sprites[professional - 1] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprites[professional - 1] == null)
                    throw new FileNotFoundException("Main HUD head Sprite missing", path);
            }
            return sprites;
        }

        private static Sprite[] LoadQualityFrameSprites()
        {
            string[] names =
            {
                "ui_dikuang_icon_01__f8d3f47f7204.png",
                "ui_dikuang_icon_02__ec6b4266acf9.png",
                "ui_dikuang_icon_03__17d520bcf3b4.png",
                "ui_dikuang_icon_04__81f8d231f914.png",
                "ui_dikuang_icon_05__dd7f20bf812a.png",
                "ui_dikuang_icon_06__ce4185c109cd.png",
                "ui_dikuang_icon_07__9d77d1182b2a.png",
                "ui_dikuang_icon_08__5eaec7deb444.png",
            };
            return names.Select(name =>
            {
                string path = $"{QualityFrameDirectory}/{name}";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null) throw new FileNotFoundException("Original quality-frame Sprite missing", path);
                return sprite;
            }).ToArray();
        }

        private static Sprite[] LoadCatalogIcons()
        {
            var result = new List<Sprite>();
            for (int suit = 10; suit <= 19; suit++)
            for (int part = 1; part <= 6; part++)
            {
                string path = $"{IconDirectory}/petequip_{suit * 100 + part}.png";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null) throw new FileNotFoundException("Pet equipment Sprite missing", path);
                result.Add(sprite);
            }
            return result.ToArray();
        }

        private static GameObject CreateContainer(string name, Transform parent)
        {
            GameObject value = new GameObject(name, typeof(RectTransform));
            value.transform.SetParent(parent, false);
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return value;
        }

        private static GameObject InstantiateOriginal(string path, string name, Transform parent)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) throw new FileNotFoundException("Original prefab missing", path);
            GameObject value = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (value == null) value = Object.Instantiate(prefab);
            value.name = name;
            value.transform.SetParent(parent, false);
            return value;
        }

        private static T ComponentAt<T>(GameObject root, string path) where T : Component
        {
            T value = ProjectXOriginalRoleUiController.Find(root, path).GetComponent<T>();
            if (value == null) throw new InvalidOperationException($"Component {typeof(T).Name} missing at {path}");
            return value;
        }

        private static void SetText(GameObject root, string path, string value) => ComponentAt<Text>(root, path).text = value;

        private static Button EnsureButton(GameObject node)
        {
            Button button = node.GetComponent<Button>();
            if (button == null) button = node.AddComponent<Button>();
            Graphic graphic = node.GetComponent<Graphic>();
            if (graphic != null) { graphic.raycastTarget = true; button.targetGraphic = graphic; }
            return button;
        }

        private static void AddBotAction(Button button, string id)
        {
            ProjectXStandaloneAcceptanceBotAction action = button.GetComponent<ProjectXStandaloneAcceptanceBotAction>();
            if (action == null) action = button.gameObject.AddComponent<ProjectXStandaloneAcceptanceBotAction>();
            action.actionId = id;
            action.button = button;
        }

        private sealed class PetUiBuild
        {
            public GameObject window;
            public Button close;
            public Button[] partButtons;
            public Button[] itemButtons;
            public Image[] itemIcons;
            public Text[] itemNames;
            public GameObject[] itemRows;
            public Button[] equipSlots;
            public Image[] equipSlotIcons;
            public Text bagCount;
            public Text power;
            public GameObject detailPopup;
            public Button detailClose;
            public Button detailAction;
            public Text detailActionText;
            public Text detailName;
            public Text detailType;
            public Text detailDescription;
            public Image detailIcon;
        }

        private sealed class MainCharacterBagUi
        {
            public Button[] buttons;
            public Image[] icons;
            public Image[] qualityFrames;
            public Text[] counts;
            public ScrollRect scroll;
            public GridLayoutGroup layout;
        }

        private sealed class MainCharacterEquipmentUi
        {
            public Image[] icons;
            public Image[] qualityFrames;
        }

        private sealed class LockedTabTip
        {
            public GameObject root;
            public Text label;
        }

        private sealed class SharedRolePages
        {
            public GameObject roleEquip;
            public GameObject roleAttribute;
            public GameObject roleBag;
            public GameObject synthesis;
            public GameObject resolve;
            public GameObject petEquipResolve;
        }
    }
}
