using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>只负责把正式窗口框架和 Unity EventSystem 输入转接给原 RoleMainUI Lua。</summary>
    public sealed class ProjectXLuaRoleWindowController : MonoBehaviour
    {
        [SerializeField] private ProjectXOriginalRoleUiController legacyController;
        [SerializeField] private GameObject firstClassFrame;
        [SerializeField] private GameObject legacyCharacterPage;
        [SerializeField] private GameObject legacyItemInfo;
        [SerializeField] private GameObject legacyQuantityInput;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private Text title;
        private ProjectXLuaRuntime runtime;
        private Action closed;
        private int selectedTab;
        private readonly List<PrefabRectSnapshot> prefabRectSnapshots = new List<PrefabRectSnapshot>();

        public int SelectedTab => selectedTab;
        public bool IsOpen => runtime != null && gameObject.activeSelf;
        public int PrefabLayoutNodeCount => prefabRectSnapshots.Count;
        public bool PrefabLayoutUnchanged
        {
            get
            {
                for (int i = 0; i < prefabRectSnapshots.Count; i++)
                    if (!prefabRectSnapshots[i].MatchesCurrent()) return false;
                return prefabRectSnapshots.Count > 0;
            }
        }

        public void Configure(ProjectXOriginalRoleUiController legacy, GameObject frame, GameObject characterPage,
            GameObject itemInfo, GameObject quantityInput, Button close, Button[] tabs, Text titleText)
        {
            legacyController = legacy;
            firstClassFrame = frame;
            legacyCharacterPage = characterPage;
            legacyItemInfo = itemInfo;
            legacyQuantityInput = quantityInput;
            closeButton = close;
            tabButtons = tabs;
            title = titleText;
        }

        public void Open(int tab, Action onClosed)
        {
            runtime = GetComponentInParent<ProjectXLuaRuntime>();
            CocosUiCompatibilityRuntime compatibility = GetComponentInParent<CocosUiCompatibilityRuntime>();
            if (runtime == null || compatibility == null)
                throw new MissingComponentException("Role Lua runtime/compatibility is missing.");
            if (!runtime.IsInitialized) runtime.Initialize(compatibility);
            closed = onClosed;
            if (legacyController != null) legacyController.enabled = false;
            // 当前 RoleCharacterPage Prefab 是界面权威来源。原 Lua 只能绑定并驱动
            // 这份实例，不能再实例化旧 CSB 覆盖用户已经调整过的层级和布局。
            if (legacyCharacterPage != null) legacyCharacterPage.SetActive(true);
            Canvas.ForceUpdateCanvases();
            CapturePrefabLayout();
            if (legacyItemInfo != null) legacyItemInfo.SetActive(false);
            HideLegacyItemInfoPlaceholder();
            if (legacyQuantityInput != null) legacyQuantityInput.SetActive(false);
            if (firstClassFrame != null) firstClassFrame.SetActive(true);
            legacyController?.SuspendLegacyBagForLua();
            ClearLegacyBusinessButtonListeners();
            runtime.BindOriginalRolePrefab(legacyCharacterPage, legacyItemInfo, legacyQuantityInput);
            runtime.OpenOriginalRoleMain(Mathf.Clamp(tab, 1, 5), transform);
            gameObject.SetActive(true);
        }

        public void SelectTab(int tab)
        {
            int value = Mathf.Clamp(tab, 1, 5);
            // FClassBg页签控件先更新按钮选中态，再把索引交给原Lua回调；如果原Lua
            // 拒绝切页，会通过SelectTab消息把按钮恢复到原索引。
            ApplyLuaSelectedTab(value);
            runtime.InvokeOriginalRoleTabCallback(value);
        }

        public void Close()
        {
            if (runtime == null || !runtime.InvokeOriginalRoleCloseCallback()) CloseCore(true);
        }

        public void CloseSilently()
        {
            CloseCore(false);
        }

        private void CloseCore(bool notify)
        {
            runtime?.CloseOriginalRoleMain();
            runtime?.UnbindOriginalRolePrefab();
            ClearFrameButtonListeners();
            gameObject.SetActive(false);
            Action callback = closed;
            closed = null;
            if (notify) callback?.Invoke();
        }

        public void ConfigureLuaTabs(string[] names)
        {
            for (int i = 0; i < (tabButtons?.Length ?? 0); i++)
            {
                int tab = i + 1;
                Button button = tabButtons[i];
                if (button == null) continue;
                button.onClick.RemoveAllListeners();
                if (names != null && i < names.Length && !string.IsNullOrEmpty(names[i]))
                {
                    Text[] labels = button.GetComponentsInChildren<Text>(true);
                    for (int labelIndex = 0; labelIndex < labels.Length; labelIndex++)
                        labels[labelIndex].text = names[i];
                }
                tabButtons[i].onClick.AddListener(() => SelectTab(tab));
            }
        }

        public void ConfigureLuaCloseCallback()
        {
            if (closeButton == null) return;
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }

        public void ApplyLuaTitle(string value)
        {
            if (title != null) title.text = value ?? string.Empty;
        }

        public void ApplyLuaSelectedTab(int tab)
        {
            ApplySelectedTab(Mathf.Clamp(tab, 1, 5));
        }

        public void CloseFromLua()
        {
            CloseCore(true);
        }

        private void ClearFrameButtonListeners()
        {
            if (closeButton != null) closeButton.onClick.RemoveAllListeners();
            for (int i = 0; i < (tabButtons?.Length ?? 0); i++)
                if (tabButtons[i] != null) tabButtons[i].onClick.RemoveAllListeners();
        }

        private void ClearLegacyBusinessButtonListeners()
        {
            // 该 Prefab 原先由 C# 控制器配置过同一批业务按钮。切换为原 Lua 驱动后
            // 必须先清掉旧监听，否则一次 EventSystem 点击会同时执行 C# 与 Lua 两个事务。
            var roots = new[] { legacyCharacterPage, legacyItemInfo, legacyQuantityInput };
            for (int rootIndex = 0; rootIndex < roots.Length; rootIndex++)
            {
                if (roots[rootIndex] == null) continue;
                Button[] buttons = roots[rootIndex].GetComponentsInChildren<Button>(true);
                for (int buttonIndex = 0; buttonIndex < buttons.Length; buttonIndex++)
                    buttons[buttonIndex].onClick.RemoveAllListeners();
            }
        }

        private void ApplySelectedTab(int tab)
        {
            selectedTab = tab;
            for (int i = 0; i < (tabButtons?.Length ?? 0); i++)
            {
                Button button = tabButtons[i];
                if (button == null) continue;
                bool selected = i == tab - 1;
                Transform choose = button.transform.Find("ChooseBg");
                if (choose != null) choose.gameObject.SetActive(selected);
                button.interactable = !selected;
                Transform prompt = button.transform.Find("Prompt");
                if (prompt != null) prompt.gameObject.SetActive(false);
            }
        }

        private void HideLegacyItemInfoPlaceholder()
        {
            if (legacyItemInfo == null) return;
            Transform[] nodes = legacyItemInfo.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < nodes.Length; i++)
                if (string.Equals(nodes[i].name, "RoleItemInfoContentText_Runtime", StringComparison.Ordinal))
                    nodes[i].gameObject.SetActive(false);
        }

        private void CapturePrefabLayout()
        {
            prefabRectSnapshots.Clear();
            if (legacyCharacterPage == null) return;
            RectTransform[] nodes = legacyCharacterPage.GetComponentsInChildren<RectTransform>(true);
            for (int i = 0; i < nodes.Length; i++)
            {
                // LayoutGroup 的直接子节点位置本来就由内容数量实时计算，不属于
                // Prefab 手工布局字段；其容器本身仍纳入保护与比对。
                if (nodes[i].parent != null &&
                    (nodes[i].parent.GetComponent<LayoutGroup>() != null ||
                     nodes[i].parent.GetComponent<CocosUiScrollProxy>() != null)) continue;
                prefabRectSnapshots.Add(new PrefabRectSnapshot(nodes[i]));
            }
        }

        /// <summary>只记录布局字段；文本、显隐、图标等业务表现允许由原 Lua 更新。</summary>
        private sealed class PrefabRectSnapshot
        {
            private readonly RectTransform target;
            private readonly Vector2 anchorMin;
            private readonly Vector2 anchorMax;
            private readonly Vector2 pivot;
            private readonly Vector2 anchoredPosition;
            private readonly Vector2 sizeDelta;
            private readonly Vector3 localScale;

            public PrefabRectSnapshot(RectTransform source)
            {
                target = source;
                anchorMin = source.anchorMin;
                anchorMax = source.anchorMax;
                pivot = source.pivot;
                anchoredPosition = source.anchoredPosition;
                sizeDelta = source.sizeDelta;
                localScale = source.localScale;
            }

            public bool MatchesCurrent() => target != null &&
                target.anchorMin == anchorMin && target.anchorMax == anchorMax && target.pivot == pivot &&
                target.anchoredPosition == anchoredPosition && target.sizeDelta == sizeDelta &&
                target.localScale == localScale;
        }
    }
}
