using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public enum ProjectXRoleItemAction
    {
        None,
        EquipOrUnequip,
        Use,
        Discard,
        Sale,
        Synthesis,
        Resolve,
        Source,
    }

    /// <summary>
    /// Cocos ItemInfoLayer 的主角物品详情控制器。
    /// 数据来自原 item_template.dat；本脚本只决定字段如何展示，以及把穿戴/卸下意图
    /// 回传给上层。普通道具的使用、出售、丢弃、合成等行为没有在本脚本里伪造。
    /// </summary>
    public sealed class ProjectXRoleItemInfoController : MonoBehaviour
    {
        [SerializeField] private GameObject popup;
        [SerializeField] private Button backgroundClose;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] actionButtons;
        [SerializeField] private Text[] actionTexts;
        [SerializeField] private Text itemName;
        [SerializeField] private Text itemType;
        [SerializeField] private Text itemPower;
        [SerializeField] private Text itemDescription;
        [SerializeField] private Image itemIcon;
        [SerializeField] private Image itemQualityFrame;

        private ProjectXRoleItemViewCatalog catalog;
        private ProjectXRoleOriginalTextBindings originalText;
        private ProjectXRoleAttributeCalculator attributeCalculator;
        private ProjectXMainCharacterItemDefinition displayedDefinition;
        private readonly ProjectXRoleItemAction[] visibleActions = new ProjectXRoleItemAction[5];

        public event Action<ProjectXRoleItemAction> ActionRequested;
        public bool IsOpen => popup != null && popup.activeSelf;
        public int DisplayedItemId { get; private set; }

        public void Configure(GameObject targetPopup, Button targetBackgroundClose, Button targetClose,
            Button[] targetActions, Text[] targetActionTexts, Text targetName, Text targetType,
            Text targetPower, Text targetDescription, Image targetIcon, Image targetQualityFrame,
            ProjectXRoleItemViewCatalog itemCatalog,
            ProjectXRoleOriginalTextBindings sourceText, ProjectXRoleAttributeRule[] attributeRules)
        {
            popup = targetPopup;
            backgroundClose = targetBackgroundClose;
            closeButton = targetClose;
            actionButtons = targetActions;
            actionTexts = targetActionTexts;
            itemName = targetName;
            itemType = targetType;
            itemPower = targetPower;
            itemDescription = targetDescription;
            itemIcon = targetIcon;
            itemQualityFrame = targetQualityFrame;
            catalog = itemCatalog;
            originalText = sourceText;
            attributeCalculator = new ProjectXRoleAttributeCalculator(
                itemCatalog.Definitions, attributeRules);
            Bind();
            Close();
        }

        private void Awake() => Bind();

        private void Bind()
        {
            if (backgroundClose != null)
            {
                backgroundClose.onClick.RemoveListener(Close);
                backgroundClose.onClick.AddListener(Close);
            }
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(Close);
                closeButton.onClick.AddListener(Close);
            }
            for (int index = 0; index < (actionButtons?.Length ?? 0); index++)
            {
                int captured = index;
                actionButtons[index].onClick.RemoveAllListeners();
                actionButtons[index].onClick.AddListener(() => ActionRequested?.Invoke(visibleActions[captured]));
            }
        }

        public void Show(int itemId, bool equipped, int stackCount)
        {
            if (popup == null || catalog == null) return;
            GetComponent<ProjectXRoleItemSourceController>()?.Hide();
            ProjectXMainCharacterItemDefinition definition = catalog.Definition(itemId);
            displayedDefinition = definition;
            int slot = ProjectXStandaloneMainCharacterInventoryService.SlotForType(definition.type);
            bool isEquipment = slot > 0;

            DisplayedItemId = itemId;
            popup.SetActive(true);
            popup.transform.SetAsLastSibling();
            itemName.text = definition.name;
            itemName.color = QualityColor(definition.quality);
            // 原 ItemInfoUI.lua 的 Bag/Equip 分支会把 typeLabel 清空，不在 C# 自创类型或状态文案。
            itemType.text = string.Empty;
            int power = isEquipment ? attributeCalculator.ComputeItemBasePower(definition) : 0;
            itemPower.text = power > 0 ? originalText.itemPower + ":" + power : string.Empty;

            // 装备职业由类型末位编码；普通道具没有职业限制，不能套用该规则。
            int profession = Mathf.Clamp(definition.type % 10, 1, 6);
            string requirement = isEquipment
                ? originalText.itemNeedProfession + originalText.professionNames[profession] + "\n" : string.Empty;
            string attributes = string.Empty;
            if (definition.baseAttributes != null)
            {
                for (int index = 0; index < definition.baseAttributes.Length; index++)
                    if (definition.baseAttributes[index] > 0)
                        attributes += attributeCalculator.AttributeName(index + 1) + "：" +
                                      definition.baseAttributes[index] + "\n";
            }
            string origin = string.IsNullOrWhiteSpace(definition.origin) ? string.Empty : "\n" + definition.origin;
            itemDescription.text = requirement + attributes + definition.description + origin;
            catalog.ApplyIcon(itemIcon, itemQualityFrame, catalog.Sprite(itemId), definition.quality);

            // InitItemBtns 的顺序：主操作（穿脱/使用/合成）、出售、炼化或丢弃、来源。
            // 类型只说明原客户端可能存在“使用”入口；只有服务器三表奖励链完整闭合时才展示，
            // 防止把未接业务效果的道具误做成单纯扣数量。
            bool canUse = (definition.type == 15 || definition.type == 16 || definition.type == 17 ||
                           definition.type == 19 || definition.type == 23) &&
                          definition.useRewardOptions != null && definition.useRewardOptions.Length > 0;
            var actions = new System.Collections.Generic.List<ProjectXRoleItemAction>();
            var labels = new System.Collections.Generic.List<string>();
            if (isEquipment)
            {
                actions.Add(ProjectXRoleItemAction.EquipOrUnequip);
                labels.Add(equipped ? originalText.equipPutOff : originalText.equipPutOn);
            }
            else
            {
                if (canUse) { actions.Add(ProjectXRoleItemAction.Use); labels.Add(originalText.itemUse); }
                else if (definition.compoundTargetId > 0)
                { actions.Add(ProjectXRoleItemAction.Synthesis); labels.Add(originalText.itemSynthesis); }
                if (definition.sell > 0) { actions.Add(ProjectXRoleItemAction.Sale); labels.Add(originalText.itemSale); }
                if (definition.resolveTargetId > 0)
                { actions.Add(ProjectXRoleItemAction.Resolve); labels.Add(originalText.itemResolve); }
                else { actions.Add(ProjectXRoleItemAction.Discard); labels.Add(originalText.itemDiscard); }
                if (!string.IsNullOrWhiteSpace(definition.structuredSource))
                { actions.Add(ProjectXRoleItemAction.Source); labels.Add(originalText.itemFrom); }
            }
            SetActions(actions.ToArray(), labels.ToArray());
        }

        public ProjectXRoleItemAction CurrentAction => visibleActions.Length > 0 ? visibleActions[0] : ProjectXRoleItemAction.None;

        public void ShowSource()
        {
            if (displayedDefinition == null) return;
            itemDescription.text = string.IsNullOrWhiteSpace(displayedDefinition.origin)
                ? displayedDefinition.structuredSource
                : displayedDefinition.origin + "\n" + displayedDefinition.structuredSource;
            for (int index = 0; index < actionButtons.Length; index++) actionButtons[index].gameObject.SetActive(false);
            GetComponent<ProjectXRoleItemSourceController>()?.Show(displayedDefinition.structuredSource);
        }

        private void SetActions(ProjectXRoleItemAction[] actions, string[] labels)
        {
            if (actionButtons == null || actionTexts == null || actionButtons.Length != actionTexts.Length)
                throw new InvalidOperationException("Role ItemInfo action button/text arrays differ.");
            if (actions.Length > actionButtons.Length)
                throw new InvalidOperationException("Role ItemInfo action button capacity is insufficient.");
            for (int index = 0; index < actionButtons.Length; index++)
            {
                bool active = index < actions.Length;
                visibleActions[index] = active ? actions[index] : ProjectXRoleItemAction.None;
                actionButtons[index].gameObject.SetActive(active);
                if (active) actionTexts[index].text = labels[index];
            }
        }

        public void Close()
        {
            GetComponent<ProjectXRoleItemSourceController>()?.Hide();
            DisplayedItemId = 0;
            displayedDefinition = null;
            for (int index = 0; index < visibleActions.Length; index++) visibleActions[index] = ProjectXRoleItemAction.None;
            if (popup != null) popup.SetActive(false);
        }

        private static Color QualityColor(int quality)
        {
            Color32[] colors =
            {
                new Color32(255,255,255,255), new Color32(255,255,255,255),
                new Color32(0,255,0,255), new Color32(0,128,255,255),
                new Color32(128,0,128,255), new Color32(255,180,0,255),
                new Color32(255,255,0,255), new Color32(255,124,153,255),
                new Color32(255,0,0,255),
            };
            return colors[Mathf.Clamp(quality, 1, 8)];
        }
    }
}
