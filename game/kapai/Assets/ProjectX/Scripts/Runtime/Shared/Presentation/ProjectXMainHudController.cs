using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class ProjectXMainHudProfile
    {
        public int schemaVersion;
        public string playerName;
        public int level;
        public int professional;
        public long experience;
        public long nextLevelExperience;
        public int combatPower;
        public int vipLevel;
        public int money;
        public int tongBao;
        public int bindTongBao;
        public int stamina;
        public int staminaMaximum;
        public int mapId;
        public string mapName;
        public int positionX;
        public int positionY;
        public int[] ownedWingIds;
        public int[] ownedArtifactIds;
        public string roleProtocol;
        public string roleProtocolReaderSha256;
        public string profileSource;
        public string profileSourceSha256;
        public string mapSource;
        public string mapSourceSha256;
    }

    [Serializable] public sealed class ProjectXMainHudCondition { public int type; public int value; }
    [Serializable] public sealed class ProjectXMainHudExcludedPath { public string path; public string reason; }
    [Serializable]
    public sealed class ProjectXMainHudFunctionEntry
    {
        public int functionId;
        public string buttonPath;
        public bool standaloneEnabled;
        public string scopeReason;
        public bool defaultDisplay;
        public bool matchAll;
        public ProjectXMainHudCondition[] conditions;
    }

    [Serializable]
    public sealed class ProjectXMainHudFunctionCatalog
    {
        public int schemaVersion;
        public string visibilityRule;
        public ProjectXMainHudFunctionEntry[] entries;
        public ProjectXMainHudExcludedPath[] excludedPaths;
    }

    /// <summary>
    /// Binds source-authored MainUI nodes to the standalone role profile. Visibility is evaluated
    /// by source controller type: function rows use Function_Level conditions; state-driven nodes
    /// stay hidden until their own local service provides state. Scope exclusions run first.
    /// </summary>
    public sealed class ProjectXMainHudController : MonoBehaviour
    {
        [SerializeField] private GameObject hud;
        [SerializeField] private TextAsset profileAsset;
        [SerializeField] private TextAsset functionCatalogAsset;
        [SerializeField] private Sprite[] professionalHeadSprites;

        private ProjectXMainHudProfile profile;
        private ProjectXMainHudFunctionCatalog catalog;
        private readonly Dictionary<RectTransform, Vector2> expandedGroupPositions = new Dictionary<RectTransform, Vector2>();
        private readonly Dictionary<RectTransform, Vector2> groupAnimationStarts = new Dictionary<RectTransform, Vector2>();
        private readonly Dictionary<RectTransform, Vector2> groupAnimationTargets = new Dictionary<RectTransform, Vector2>();
        private Toggle functionPanelToggle;
        private Coroutine functionPanelAnimation;
        private bool functionPanelExpanded = true;

        private static readonly string[][] SourceButtonOrders =
        {
            new[] { "btn_shangcheng", "btn_fuben", "btn_paihangbang", "btn_jingji", "btn_Auto" },
            new[] { "btn_jineng", "btn_shenjiang", "btn_chouka", "btn_duanzao", "btn_bangpai", "btn_xitong", "btn_kuafu" },
            new[] { "btn_Bag", "btn_chenghao", "btn_zuoqi", "btn_yuyi", "btn_shenqi", "btn_xianhua" },
            new[] { "btn_fuli", "btn_mubiao", "btn_jingjie" },
        };

        private static readonly int[] SourceButtonOrderGroups = { 1, 3, 4, 8 };
        private static readonly int[] CollapsibleGroups = { 3, 4, 8 };

        public ProjectXMainHudProfile Profile => profile;
        public int CurrentLevel => profile == null ? 0 : profile.level;
        public bool IsFunctionPanelExpanded => functionPanelExpanded;

        /// <summary>装备穿脱重算后刷新主 HUD 战力；基础 Profile 仍由原数据源加载。</summary>
        public void SetRuntimeCombatPower(int value)
        {
            if (profile == null) Load();
            profile.combatPower = value;
            SetText("Layer/Main_UI/Head/bg_CombatEffetiveness/Value", value.ToString());
        }

        public void Configure(GameObject sourceHud, TextAsset sourceProfile, TextAsset sourceCatalog, Sprite[] headSprites)
        {
            hud = sourceHud;
            profileAsset = sourceProfile;
            functionCatalogAsset = sourceCatalog;
            professionalHeadSprites = headSprites;
            LoadAndApply();
        }

        private void Awake()
        {
            if (hud != null && profileAsset != null && functionCatalogAsset != null) LoadAndApply();
        }

        private void Update()
        {
            if (hud == null || !hud.activeInHierarchy) return;
            SetTextOptional("Layer/Main_UI/Map/Time", DateTime.Now.ToString("HH:mm"));
        }

        public void ApplyLevelForAcceptance(int level)
        {
            if (profile == null) Load();
            profile.level = level;
            ApplyData();
            ApplyVisibility();
        }

        public int[] GetVisibleFunctionIdsForLevel(int level)
        {
            if (profile == null || catalog == null) Load();
            int original = profile.level;
            profile.level = level;
            int[] result = catalog.entries.Where(IsFunctionVisible).Select(value => value.functionId).ToArray();
            profile.level = original;
            return result;
        }

        private void LoadAndApply()
        {
            Load();
            ApplyData();
            ApplyVisibility();
            InitializeFunctionPanel();
        }

        private void Load()
        {
            if (profileAsset == null || string.IsNullOrWhiteSpace(profileAsset.text))
                throw new InvalidOperationException("Main HUD profile asset is missing.");
            if (functionCatalogAsset == null || string.IsNullOrWhiteSpace(functionCatalogAsset.text))
                throw new InvalidOperationException("Main HUD function catalog asset is missing.");
            profile = JsonUtility.FromJson<ProjectXMainHudProfile>(profileAsset.text);
            catalog = JsonUtility.FromJson<ProjectXMainHudFunctionCatalog>(functionCatalogAsset.text);
            if (profile == null || profile.schemaVersion != 1) throw new InvalidOperationException("Unsupported Main HUD profile.");
            if (catalog == null || catalog.schemaVersion != 2 || catalog.entries == null || catalog.excludedPaths == null)
                throw new InvalidOperationException("Unsupported Main HUD function catalog.");
        }

        private void ApplyData()
        {
            SetText("Layer/Main_UI/Head/bg_Level/Value", profile.level.ToString());
            SetText("Layer/Main_UI/Head/bg_CombatEffetiveness/Value", profile.combatPower.ToString());
            SetText("Layer/Main_UI/Head/bg_VIP/Value", "VIP" + profile.vipLevel);
            SetText("Layer/Main_UI/Map/MapName", profile.mapName);
            SetText("Layer/Main_UI/Map/Coordinate", $"{profile.positionX},{profile.positionY}");
            SetTextOptional("Layer/Main_UI/Map/Time", DateTime.Now.ToString("HH:mm"));

            CocosNodeMetadata expNode = Find("Layer/Main_UI/EXPBar", false);
            Image exp = expNode == null ? null : expNode.GetComponent<Image>();
            if (exp != null)
                exp.fillAmount = profile.nextLevelExperience <= 0 ? 0f :
                    Mathf.Clamp01((float)profile.experience / profile.nextLevelExperience);

            CocosNodeMetadata headNode = Find("Layer/Main_UI/Head/Icon", false);
            Image head = headNode == null ? null : headNode.GetComponent<Image>();
            int spriteIndex = profile.professional - 1;
            if (head != null && professionalHeadSprites != null && spriteIndex >= 0 && spriteIndex < professionalHeadSprites.Length)
                head.sprite = professionalHeadSprites[spriteIndex];
        }

        private void ApplyVisibility()
        {
            foreach (int group in new[] { 1, 3, 4, 6, 8 })
            {
                CocosNodeMetadata groupNode = Find($"Layer/Main_UI/ButtonGroup{group}", false);
                if (groupNode != null) groupNode.gameObject.SetActive(true);
            }

            foreach (ProjectXMainHudExcludedPath excluded in catalog.excludedPaths)
            {
                CocosNodeMetadata node = Find(excluded.path, false);
                if (node != null) node.gameObject.SetActive(false);
            }

            foreach (ProjectXMainHudFunctionEntry entry in catalog.entries)
            {
                CocosNodeMetadata node = Find(entry.buttonPath, false);
                if (node != null) node.gameObject.SetActive(IsFunctionVisible(entry));
            }

            SortVisibleFunctionButtons();
            HideEmptyFunctionGroups();
        }

        /// <summary>
        /// Cocos MainUI.sortButtonGroup equivalent. The source arrays define stable business order;
        /// inactive entries are removed before alignment so conditional visibility never leaves gaps.
        /// </summary>
        public void SortVisibleFunctionButtons()
        {
            for (int i = 0; i < SourceButtonOrderGroups.Length; i++)
            {
                int group = SourceButtonOrderGroups[i];
                CocosNodeMetadata groupNode = Find($"Layer/Main_UI/ButtonGroup{group}", false);
                RectTransform parent = groupNode == null ? null : groupNode.GetComponent<RectTransform>();
                if (parent == null) continue;

                var visible = new List<RectTransform>();
                foreach (string childName in SourceButtonOrders[i])
                {
                    Transform child = parent.Find(childName);
                    RectTransform rect = child as RectTransform;
                    if (rect != null && rect.gameObject.activeSelf) visible.Add(rect);
                }

                if (visible.Count == 0) continue;
                bool leftToRight = group == 1;
                float cursor = leftToRight ? 0f : parent.rect.width;
                foreach (RectTransform rect in visible)
                {
                    float width = rect.rect.width * Mathf.Abs(rect.localScale.x);
                    float x = leftToRight
                        ? cursor + rect.pivot.x * width
                        : cursor - (1f - rect.pivot.x) * width;
                    rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
                    cursor += leftToRight ? width : -width;
                }
            }
        }

        private void InitializeFunctionPanel()
        {
            CocosNodeMetadata lockerNode = Find("Layer/Main_UI/locker", false);
            functionPanelToggle = lockerNode == null ? null : lockerNode.GetComponent<Toggle>();
            expandedGroupPositions.Clear();
            foreach (int group in CollapsibleGroups)
            {
                CocosNodeMetadata node = Find($"Layer/Main_UI/ButtonGroup{group}", false);
                RectTransform rect = node == null ? null : node.GetComponent<RectTransform>();
                if (rect != null) expandedGroupPositions[rect] = rect.anchoredPosition;
            }

            functionPanelExpanded = true;
            if (functionPanelToggle != null)
            {
                functionPanelToggle.onValueChanged.RemoveListener(OnFunctionPanelToggleChanged);
                functionPanelToggle.SetIsOnWithoutNotify(true);
                functionPanelToggle.onValueChanged.AddListener(OnFunctionPanelToggleChanged);
            }
            SetFunctionPanelExpanded(true, false);
        }

        private void OnFunctionPanelToggleChanged(bool expanded) => SetFunctionPanelExpanded(expanded, true);

        /// <summary>Cocos MainUI.openOrCloseBtmBtnNew equivalent (0.5 second horizontal move).</summary>
        public void SetFunctionPanelExpanded(bool expanded, bool animate)
        {
            functionPanelExpanded = expanded;
            if (functionPanelToggle != null && functionPanelToggle.isOn != expanded)
                functionPanelToggle.SetIsOnWithoutNotify(expanded);

            groupAnimationStarts.Clear();
            groupAnimationTargets.Clear();
            foreach (KeyValuePair<RectTransform, Vector2> pair in expandedGroupPositions)
            {
                RectTransform rect = pair.Key;
                if (rect == null) continue;
                groupAnimationStarts[rect] = rect.anchoredPosition;
                groupAnimationTargets[rect] = pair.Value + (expanded ? Vector2.zero : Vector2.right * rect.rect.width);
            }

            if (functionPanelAnimation != null) StopCoroutine(functionPanelAnimation);
            functionPanelAnimation = null;
            if (!animate)
            {
                foreach (KeyValuePair<RectTransform, Vector2> pair in groupAnimationTargets)
                    pair.Key.anchoredPosition = pair.Value;
                return;
            }
            functionPanelAnimation = StartCoroutine(AnimateFunctionPanel());
        }

        private IEnumerator AnimateFunctionPanel()
        {
            const float duration = 0.5f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                foreach (KeyValuePair<RectTransform, Vector2> pair in groupAnimationTargets)
                    pair.Key.anchoredPosition = Vector2.Lerp(groupAnimationStarts[pair.Key], pair.Value, t);
                yield return null;
            }
            foreach (KeyValuePair<RectTransform, Vector2> pair in groupAnimationTargets)
                pair.Key.anchoredPosition = pair.Value;
            functionPanelAnimation = null;
        }

        private bool IsFunctionVisible(ProjectXMainHudFunctionEntry entry)
        {
            if (!entry.standaloneEnabled) return false;
            if (entry.defaultDisplay) return true;
            if (entry.conditions == null || entry.conditions.Length == 0) return false;
            return entry.matchAll ? entry.conditions.All(IsConditionMet) : entry.conditions.Any(IsConditionMet);
        }

        private bool IsConditionMet(ProjectXMainHudCondition condition)
        {
            switch (condition.type)
            {
                case 1: return profile.level >= condition.value;
                case 60009: return profile.ownedWingIds != null && profile.ownedWingIds.Contains(condition.value);
                case 60011: return profile.ownedArtifactIds != null && profile.ownedArtifactIds.Contains(condition.value);
                default: return false;
            }
        }

        private void HideEmptyFunctionGroups()
        {
            foreach (int group in new[] { 1, 3, 4, 6, 8 })
            {
                CocosNodeMetadata node = Find($"Layer/Main_UI/ButtonGroup{group}", false);
                if (node == null || !node.gameObject.activeSelf) continue;
                bool anyVisible = node.transform.Cast<Transform>().Any(child => child.gameObject.activeSelf);
                node.gameObject.SetActive(anyVisible);
            }
        }

        private void SetText(string path, string value)
        {
            CocosNodeMetadata node = Find(path, true);
            Text label = node.GetComponent<Text>();
            if (label == null) throw new InvalidOperationException("Main HUD Text missing at " + path);
            label.text = value;
        }

        private void SetTextOptional(string path, string value)
        {
            CocosNodeMetadata node = Find(path, false);
            Text label = node == null ? null : node.GetComponent<Text>();
            if (label != null) label.text = value;
        }

        private CocosNodeMetadata Find(string path, bool required)
        {
            CocosNodeMetadata value = hud == null ? null : hud.GetComponentsInChildren<CocosNodeMetadata>(true)
                .FirstOrDefault(node => string.Equals(node.path, path, StringComparison.Ordinal));
            if (required && value == null) throw new InvalidOperationException("Main HUD node missing: " + path);
            return value;
        }
    }
}
