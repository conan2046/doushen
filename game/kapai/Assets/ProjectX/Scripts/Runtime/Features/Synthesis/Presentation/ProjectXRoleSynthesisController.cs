using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// 原 RoleSynthesisUI 的合成面板控制器。背包仍由公共虚拟列表显示；本组件只接受
    /// 可合成材料选择、展示表配方，并发出单次(op=4)/全部(op=5)请求。
    /// </summary>
    public sealed class ProjectXRoleSynthesisController : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Text description;
        [SerializeField] private Text sourceName;
        [SerializeField] private Text sourceCount;
        [SerializeField] private Image sourceIcon;
        [SerializeField] private Text targetName;
        [SerializeField] private Text targetCount;
        [SerializeField] private Image targetIcon;
        [SerializeField] private Button craftOneButton;
        [SerializeField] private Button craftAllButton;

        private ProjectXRoleItemViewCatalog catalog;
        private ProjectXMainCharacterInventoryState state;

        public event Action<int, bool> CraftRequested;
        public int SelectedBagPosition { get; private set; } = -1;

        public void Configure(GameObject targetPanel, Text targetDescription, Text targetSourceName,
            Text targetSourceCount, Image targetSourceIcon, Text targetTargetName, Text targetTargetCount,
            Image targetTargetIcon, Button oneButton, Button allButton, ProjectXRoleItemViewCatalog itemCatalog)
        {
            panel = targetPanel;
            description = targetDescription;
            sourceName = targetSourceName;
            sourceCount = targetSourceCount;
            sourceIcon = targetSourceIcon;
            targetName = targetTargetName;
            targetCount = targetTargetCount;
            targetIcon = targetTargetIcon;
            craftOneButton = oneButton;
            craftAllButton = allButton;
            catalog = itemCatalog;
            Bind();
            Clear();
        }

        private void Awake() => Bind();

        private void Bind()
        {
            if (craftOneButton != null)
            {
                craftOneButton.onClick.RemoveAllListeners();
                craftOneButton.onClick.AddListener(() => Request(false));
            }
            if (craftAllButton != null)
            {
                craftAllButton.onClick.RemoveAllListeners();
                craftAllButton.onClick.AddListener(() => Request(true));
            }
        }

        public void SetState(ProjectXMainCharacterInventoryState inventory)
        {
            state = inventory;
            if (SelectedBagPosition >= 0 && state.bag.All(value => value.pos != SelectedBagPosition)) Clear();
            else if (SelectedBagPosition >= 0) Select(SelectedBagPosition);
        }

        public bool CanSelect(int bagPosition)
        {
            ProjectXMainCharacterBagItem item = state?.bag.FirstOrDefault(value => value.pos == bagPosition);
            return item != null && catalog.Definition(item.id).compoundTargetId > 0;
        }

        public void Select(int bagPosition)
        {
            ProjectXMainCharacterBagItem item = state?.bag.FirstOrDefault(value => value.pos == bagPosition);
            if (item == null) { Clear(); return; }
            ProjectXMainCharacterItemDefinition definition = catalog.Definition(item.id);
            if (definition.compoundTargetId <= 0) { Clear(); return; }
            ProjectXMainCharacterItemDefinition target = catalog.Definition(definition.compoundTargetId);

            SelectedBagPosition = bagPosition;
            sourceName.text = definition.name;
            sourceCount.text = item.num + "/" + definition.compoundNeed;
            sourceCount.color = item.num >= definition.compoundNeed ? Color.white : Color.red;
            sourceIcon.sprite = catalog.Sprite(definition.id);
            sourceIcon.enabled = sourceIcon.sprite != null;
            sourceIcon.preserveAspect = true;
            targetName.text = target.name;
            targetCount.text = definition.compoundTargetNum.ToString();
            targetIcon.sprite = catalog.Sprite(target.id);
            targetIcon.enabled = targetIcon.sprite != null;
            targetIcon.preserveAspect = true;
            description.text = definition.description;
            craftOneButton.interactable = item.num >= definition.compoundNeed;
            craftAllButton.interactable = craftOneButton.interactable;
        }

        public void Clear()
        {
            SelectedBagPosition = -1;
            if (description != null) description.text = string.Empty;
            if (sourceName != null) sourceName.text = string.Empty;
            if (sourceCount != null) sourceCount.text = string.Empty;
            if (sourceIcon != null) sourceIcon.enabled = false;
            if (targetName != null) targetName.text = string.Empty;
            if (targetCount != null) targetCount.text = string.Empty;
            if (targetIcon != null) targetIcon.enabled = false;
            if (craftOneButton != null) craftOneButton.interactable = false;
            if (craftAllButton != null) craftAllButton.interactable = false;
        }

        private void Request(bool all)
        {
            if (SelectedBagPosition >= 0) CraftRequested?.Invoke(SelectedBagPosition, all);
        }
    }
}
