using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        private const string WorldScenePath = "Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity";
        private const string MainHudPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_UImainLayer.prefab";
        private const string FramePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_OneLevelLayer.prefab";
        private const string RolePath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleLayer.prefab";
        private const string BagPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_BagLayer.prefab";
        private const string PetListPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_shenjiangListLayer.prefab";
        private const string PetEquipPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_shenjiangEquipLayer.prefab";
        private const string ItemInfoPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_ItemInfoLayer.prefab";
        private const string IconDirectory = "Assets/ProjectX/CocosAssets/Runtime/PetEquipmentIcons";
        private const string ProfilePath = "Assets/ProjectX/Migration/Data/MainWorld/main_character_profile.json";
        private const string MainHudProfilePath = "Assets/ProjectX/Migration/Data/MainHud/main_hud_profile.json";
        private const string MainHudCatalogPath = "Assets/ProjectX/Migration/Data/MainHud/main_hud_function_catalog.json";
        private const string HeadIconDirectory = "Assets/ProjectX/CocosAssets/Runtime/RoleBust";

        [MenuItem("ProjectX/Standalone Game/Build Original Role And Bag Scene")]
        public static void BuildMenu()
        {
            ConfigurePetIconImporters();
            ConfigureMainHudHeadImporters();
            ProjectXOriginalUiSourceGate.ValidateOrThrow();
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
                typeof(ProjectXOriginalRoleUiController), typeof(ProjectXOriginalPetEquipmentController),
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
            GameObject roleFrame = InstantiateOriginal(FramePath, "OneLevelLayer", roleWindow.transform);
            GameObject role = InstantiateOriginal(RolePath, "RoleLayer", roleWindow.transform);
            GameObject bag = InstantiateOriginal(BagPath, "BagLayer", roleWindow.transform);
            Button[] roleTabs = BuildSourceTabs(roleFrame, new[] { "人物", "背包", "合成", "炼化", "分解" }, 1);
            Button roleClose = ComponentAt<Button>(roleFrame, "Layer/Panel_12/Title/CloseBtn");
            Text roleTitle = ComponentAt<Text>(roleFrame, "Layer/Panel_12/Title/TitleName");
            BindFrameMoney(roleFrame, mainHudProfile);
            BindSourceValues(role);

            CocosMainCharacterData profile = JsonUtility.FromJson<CocosMainCharacterData>(
                File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", ProfilePath))));
            CocosModelAniPlayer roleModel = AddRoleModel(role, profile);
            ProjectXOriginalRoleUiController roleController = root.GetComponent<ProjectXOriginalRoleUiController>();
            roleController.Configure(roleWindow, role, bag, roleClose, roleTabs, roleTitle, roleModel, profile);

            PetUiBuild pet = BuildPetEquipment(root.transform);
            ProjectXOriginalPetEquipmentController petController = root.GetComponent<ProjectXOriginalPetEquipmentController>();
            petController.Configure(pet.window, pet.close, pet.partButtons, pet.itemButtons, pet.itemIcons,
                pet.itemNames, pet.itemRows, pet.equipSlots, pet.equipSlotIcons, pet.bagCount, pet.power,
                pet.detailPopup, pet.detailClose, pet.detailAction, pet.detailActionText, pet.detailName,
                pet.detailType, pet.detailDescription, pet.detailIcon, LoadCatalogIcons());

            Button openRole = EnsureButton(ProjectXOriginalRoleUiController.Find(mainHud, "Layer/Main_UI/Head").gameObject);
            Button openBag = EnsureButton(ProjectXOriginalRoleUiController.Find(mainHud, "Layer/Main_UI/ButtonGroup4/btn_Bag").gameObject);
            Button openPet = EnsureButton(ProjectXOriginalRoleUiController.Find(mainHud, "Layer/Main_UI/ButtonGroup3/btn_shenjiang").gameObject);
            root.GetComponent<ProjectXOriginalStandaloneGameController>().Configure(mainHud, roleController, petController,
                openRole, openBag, openPet, roleClose, pet.close);

            AddBotAction(openRole, "open_original_role_ui");
            AddBotAction(openBag, "open_original_bag_ui");
            AddBotAction(openPet, "open_original_pet_equipment_ui");
            AddBotAction(roleTabs[1], "select_original_bag_tab");
            AddBotAction(roleClose, "close_original_role_ui");
            AddBotAction(pet.partButtons[0], "select_original_equipment_part");
            AddBotAction(pet.itemButtons[0], "select_original_equipment_item");
            AddBotAction(pet.detailAction, "original_equipment_detail_action");
            AddBotAction(pet.equipSlots[0], "select_original_equipped_slot");
            AddBotAction(pet.close, "close_original_pet_equipment_ui");

            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(
                "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset");
            root.GetComponent<CocosUiCompatibilityRuntime>().Initialize(registry, null);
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

        private static CocosModelAniPlayer AddRoleModel(GameObject role, CocosMainCharacterData profile)
        {
            CocosNodeMetadata anchor = ProjectXOriginalRoleUiController.Find(role, "Layer/Panel_12/RoleEquip/Role/RoleNode");
            GameObject modelObject = new GameObject("RoleModel_Runtime", typeof(RectTransform), typeof(CocosModelAniPlayer));
            RectTransform rect = modelObject.GetComponent<RectTransform>();
            rect.SetParent(anchor.transform, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = new Vector2(0f, 15f);
            rect.localScale = Vector3.one * 1.1f;
            CocosModelAniPlayer model = modelObject.GetComponent<CocosModelAniPlayer>();
            if (!model.Configure(profile.professional, profile.mountId, profile.wingId, profile.artifactId,
                    CocosModelFace.Down, false, profile.weaponEffectId))
                throw new InvalidOperationException("Original Role model failed: " + model.LoadError);
            return model;
        }

        private static void BindFrameMoney(GameObject frame, ProjectXMainHudProfile profile)
        {
            SetText(frame, "Layer/GoldCheck/GoldIcon1/GoldNumBg/Num", profile.money.ToString());
            SetText(frame, "Layer/GoldCheck/GoldIcon3/GoldNumBg/Num", profile.tongBao.ToString());
            SetText(frame, "Layer/GoldCheck/GoldIcon4/GoldNumBg/Num", $"{profile.stamina}/{profile.staminaMaximum}");
        }

        private static void BindSourceValues(GameObject role)
        {
            SetText(role, "Layer/Panel_12/RoleAttribute/Attribute1/IDNum", "1");
            SetText(role, "Layer/Panel_12/RoleAttribute/Attribute1/RoleLevelNum", "80");
            SetText(role, "Layer/Panel_12/RoleEquip/Role/RoleName/Name", "Player");
            SetText(role, "Layer/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum", "1149576");
            SetText(role, "Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeNum", "41725/41725");
            SetText(role, "Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpNum", "0/1932800");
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
    }
}
