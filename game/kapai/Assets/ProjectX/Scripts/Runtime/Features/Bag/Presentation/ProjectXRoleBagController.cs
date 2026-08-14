using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// 主角 200 格背包控制器。
    /// 预制体只保留一个隐藏 BagIcon 模板；真正打开背包时一次生成 200 个独立格子。
    /// 每格严格区分：有道具、已解锁空格、未解锁格三种 Cocos 状态。
    /// </summary>
    public sealed class ProjectXRoleBagController : MonoBehaviour
    {
        [SerializeField] private Button[] cellButtons;
        [SerializeField] private Image[] cellIcons;
        [SerializeField] private Image[] cellQualityFrames;
        [SerializeField] private Text[] cellCounts;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private GridLayoutGroup layout;
        [SerializeField] private Button arrangeButton;

        private ProjectXRoleItemViewCatalog catalog;
        private ProjectXMainCharacterInventoryState state;
        private Button templateButton;
        private GameObject[] lockIcons;
        private int[] logicalPositions;
        private bool cellsInitialized;

        public event Action<int> ItemClicked;
        public event Action ArrangeRequested;
        public int RuntimePoolSize => cellButtons?.Length ?? 0;

        public void Configure(Button[] buttons, Image[] icons, Image[] frames, Text[] counts,
            ScrollRect bagScroll, GridLayoutGroup bagLayout, Button targetArrangeButton,
            ProjectXRoleItemViewCatalog itemCatalog)
        {
            cellButtons = buttons;
            cellIcons = icons;
            cellQualityFrames = frames;
            cellCounts = counts;
            scroll = bagScroll;
            layout = bagLayout;
            arrangeButton = targetArrangeButton;
            catalog = itemCatalog;
            if (buttons != null && buttons.Length == 1) templateButton = buttons[0];
            BindStaticEvents();
        }

        private void Awake() => BindStaticEvents();

        private void BindStaticEvents()
        {
            if (arrangeButton != null)
            {
                arrangeButton.onClick.RemoveAllListeners();
                arrangeButton.onClick.AddListener(() => ArrangeRequested?.Invoke());
            }
            BindPoolButtons();
        }

        /// <summary>
        /// 当前窗口切换为原 RoleBagUI.lua 驱动后，ScrollRect 和格子只能有一个
        /// 所有者。移除旧 C# 滚动监听，防止它把预制对象池重新激活并挡住 Lua 格子。
        /// </summary>
        public void SuspendForLua()
        {
            ReleaseGeneratedCells();
            enabled = false;
        }

        public void SetState(ProjectXMainCharacterInventoryState inventoryState)
        {
            state = inventoryState;
            Refresh(true);
        }

        public void Refresh(bool force)
        {
            if (!Application.isPlaying || !enabled || state == null || scroll == null || layout == null ||
                !scroll.gameObject.activeInHierarchy) return;
            EnsureCells();
            for (int cellIndex = 0; cellIndex < cellButtons.Length; cellIndex++)
                BindCell(cellIndex, cellIndex);
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
        }

        private void EnsureCells()
        {
            if (!Application.isPlaying || cellsInitialized) return;
            if (layout == null || scroll == null || templateButton == null)
                throw new InvalidOperationException("RoleBag prefab must contain exactly one hidden BagIcon template.");

            var buttons = new List<Button>(ProjectXStandaloneMainCharacterInventoryService.BagCapacity);
            var icons = new List<Image>(ProjectXStandaloneMainCharacterInventoryService.BagCapacity);
            var frames = new List<Image>(ProjectXStandaloneMainCharacterInventoryService.BagCapacity);
            var counts = new List<Text>(ProjectXStandaloneMainCharacterInventoryService.BagCapacity);
            for (int i = 0; i < ProjectXStandaloneMainCharacterInventoryService.BagCapacity; i++)
            {
                GameObject cell = Instantiate(templateButton.gameObject, layout.transform, false);
                cell.name = "BagIcon" + (i + 1);
                cell.SetActive(true);
                buttons.Add(cell.GetComponent<Button>());
                icons.Add(cell.transform.Find("MainCharacterBagIcon_Runtime").GetComponent<Image>());
                frames.Add(cell.transform.Find("MainCharacterBagQualityFrame_Runtime").GetComponent<Image>());
                counts.Add(cell.transform.Find("MainCharacterBagCount_Runtime").GetComponent<Text>());
            }
            cellButtons = buttons.ToArray();
            cellIcons = icons.ToArray();
            cellQualityFrames = frames.ToArray();
            cellCounts = counts.ToArray();
            lockIcons = cellButtons.Select(value => value.transform.Find("CloseIcon")?.gameObject).ToArray();
            logicalPositions = Enumerable.Repeat(-1, cellButtons.Length).ToArray();
            cellsInitialized = true;
            BindPoolButtons();
        }

        private void ReleaseGeneratedCells()
        {
            if (!cellsInitialized) return;
            for (int i = 0; i < (cellButtons?.Length ?? 0); i++)
            {
                GameObject cell = cellButtons[i] != null ? cellButtons[i].gameObject : null;
                if (cell == null || cell == templateButton?.gameObject) continue;
                cell.SetActive(false);
                cell.transform.SetParent(null, false);
                Destroy(cell);
            }
            cellButtons = templateButton != null ? new[] { templateButton } : Array.Empty<Button>();
            cellIcons = templateButton != null
                ? new[] { templateButton.transform.Find("MainCharacterBagIcon_Runtime")?.GetComponent<Image>() }
                : Array.Empty<Image>();
            cellQualityFrames = templateButton != null
                ? new[] { templateButton.transform.Find("MainCharacterBagQualityFrame_Runtime")?.GetComponent<Image>() }
                : Array.Empty<Image>();
            cellCounts = templateButton != null
                ? new[] { templateButton.transform.Find("MainCharacterBagCount_Runtime")?.GetComponent<Text>() }
                : Array.Empty<Text>();
            lockIcons = null;
            logicalPositions = null;
            cellsInitialized = false;
        }

        private void BindPoolButtons()
        {
            for (int i = 0; i < (cellButtons?.Length ?? 0); i++)
            {
                int poolIndex = i;
                cellButtons[i].onClick.RemoveAllListeners();
                cellButtons[i].onClick.AddListener(() =>
                {
                    if (logicalPositions == null || poolIndex >= logicalPositions.Length) return;
                    int logicalPosition = logicalPositions[poolIndex];
                    if (state?.bag.Any(value => value.pos == logicalPosition) == true)
                        ItemClicked?.Invoke(logicalPosition);
                });
            }
        }

        private void BindCell(int cellIndex, int position)
        {
            bool inRange = position >= 0 && position < state.bagCapacity;
            cellButtons[cellIndex].gameObject.SetActive(inRange);
            if (!inRange) return;
            if (logicalPositions != null) logicalPositions[cellIndex] = position;

            ProjectXMainCharacterBagItem item = state.bag.SingleOrDefault(value => value.pos == position);
            bool locked = position >= state.unlockedBagCapacity;
            Sprite sprite = item == null || locked ? null : catalog.Sprite(item.id);
            int quality = item == null || locked ? 0 : catalog.Definition(item.id).quality;
            catalog.ApplyIcon(cellIcons[cellIndex], cellQualityFrames[cellIndex], sprite, quality);
            bool occupied = item != null && !locked;
            bool showCount = occupied && item.num > 1;
            cellIcons[cellIndex].gameObject.SetActive(occupied);
            cellQualityFrames[cellIndex].gameObject.SetActive(occupied);
            cellCounts[cellIndex].text = showCount ? item.num.ToString() : string.Empty;
            cellCounts[cellIndex].gameObject.SetActive(showCount);
            cellButtons[cellIndex].interactable = occupied;

            Transform select = cellButtons[cellIndex].transform.Find("SelectIcon");
            Transform unlock = cellButtons[cellIndex].transform.Find("UnlockIcon");
            if (select != null) select.gameObject.SetActive(false);
            if (unlock != null) unlock.gameObject.SetActive(false);
            if (lockIcons == null || cellIndex >= lockIcons.Length || lockIcons[cellIndex] == null) return;
            lockIcons[cellIndex].SetActive(locked);
            if (locked) lockIcons[cellIndex].transform.SetAsLastSibling();
        }
    }
}
