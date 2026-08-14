using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// RoleEquip 的八个主角装备槽控制器。
    /// 只负责显示当前已穿戴装备与转发槽位点击；玩家背包状态和穿脱规则仍由
    /// ProjectXStandaloneMainCharacterInventoryService 管理，避免 UI 脚本持有业务状态。
    /// </summary>
    public sealed class ProjectXRoleEquipmentController : MonoBehaviour
    {
        [SerializeField] private Button[] slotButtons;
        [SerializeField] private Image[] slotIcons;
        [SerializeField] private Image[] slotQualityFrames;

        private ProjectXRoleItemViewCatalog catalog;
        private ProjectXMainCharacterInventoryState state;

        public event Action<int> SlotClicked;

        public void Configure(Button[] buttons, Image[] icons, Image[] qualityFrames,
            ProjectXRoleItemViewCatalog itemCatalog)
        {
            slotButtons = buttons;
            slotIcons = icons;
            slotQualityFrames = qualityFrames;
            catalog = itemCatalog;
            Bind();
        }

        private void Awake() => Bind();

        private void Bind()
        {
            for (int i = 0; i < (slotButtons?.Length ?? 0); i++)
            {
                int slot = i + 1;
                slotButtons[i].onClick.RemoveAllListeners();
                slotButtons[i].onClick.AddListener(() => SlotClicked?.Invoke(slot));
            }
        }

        public void SetState(ProjectXMainCharacterInventoryState inventoryState)
        {
            state = inventoryState;
            if (catalog == null || state == null) return;
            if (slotIcons?.Length != ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount ||
                slotQualityFrames?.Length != ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount)
                throw new InvalidOperationException("RoleEquip must contain exactly eight protagonist slots.");

            for (int slot = 1; slot <= ProjectXStandaloneMainCharacterInventoryService.EquipSlotCount; slot++)
            {
                ProjectXMainCharacterEquippedItem item = state.equip.SingleOrDefault(value => value.slot == slot);
                Sprite sprite = item == null ? null : catalog.Sprite(item.id);
                int quality = item == null ? 0 : catalog.Definition(item.id).quality;
                catalog.ApplyIcon(slotIcons[slot - 1], slotQualityFrames[slot - 1], sprite, quality);
            }
        }
    }
}
