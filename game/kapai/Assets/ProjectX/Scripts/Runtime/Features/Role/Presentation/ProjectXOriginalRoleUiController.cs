using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class ProjectXRoleWindowProfile
    {
        public int schemaVersion;
        public bool roleIdKnown;
        public int roleId;
        public string playerName;
        public int professional;
        public string professionalName;
        public int level;
        public int combatPower;
        public bool factionKnown;
        public uint factionId;
        public int factionRank;
        public string factionName;
        public bool showFactionName;
        public bool currentHpKnown;
        public long currentHp;
        public long maxHp;
        public long experience;
        public bool nextLevelExperienceKnown;
        public long nextLevelExperience;
        public int attackType;
        public long attack;
        public long physicalDefense;
        public long magicalDefense;
        public long speed;
        public long hit;
        public long dodge;
        public long critical;
        public long criticalResistance;
        public int money;
        public int bindTongBao;
        public int tongBao;
        public int shenHun;
        public bool competeScoreKnown;
        public int competeScore;
        public int[] advancedBasisPoints;
        public string profileSource;
        public string playerSnapshotSha256;
        public string mainHudProfileSha256;
        public string roleProtocolReaderSha256;
        public string[] missingData;
    }

    [Serializable]
    public sealed class ProjectXRoleItemUseReward
    {
        public int type;
        public int num;
    }

    [Serializable]
    public sealed class ProjectXRoleItemUseRewardOption
    {
        public int weight;
        public ProjectXRoleItemUseReward[] rewards;
    }

    [Serializable]
    public sealed class ProjectXMainCharacterItemDefinition
    {
        public int id;
        public int type;
        public int position;
        public int quality;
        public int requiredLevel;
        public int pictureId;
        public int sell;
        public long[] baseAttributes;
        public int compoundTargetId;
        public int compoundNeed;
        public int compoundTargetNum;
        public int resolveTargetId;
        public int resolveTargetNum;
        public ProjectXRoleItemUseRewardOption[] useRewardOptions;
        public string name;
        public string description;
        public string origin;
        public string structuredSource;
    }

    public sealed class ProjectXOriginalRoleUiController : MonoBehaviour
    {
        [SerializeField] private GameObject firstClassFrame;
        [SerializeField] private GameObject roleCharacterPage;
        [SerializeField] private GameObject roleEquipmentPage;
        [SerializeField] private GameObject[] pages;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private Text title;
        [SerializeField] private GameObject roleModelPrefab;
        [SerializeField] private RectTransform roleModelAnchor;
        [SerializeField] private TextAsset roleProfileAsset;
        [SerializeField] private ProjectXRoleOriginalTextBindings originalText;
        [SerializeField] private TextAsset mainCharacterInventorySeedAsset;
        [SerializeField] private Image[] roleEquipmentIcons;
        [SerializeField] private Image[] roleEquipmentQualityFrames;
        [SerializeField] private int[] mainCharacterItemIds;
        [SerializeField] private Sprite[] mainCharacterItemSprites;
        [SerializeField] private Button[] mainCharacterBagButtons;
        [SerializeField] private Image[] mainCharacterBagIcons;
        [SerializeField] private Image[] mainCharacterBagQualityFrames;
        [SerializeField] private Text[] mainCharacterBagCounts;
        [SerializeField] private ScrollRect mainCharacterBagScroll;
        [SerializeField] private GridLayoutGroup mainCharacterBagLayout;
        [SerializeField] private Sprite[] qualityFrameSprites;
        [SerializeField] private Button arrangeBagButton;
        [SerializeField] private Button[] roleEquipmentButtons;
        [SerializeField] private ProjectXMainCharacterItemDefinition[] mainCharacterItemDefinitions;
        [SerializeField] private ProjectXRoleAttributeRule[] attributeRules;
        [SerializeField] private GameObject itemInfoPopup;
        [SerializeField] private Button itemInfoBackgroundClose;
        [SerializeField] private Button itemInfoClose;
        [SerializeField] private Button[] itemInfoActions;
        [SerializeField] private Text[] itemInfoActionTexts;
        [SerializeField] private Text itemInfoName;
        [SerializeField] private Text itemInfoType;
        [SerializeField] private Text itemInfoPower;
        [SerializeField] private Text itemInfoDescription;
        [SerializeField] private Image itemInfoIcon;
        [SerializeField] private Image itemInfoQualityFrame;
        [SerializeField] private GameObject quantityInputPopup;
        [SerializeField] private Button quantityInputClose;
        [SerializeField] private Button quantityInputDelete;
        [SerializeField] private Button quantityInputConfirm;
        [SerializeField] private Button[] quantityInputDigits;
        [SerializeField] private Text quantityInputValue;
        [SerializeField] private Text synthesisDescription;
        [SerializeField] private Text synthesisSourceName;
        [SerializeField] private Text synthesisSourceCount;
        [SerializeField] private Image synthesisSourceIcon;
        [SerializeField] private Text synthesisTargetName;
        [SerializeField] private Text synthesisTargetCount;
        [SerializeField] private Image synthesisTargetIcon;
        [SerializeField] private Button synthesisOneButton;
        [SerializeField] private Button synthesisAllButton;
        [SerializeField] private GameObject lockedTabTip;
        [SerializeField] private Text lockedTabTipText;
        [SerializeField] private Button basicAttributeButton;
        [SerializeField] private Button advancedAttributeButton;
        [SerializeField] private int selectedTab = 1;
        [SerializeField] private int selectedAttributeTab = 1;
        [SerializeField] private int lastRejectedTab;

        private ProjectXRoleWindowProfile profile;
        private ProjectXStandaloneMainCharacterInventoryService mainCharacterInventoryService;
        private ProjectXMainCharacterInventoryState mainCharacterInventoryState;
        // 该控制器只负责窗口编排；背包、装备、详情和角色模型分别由独立子控制器负责。
        private int selectedBagPosition = -1;
        private int selectedEquipSlot;
        private Coroutine lockedTabTipRoutine;
        private ProjectXRoleItemViewCatalog itemViewCatalog;
        private ProjectXRoleBagController bagController;
        private ProjectXRoleEquipmentController equipmentController;
        private ProjectXRoleItemInfoController itemInfoController;
        private ProjectXRoleQuantityInputController quantityInputController;
        private ProjectXRoleSynthesisController synthesisController;
        private ProjectXRoleItemUseService itemUseService;
        private ProjectXRoleItemSourceController itemSourceController;
        private ProjectXRoleModelController modelController;
        private ProjectXRoleAttributeCalculator attributeCalculator;
        private ProjectXRoleComputedAttributes computedAttributes;

        public event Action<int> CombatPowerChanged;

        public int SelectedTab => selectedTab;
        public int SelectedAttributeTab => selectedAttributeTab;
        public int LastRejectedTab => lastRejectedTab;
        public bool IsRoleUiOpen => firstClassFrame != null && firstClassFrame.activeSelf;
        public ProjectXRoleWindowProfile Profile => profile;
        public ProjectXMainCharacterInventoryState MainCharacterInventoryState => mainCharacterInventoryState;
        public string MainCharacterInventoryContract => ProjectXStandaloneMainCharacterInventoryService.ProtocolContract;
        public Button CloseButton => closeButton;
        public int CurrentCombatPower => computedAttributes?.combatPower ?? profile?.combatPower ?? 0;

        public void Configure(GameObject frame, GameObject characterPage, GameObject equipmentPage,
            GameObject[] sourcePages, Button close, Button[] tabs,
            Text titleText, GameObject modelPrefab, RectTransform modelAnchor,
            TextAsset windowProfile, ProjectXRoleOriginalTextBindings textBindings,
            Button basicButton, Button advancedButton, TextAsset inventorySeed,
            Image[] roleEquipIcons, Image[] roleEquipFrames, int[] itemIds, Sprite[] itemSprites,
            Button[] bagButtons, Image[] bagIcons, Image[] bagFrames,
            Text[] bagCounts, ScrollRect bagScroll, GridLayoutGroup bagLayout,
            Sprite[] qualityFrames, Button arrangeButton,
            Button[] equipButtons, ProjectXMainCharacterItemDefinition[] itemDefinitions,
            ProjectXRoleAttributeRule[] sourceAttributeRules,
            GameObject popup, Button popupBackgroundClose, Button popupClose, Button[] popupActions,
            Text[] popupActionTexts, Text popupName, Text popupType, Text popupPower,
            Text popupDescription, Image popupIcon, Image popupQualityFrame,
            GameObject quantityPopup, Button quantityClose, Button quantityDelete, Button quantityConfirm,
            Button[] quantityDigits, Text quantityValue,
            Text synthesisDesc, Text synthesisSrcName, Text synthesisSrcCount, Image synthesisSrcIcon,
            Text synthesisDstName, Text synthesisDstCount, Image synthesisDstIcon,
            Button synthesisOne, Button synthesisAll,
            GameObject lockedTip, Text lockedTipText)
        {
            firstClassFrame = frame;
            roleCharacterPage = characterPage;
            roleEquipmentPage = equipmentPage;
            pages = sourcePages;
            closeButton = close;
            tabButtons = tabs;
            title = titleText;
            roleModelPrefab = modelPrefab;
            roleModelAnchor = modelAnchor;
            roleProfileAsset = windowProfile;
            originalText = textBindings;
            mainCharacterInventorySeedAsset = inventorySeed;
            roleEquipmentIcons = roleEquipIcons;
            roleEquipmentQualityFrames = roleEquipFrames;
            mainCharacterItemIds = itemIds;
            mainCharacterItemSprites = itemSprites;
            mainCharacterBagButtons = bagButtons;
            mainCharacterBagIcons = bagIcons;
            mainCharacterBagQualityFrames = bagFrames;
            mainCharacterBagCounts = bagCounts;
            mainCharacterBagScroll = bagScroll;
            mainCharacterBagLayout = bagLayout;
            qualityFrameSprites = qualityFrames;
            arrangeBagButton = arrangeButton;
            roleEquipmentButtons = equipButtons;
            mainCharacterItemDefinitions = itemDefinitions;
            attributeRules = sourceAttributeRules;
            itemInfoPopup = popup;
            itemInfoBackgroundClose = popupBackgroundClose;
            itemInfoClose = popupClose;
            itemInfoActions = popupActions;
            itemInfoActionTexts = popupActionTexts;
            itemInfoName = popupName;
            itemInfoType = popupType;
            itemInfoPower = popupPower;
            itemInfoDescription = popupDescription;
            itemInfoIcon = popupIcon;
            itemInfoQualityFrame = popupQualityFrame;
            quantityInputPopup = quantityPopup;
            quantityInputClose = quantityClose;
            quantityInputDelete = quantityDelete;
            quantityInputConfirm = quantityConfirm;
            quantityInputDigits = quantityDigits;
            quantityInputValue = quantityValue;
            synthesisDescription = synthesisDesc;
            synthesisSourceName = synthesisSrcName;
            synthesisSourceCount = synthesisSrcCount;
            synthesisSourceIcon = synthesisSrcIcon;
            synthesisTargetName = synthesisDstName;
            synthesisTargetCount = synthesisDstCount;
            synthesisTargetIcon = synthesisDstIcon;
            synthesisOneButton = synthesisOne;
            synthesisAllButton = synthesisAll;
            lockedTabTip = lockedTip;
            lockedTabTipText = lockedTipText;
            basicAttributeButton = basicButton;
            advancedAttributeButton = advancedButton;
            EnsureFeatureControllers();
            LoadAndApplyProfile();
            LoadAndApplyMainCharacterInventory();
            Bind();
            SelectTab(1);
            SelectAttributeTab(1);
        }

        private void Awake()
        {
            EnsureFeatureControllers();
            Bind();
            LoadAndApplyProfile();
            LoadAndApplyMainCharacterInventory();
            SelectAttributeTab(Mathf.Clamp(selectedAttributeTab, 1, 2));
            SelectTab(Mathf.Clamp(selectedTab, 1, 5));
        }

        private void Bind()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(Close);
                closeButton.onClick.AddListener(Close);
            }
            for (int i = 0; i < (tabButtons?.Length ?? 0); i++)
            {
                int index = i + 1;
                tabButtons[i].onClick.RemoveAllListeners();
                tabButtons[i].onClick.AddListener(() => SelectTab(index));
            }
            if (basicAttributeButton != null)
            {
                basicAttributeButton.onClick.RemoveListener(SelectBasicAttributes);
                basicAttributeButton.onClick.AddListener(SelectBasicAttributes);
            }
            if (advancedAttributeButton != null)
            {
                advancedAttributeButton.onClick.RemoveListener(SelectAdvancedAttributes);
                advancedAttributeButton.onClick.AddListener(SelectAdvancedAttributes);
            }
            // 子功能的 Button 监听由各自控制器绑定，窗口控制器不再抢占监听器。
        }

        /// <summary>
        /// 构建四个职责单一的运行组件。Builder 在保存 RoleWindow Prefab 前会调用本方法，
        /// 因此组件和引用会进入正式预制体；Awake 再调用一次用于兼容已有本地预制体。
        /// </summary>
        private void EnsureFeatureControllers()
        {
            itemViewCatalog = new ProjectXRoleItemViewCatalog(mainCharacterItemIds, mainCharacterItemSprites,
                mainCharacterItemDefinitions, qualityFrameSprites);

            bagController = GetComponent<ProjectXRoleBagController>() ?? gameObject.AddComponent<ProjectXRoleBagController>();
            equipmentController = GetComponent<ProjectXRoleEquipmentController>() ?? gameObject.AddComponent<ProjectXRoleEquipmentController>();
            itemInfoController = GetComponent<ProjectXRoleItemInfoController>() ?? gameObject.AddComponent<ProjectXRoleItemInfoController>();
            quantityInputController = GetComponent<ProjectXRoleQuantityInputController>() ??
                gameObject.AddComponent<ProjectXRoleQuantityInputController>();
            synthesisController = GetComponent<ProjectXRoleSynthesisController>() ??
                gameObject.AddComponent<ProjectXRoleSynthesisController>();
            itemSourceController = GetComponent<ProjectXRoleItemSourceController>() ??
                gameObject.AddComponent<ProjectXRoleItemSourceController>();
            modelController = GetComponent<ProjectXRoleModelController>() ?? gameObject.AddComponent<ProjectXRoleModelController>();

            bagController.Configure(mainCharacterBagButtons, mainCharacterBagIcons, mainCharacterBagQualityFrames,
                mainCharacterBagCounts, mainCharacterBagScroll, mainCharacterBagLayout, arrangeBagButton, itemViewCatalog);
            equipmentController.Configure(roleEquipmentButtons, roleEquipmentIcons, roleEquipmentQualityFrames,
                itemViewCatalog);
            itemInfoController.Configure(itemInfoPopup, itemInfoBackgroundClose, itemInfoClose, itemInfoActions,
                itemInfoActionTexts, itemInfoName, itemInfoType, itemInfoPower, itemInfoDescription,
                itemInfoIcon, itemInfoQualityFrame, itemViewCatalog,
                originalText, attributeRules);
            quantityInputController.Configure(quantityInputPopup, quantityInputClose, quantityInputDelete,
                quantityInputConfirm, quantityInputDigits, quantityInputValue);
            synthesisController.Configure(pages != null && pages.Length > 2 ? pages[2] : null,
                synthesisDescription, synthesisSourceName, synthesisSourceCount, synthesisSourceIcon,
                synthesisTargetName, synthesisTargetCount, synthesisTargetIcon,
                synthesisOneButton, synthesisAllButton, itemViewCatalog);
            modelController.Configure(roleModelPrefab, roleModelAnchor);

            bagController.ItemClicked -= ShowBagItemInfo;
            bagController.ItemClicked += ShowBagItemInfo;
            bagController.ArrangeRequested -= ArrangeBag;
            bagController.ArrangeRequested += ArrangeBag;
            equipmentController.SlotClicked -= ShowEquippedItemInfo;
            equipmentController.SlotClicked += ShowEquippedItemInfo;
            itemInfoController.ActionRequested -= PerformItemInfoAction;
            itemInfoController.ActionRequested += PerformItemInfoAction;
            synthesisController.CraftRequested -= PerformSynthesis;
            synthesisController.CraftRequested += PerformSynthesis;
            itemSourceController.SourceRequested -= NavigateItemSource;
            itemSourceController.SourceRequested += NavigateItemSource;
        }

        public void Open()
        {
            firstClassFrame.SetActive(true);
            modelController.CreateFromCurrentCharacter();
            CloseItemInfo();
            HideLockedTabTip();
            SelectTab(1);
        }

        // xLua 角色窗口仍复用同一份最终 Prefab 和模块化模型控制器；只把模型
        // 生命周期开放给 Lua 窗口编排器，不能重新启用旧 C# 页面业务控制。
        public void CreateRuntimeRoleModel()
        {
            modelController.CreateFromCurrentCharacter();
        }

        public void SuspendLegacyBagForLua()
        {
            bagController?.SuspendForLua();
        }

        public void DestroyRuntimeRoleModel()
        {
            modelController.DestroyModel();
        }

        public void Close()
        {
            CloseItemInfo();
            HideLockedTabTip();
            firstClassFrame.SetActive(false);
            modelController.DestroyModel();
        }

        public void SelectTab(int index)
        {
            if (firstClassFrame == null || pages == null || index < 1 || index > pages.Length) return;
            if (!IsTabUnlocked(index))
            {
                lastRejectedTab = index;
                ApplyTabVisuals();
                ShowLockedTabTip(index);
                return;
            }
            lastRejectedTab = 0;
            HideLockedTabTip();
            CloseItemInfo();
            selectedTab = index;
            if (roleCharacterPage != null) roleCharacterPage.SetActive(true);
            if (roleEquipmentPage != null) roleEquipmentPage.SetActive(index <= 2);
            if (pages[0] != null) pages[0].SetActive(index == 1);
            if (pages[1] != null) pages[1].SetActive(index >= 2);
            if (pages[2] != null) pages[2].SetActive(index == 3);
            if (pages[3] != null) pages[3].SetActive(index == 4);
            if (pages[4] != null) pages[4].SetActive(index == 5);
            if (title != null) title.text = ResolveTabTitle(tabButtons[index - 1]);
            if (index >= 2) bagController.Refresh(true);
            ApplyTabVisuals();
        }

        public bool IsTabUnlocked(int index)
        {
            int level = profile == null ? 0 : profile.level;
            return index >= 1 && index <= 4 ? level >= 1 : index == 5 && level >= 55;
        }

        private void ShowLockedTabTip(int index)
        {
            if (lockedTabTip == null || lockedTabTipText == null) return;
            int requiredLevel = index == 5 ? 55 : 1;
            lockedTabTipText.text = requiredLevel + originalText.levelOpenSuffix;
            lockedTabTip.SetActive(true);
            lockedTabTip.transform.SetAsLastSibling();
            if (lockedTabTipRoutine != null) StopCoroutine(lockedTabTipRoutine);
            lockedTabTipRoutine = StartCoroutine(HideLockedTabTipAfterDelay());
        }

        private IEnumerator HideLockedTabTipAfterDelay()
        {
            yield return new WaitForSecondsRealtime(2f);
            lockedTabTipRoutine = null;
            if (lockedTabTip != null) lockedTabTip.SetActive(false);
        }

        private void HideLockedTabTip()
        {
            if (lockedTabTipRoutine != null)
            {
                StopCoroutine(lockedTabTipRoutine);
                lockedTabTipRoutine = null;
            }
            if (lockedTabTip != null) lockedTabTip.SetActive(false);
        }

        private void ApplyTabVisuals()
        {
            for (int i = 0; i < (tabButtons?.Length ?? 0); i++)
            {
                Button button = tabButtons[i];
                bool selected = i == selectedTab - 1;
                Transform choose = button.transform.Find("ChooseBg");
                if (choose != null) choose.gameObject.SetActive(selected);
                button.interactable = !selected;
                Transform prompt = button.transform.Find("Prompt");
                if (prompt != null) prompt.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 页签标题直接取原 RoleLayer Prefab 内按钮文本，不在控制器维护第二份“人物/背包/…”数组。
        /// 选中态与普通态可能各有一份 Text，因此只取第一个非空文本。
        /// </summary>
        private string ResolveTabTitle(Button button)
        {
            Text label = button?.GetComponentsInChildren<Text>(true)
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value.text));
            return label != null ? label.text : title.text;
        }

        private void SelectBasicAttributes() => SelectAttributeTab(1);
        private void SelectAdvancedAttributes() => SelectAttributeTab(2);

        public void SelectAttributeTab(int index)
        {
            if (pages == null || pages.Length == 0 || pages[0] == null || index < 1 || index > 2) return;
            selectedAttributeTab = index;
            SetActive("Layer/Panel_12/RoleAttribute/Attribute2/BaseBg", index == 1);
            SetActive("Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg", index == 2);
            ApplyAttributeButtonState(basicAttributeButton, index == 1);
            ApplyAttributeButtonState(advancedAttributeButton, index == 2);
        }

        private static void ApplyAttributeButtonState(Button button, bool selected)
        {
            if (button == null) return;
            button.interactable = !selected;
            Transform normal = button.transform.Find("BtnName1");
            Transform chosen = button.transform.Find("BtnName2");
            if (normal != null) normal.gameObject.SetActive(!selected);
            if (chosen != null) chosen.gameObject.SetActive(selected);
        }

        private void LoadAndApplyProfile()
        {
            if (roleProfileAsset == null || string.IsNullOrWhiteSpace(roleProfileAsset.text) || pages == null || pages.Length == 0)
                return;
            profile = JsonUtility.FromJson<ProjectXRoleWindowProfile>(roleProfileAsset.text);
            if (profile == null || profile.schemaVersion != 1)
                throw new InvalidOperationException("Unsupported RoleWindow profile.");
            if (profile.advancedBasisPoints == null || profile.advancedBasisPoints.Length != 15)
                throw new InvalidOperationException("RoleWindow advanced attribute vector must contain 15 values.");

            SetText("Layer/Panel_12/RoleAttribute/Attribute1/IDNum", profile.roleIdKnown ? profile.roleId.ToString() : "-");
            SetText("Layer/Panel_12/RoleAttribute/Attribute1/RoleLevelNum", profile.level.ToString());
            SetText("Layer/Panel_12/RoleAttribute/Attribute1/CareerName", profile.professionalName);
            SetText("Layer/Panel_12/RoleAttribute/Attribute1/GuildName", profile.factionName);
            SetText("Layer/Panel_12/RoleEquip/Role/RoleName/Name", profile.playerName);
            SetText("Layer/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum", profile.combatPower.ToString());
            SetText("Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeNum",
                profile.currentHpKnown ? $"{profile.currentHp}/{profile.maxHp}" : $"-/{profile.maxHp}");
            SetText("Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpNum",
                profile.nextLevelExperienceKnown ? $"{profile.experience}/{profile.nextLevelExperience}" : $"{profile.experience}/-");

            SetFill("Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBar",
                profile.currentHpKnown && profile.maxHp > 0 ? (float)profile.currentHp / profile.maxHp : 0f);
            SetFill("Layer/Panel_12/RoleAttribute/Attribute1/RoleEXP/ExpBar",
                profile.nextLevelExperienceKnown && profile.nextLevelExperience > 0 ?
                    (float)profile.experience / profile.nextLevelExperience : 0f);

            long[] baseValues =
            {
                profile.attack, profile.physicalDefense, profile.magicalDefense, profile.maxHp, profile.speed,
                profile.hit, profile.dodge, profile.critical, profile.criticalResistance,
            };
            for (int i = 0; i < baseValues.Length; i++)
            {
                // Attribute1..9 的中文名称由原 RoleLayer.csb/预制体保留；运行时只写数值节点。
                SetText($"Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute{i + 1}/AttributeNum{i + 1}",
                    baseValues[i].ToString());
            }
            for (int i = 0; i < profile.advancedBasisPoints.Length; i++)
                SetText($"Layer/Panel_12/RoleAttribute/Attribute2/AdvancBg/Attribute{i + 1}/AttributeNum{i + 1}",
                    (profile.advancedBasisPoints[i] / 100f).ToString("0.##") + "%");

            SetActive("Layer/Panel_12/RoleEquip/OtherBtns/Button6", false);

            // CocosNodeMetadata.path remains source-authored after the node is promoted and renamed.
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon1/GoldNumBg/Num", profile.money.ToString());
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon2/GoldNumBg/Num", profile.bindTongBao.ToString());
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon3/GoldNumBg/Num", profile.tongBao.ToString());
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon4/GoldNumBg/Num", profile.shenHun.ToString());
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon5/GoldNumBg/Num",
                profile.competeScoreKnown ? profile.competeScore.ToString() : "-");
        }

        private void LoadAndApplyMainCharacterInventory()
        {
            if (mainCharacterInventorySeedAsset == null) return;
            if (roleEquipmentIcons == null || roleEquipmentIcons.Length != ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount ||
                roleEquipmentQualityFrames == null || roleEquipmentQualityFrames.Length != ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount)
                throw new InvalidOperationException("RoleWindow protagonist equipment views must contain eight slots.");
            if (mainCharacterItemIds == null || mainCharacterItemSprites == null ||
                mainCharacterItemIds.Length != mainCharacterItemSprites.Length)
                throw new InvalidOperationException("RoleWindow protagonist equipment icon catalog is invalid.");

            if (mainCharacterInventoryService == null)
                mainCharacterInventoryService = new ProjectXStandaloneMainCharacterInventoryService(
                    mainCharacterInventorySeedAsset, profile.money, profile.shenHun,
                    initialPlayerName: profile.playerName);
            mainCharacterInventoryState = mainCharacterInventoryService.LoadOrCreate();
            itemUseService = itemUseService ?? new ProjectXRoleItemUseService(
                mainCharacterInventoryService, itemViewCatalog);
            equipmentController.SetState(mainCharacterInventoryState);
            bagController.SetState(mainCharacterInventoryState);
            synthesisController.SetState(mainCharacterInventoryState);
            RefreshWalletViews();
            RefreshComputedAttributes();
        }

        private void ArrangeBag()
        {
            if (mainCharacterInventoryService == null) LoadAndApplyMainCharacterInventory();
            mainCharacterInventoryState = mainCharacterInventoryService.SortBag();
            bagController.SetState(mainCharacterInventoryState);
        }

        public void ShowEquippedItemInfo(int slot)
        {
            ProjectXMainCharacterEquippedItem item = mainCharacterInventoryState?.equip
                .FirstOrDefault(value => value.slot == slot);
            if (item == null) return;
            selectedEquipSlot = slot;
            selectedBagPosition = -1;
            itemInfoController.Show(item.id, true, 1);
        }

        public void ShowBagItemInfo(int position)
        {
            if (selectedTab == 3)
            {
                synthesisController.Select(position);
                return;
            }
            ProjectXMainCharacterBagItem item = mainCharacterInventoryState?.bag
                .FirstOrDefault(value => value.pos == position);
            if (item == null) return;
            selectedBagPosition = position;
            selectedEquipSlot = 0;
            itemInfoController.Show(item.id, false, item.num);
        }

        private void PerformItemInfoAction(ProjectXRoleItemAction action)
        {
            if (mainCharacterInventoryService == null) return;
            if (action == ProjectXRoleItemAction.EquipOrUnequip && selectedEquipSlot > 0)
                mainCharacterInventoryState = mainCharacterInventoryService.UnequipToBag(selectedEquipSlot);
            else if (action == ProjectXRoleItemAction.EquipOrUnequip && selectedBagPosition >= 0)
                mainCharacterInventoryState = mainCharacterInventoryService.WearFromBag(selectedBagPosition);
            else if (action == ProjectXRoleItemAction.Use && selectedBagPosition >= 0)
            {
                ProjectXMainCharacterBagItem item = mainCharacterInventoryState.bag
                    .First(value => value.pos == selectedBagPosition);
                if (item.num > 1)
                {
                    int capturedPosition = selectedBagPosition;
                    quantityInputController.Open(item.num,
                        amount => UseBagItem(capturedPosition, amount));
                    return;
                }
                mainCharacterInventoryState = itemUseService.Use(
                    selectedBagPosition, 1, mainCharacterInventoryState);
            }
            else if (action == ProjectXRoleItemAction.Discard && selectedBagPosition >= 0)
            {
                ProjectXMainCharacterBagItem item = mainCharacterInventoryState.bag
                    .First(value => value.pos == selectedBagPosition);
                if (item.num > 1)
                {
                    int capturedPosition = selectedBagPosition;
                    quantityInputController.Open(item.num,
                        amount => ConsumeBagItem(capturedPosition, amount));
                    return;
                }
                mainCharacterInventoryState = mainCharacterInventoryService.ConsumeFromBag(
                    selectedBagPosition, 1);
            }
            else if (action == ProjectXRoleItemAction.Synthesis)
            {
                CloseItemInfo();
                SelectTab(3);
                return;
            }
            else if (action == ProjectXRoleItemAction.Resolve)
            {
                CloseItemInfo();
                SelectTab(4);
                return;
            }
            else if (action == ProjectXRoleItemAction.Source)
            {
                itemInfoController.ShowSource();
                return;
            }
            else return;
            CloseItemInfo();
            equipmentController.SetState(mainCharacterInventoryState);
            bagController.SetState(mainCharacterInventoryState);
            synthesisController.SetState(mainCharacterInventoryState);
            RefreshWalletViews();
            if (action == ProjectXRoleItemAction.EquipOrUnequip) RefreshComputedAttributes();
        }

        private void UseBagItem(int bagPosition, int amount)
        {
            mainCharacterInventoryState = itemUseService.Use(
                bagPosition, amount, mainCharacterInventoryState);
            CloseItemInfo();
            bagController.SetState(mainCharacterInventoryState);
            synthesisController.SetState(mainCharacterInventoryState);
            RefreshWalletViews();
        }

        private void ConsumeBagItem(int bagPosition, int amount)
        {
            mainCharacterInventoryState = mainCharacterInventoryService.ConsumeFromBag(bagPosition, amount);
            CloseItemInfo();
            bagController.SetState(mainCharacterInventoryState);
            synthesisController.SetState(mainCharacterInventoryState);
        }

        private void PerformSynthesis(int bagPosition, bool all)
        {
            ProjectXMainCharacterBagItem material = mainCharacterInventoryState.bag
                .First(value => value.pos == bagPosition);
            ProjectXMainCharacterItemDefinition recipe = Definition(material.id);
            ProjectXMainCharacterItemDefinition target = Definition(recipe.compoundTargetId);
            mainCharacterInventoryState = mainCharacterInventoryService.SynthesizeFromBag(bagPosition,
                recipe.compoundNeed, target.id, target.type, recipe.compoundTargetNum, all);
            bagController.SetState(mainCharacterInventoryState);
            synthesisController.SetState(mainCharacterInventoryState);
        }

        /// <summary>原 ItemInfoUI 在 RoleMainUI 内对合成/炼化/分解来源直接切同一窗口页签。</summary>
        private void NavigateItemSource(int moduleId, int value)
        {
            if (moduleId == 112) { CloseItemInfo(); SelectTab(3); }
            else if (moduleId == 113) { CloseItemInfo(); SelectTab(4); }
            else if (moduleId == 114) { CloseItemInfo(); SelectTab(5); }
        }

        /// <summary>钱包值跟随背包存档态刷新，不再回退到只读角色档案的启动快照。</summary>
        private void RefreshWalletViews()
        {
            if (mainCharacterInventoryState == null) return;
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon1/GoldNumBg/Num",
                mainCharacterInventoryState.money.ToString());
            SetText("Layer/Panel_12/RoleBag/GoldCheck/GoldIcon4/GoldNumBg/Num",
                mainCharacterInventoryState.shenHun.ToString());
        }

        /// <summary>
        /// 原客户端在 DealMsgEquipList 后重算属性并广播 PowerChanged；这里在同一穿脱事务完成后
        /// 重新汇总当前八槽装备，刷新人物页并通知主 HUD。基础档案不被改写。
        /// </summary>
        private void RefreshComputedAttributes()
        {
            if (profile == null || mainCharacterInventoryState == null || mainCharacterItemDefinitions == null ||
                attributeRules == null) return;
            attributeCalculator = attributeCalculator ??
                new ProjectXRoleAttributeCalculator(mainCharacterItemDefinitions, attributeRules);
            computedAttributes = attributeCalculator.Compute(profile, mainCharacterInventoryState);
            mainCharacterInventoryState = mainCharacterInventoryService.EnsureCurrentHpInitialized(
                computedAttributes.values[3]);
            SetText("Layer/Panel_12/RoleEquip/RolePower/RolePowerBase/PowerNum",
                computedAttributes.combatPower.ToString());
            SetText("Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeNum",
                mainCharacterInventoryState.currentHpInitialized ?
                    $"{mainCharacterInventoryState.currentHp}/{computedAttributes.values[3]}" :
                    $"-/{computedAttributes.values[3]}");
            SetFill("Layer/Panel_12/RoleAttribute/Attribute1/RoleLife/LifeBar",
                mainCharacterInventoryState.currentHpInitialized && computedAttributes.values[3] > 0 ?
                    (float)mainCharacterInventoryState.currentHp / computedAttributes.values[3] : 0f);
            for (int index = 0; index < computedAttributes.values.Length; index++)
                SetText($"Layer/Panel_12/RoleAttribute/Attribute2/BaseBg/Attribute{index + 1}/AttributeNum{index + 1}",
                    computedAttributes.values[index].ToString());
            CombatPowerChanged?.Invoke(computedAttributes.combatPower);
        }

        public void CloseItemInfo()
        {
            selectedBagPosition = -1;
            selectedEquipSlot = 0;
            itemInfoController?.Close();
            quantityInputController?.Close();
        }

        private ProjectXMainCharacterItemDefinition Definition(int itemId)
        {
            return itemViewCatalog.Definition(itemId);
        }

        private void SetText(string path, string value)
        {
            CocosNodeMetadata node = Find(roleCharacterPage, path);
            Text label = node.GetComponent<Text>();
            if (label == null) throw new InvalidOperationException("RoleWindow Text missing at " + path);
            label.text = value;
        }

        private void SetFill(string path, float value)
        {
            Image image = Find(roleCharacterPage, path).GetComponent<Image>();
            if (image != null) image.fillAmount = Mathf.Clamp01(value);
        }

        private void SetActive(string path, bool active) => Find(roleCharacterPage, path).gameObject.SetActive(active);

        public static CocosNodeMetadata Find(GameObject root, string path) =>
            root.GetComponentsInChildren<CocosNodeMetadata>(true).Single(value => value.path == path);
    }
}
