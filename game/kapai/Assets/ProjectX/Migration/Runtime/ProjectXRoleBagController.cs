using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// 主角 200 格背包的虚拟列表控制器。
    /// 预制体只保留一个 BagIcon1 模板；运行时按“可见行 + 一屏缓冲”创建对象池，
    /// 滚动时复用这些格子，因此背包容量增加也不会线性增加 GameObject 数量。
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
        private GameObject[] lockIcons;
        private int[] logicalPositions;
        private int firstRow = -1;
        private bool poolInitialized;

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
            if (scroll != null)
            {
                scroll.onValueChanged.RemoveListener(OnScrolled);
                scroll.onValueChanged.AddListener(OnScrolled);
            }
            BindPoolButtons();
        }

        /// <summary>
        /// 当前窗口切换为原 RoleBagUI.lua 驱动后，ScrollRect 和格子只能有一个
        /// 所有者。移除旧 C# 滚动监听，防止它把预制对象池重新激活并挡住 Lua 格子。
        /// </summary>
        public void SuspendForLua()
        {
            if (scroll != null) scroll.onValueChanged.RemoveListener(OnScrolled);
            enabled = false;
        }

        public void SetState(ProjectXMainCharacterInventoryState inventoryState)
        {
            state = inventoryState;
            EnsurePool();
            Refresh(true);
        }

        public void Refresh(bool force)
        {
            if (state == null || cellButtons == null || cellButtons.Length == 0) return;
            if (!Application.isPlaying || !poolInitialized)
            {
                BindCell(0, 0);
                return;
            }

            float strideY = layout.cellSize.y + layout.spacing.y;
            int columns = Mathf.Max(1, layout.constraintCount);
            int totalRows = Mathf.CeilToInt(state.bagCapacity / (float)columns);
            int poolRows = Mathf.CeilToInt(cellButtons.Length / (float)columns);
            int visibleFirstRow = Mathf.Clamp(Mathf.FloorToInt(scroll.content.anchoredPosition.y /
                Mathf.Max(1f, strideY)), 0, Mathf.Max(0, totalRows - poolRows));
            if (!force && visibleFirstRow == firstRow) return;
            firstRow = visibleFirstRow;

            // GridLayoutGroup 仍负责排版；动态 padding 把复用池定位到当前逻辑行。
            layout.padding.top = Mathf.RoundToInt(firstRow * strideY);
            for (int poolIndex = 0; poolIndex < cellButtons.Length; poolIndex++)
                BindCell(poolIndex, firstRow * columns + poolIndex);
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
        }

        private void EnsurePool()
        {
            if (!Application.isPlaying || poolInitialized) return;
            if (layout == null || scroll == null || cellButtons == null || cellButtons.Length != 1)
                throw new InvalidOperationException("RoleBag prefab must contain exactly one BagIcon1 template.");

            Canvas.ForceUpdateCanvases();
            float strideY = layout.cellSize.y + layout.spacing.y;
            int visibleRows = Mathf.Max(1, Mathf.CeilToInt(scroll.viewport.rect.height / Mathf.Max(1f, strideY)));
            int columns = Mathf.Max(1, layout.constraintCount);
            int poolCount = Mathf.Min(ProjectXStandaloneMainCharacterInventoryService.BagCapacity,
                visibleRows * 2 * columns);

            Button template = cellButtons[0];
            var buttons = cellButtons.ToList();
            var icons = cellIcons.ToList();
            var frames = cellQualityFrames.ToList();
            var counts = cellCounts.ToList();
            for (int i = 1; i < poolCount; i++)
            {
                GameObject cell = Instantiate(template.gameObject, layout.transform, false);
                cell.name = "BagIcon" + (i + 1);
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
            logicalPositions = Enumerable.Repeat(-1, poolCount).ToArray();
            poolInitialized = true;
            BindPoolButtons();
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

        private void OnScrolled(Vector2 _) => Refresh(false);

        private void BindCell(int poolIndex, int position)
        {
            bool inRange = position >= 0 && position < state.bagCapacity;
            cellButtons[poolIndex].gameObject.SetActive(inRange);
            if (!inRange) return;
            if (logicalPositions != null) logicalPositions[poolIndex] = position;

            ProjectXMainCharacterBagItem item = state.bag.SingleOrDefault(value => value.pos == position);
            bool locked = position >= state.unlockedBagCapacity;
            Sprite sprite = item == null || locked ? null : catalog.Sprite(item.id);
            int quality = item == null || locked ? 0 : catalog.Definition(item.id).quality;
            catalog.ApplyIcon(cellIcons[poolIndex], cellQualityFrames[poolIndex], sprite, quality);
            cellCounts[poolIndex].text = item != null && !locked && item.num > 1 ? item.num.ToString() : string.Empty;
            cellButtons[poolIndex].interactable = !locked && item != null;

            if (lockIcons == null || poolIndex >= lockIcons.Length || lockIcons[poolIndex] == null) return;
            lockIcons[poolIndex].SetActive(locked);
            if (locked) lockIcons[poolIndex].transform.SetAsLastSibling();
        }
    }
}
