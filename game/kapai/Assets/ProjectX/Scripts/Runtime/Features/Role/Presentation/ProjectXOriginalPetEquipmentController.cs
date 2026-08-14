using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXOriginalPetEquipmentController : MonoBehaviour
    {
        [SerializeField] private GameObject window;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] partButtons;
        [SerializeField] private Button[] itemButtons;
        [SerializeField] private Image[] itemIcons;
        [SerializeField] private Text[] itemNames;
        [SerializeField] private GameObject[] itemRows;
        [SerializeField] private Button[] equipSlots;
        [SerializeField] private Image[] equipSlotIcons;
        [SerializeField] private Text bagCount;
        [SerializeField] private Text power;
        [SerializeField] private GameObject detailPopup;
        [SerializeField] private Button detailClose;
        [SerializeField] private Button detailAction;
        [SerializeField] private Text detailActionText;
        [SerializeField] private Text detailName;
        [SerializeField] private Text detailType;
        [SerializeField] private Text detailDescription;
        [SerializeField] private Image detailIcon;
        [SerializeField] private Sprite[] catalogIcons;

        private ProjectXStandalonePetEquipmentService service;
        private ProjectXPetEquipmentState state;
        private int selectedPart = 1;
        private uint selectedUid;

        public bool IsOpen => window != null && window.activeSelf;
        public int SelectedPart => selectedPart;
        public uint SelectedUid => selectedUid;
        public string StatePath => service?.StatePath;

        public void Configure(GameObject targetWindow, Button close, Button[] parts, Button[] items,
            Image[] icons, Text[] names, GameObject[] rows, Button[] slots, Image[] slotIcons,
            Text count, Text powerLabel, GameObject popup, Button popupClose, Button popupAction,
            Text popupActionText, Text popupName, Text popupType, Text popupDescription, Image popupIcon,
            Sprite[] sprites)
        {
            window = targetWindow;
            closeButton = close;
            partButtons = parts;
            itemButtons = items;
            itemIcons = icons;
            itemNames = names;
            itemRows = rows;
            equipSlots = slots;
            equipSlotIcons = slotIcons;
            bagCount = count;
            power = powerLabel;
            detailPopup = popup;
            detailClose = popupClose;
            detailAction = popupAction;
            detailActionText = popupActionText;
            detailName = popupName;
            detailType = popupType;
            detailDescription = popupDescription;
            detailIcon = popupIcon;
            catalogIcons = sprites;
            InitializeRuntime();
        }

        private void Awake() => InitializeRuntime();

        private void InitializeRuntime()
        {
            if (window == null || partButtons == null || itemButtons == null) return;
            if (service == null)
            {
                var data = new ProjectXStandaloneDataService("standalone-dev");
                service = new ProjectXStandalonePetEquipmentService(data);
                state = service.LoadOrCreateEmpty();
            }
            closeButton.onClick.RemoveListener(Close);
            closeButton.onClick.AddListener(Close);
            detailClose.onClick.RemoveListener(CloseDetails);
            detailClose.onClick.AddListener(CloseDetails);
            detailAction.onClick.RemoveListener(PerformDetailAction);
            detailAction.onClick.AddListener(PerformDetailAction);
            for (int i = 0; i < partButtons.Length; i++)
            {
                int part = i + 1;
                partButtons[i].onClick.AddListener(() => SelectPart(part));
            }
            for (int i = 0; i < itemButtons.Length; i++)
            {
                int index = i;
                itemButtons[i].onClick.AddListener(() => SelectVisibleItem(index));
            }
            for (int i = 0; i < equipSlots.Length; i++)
            {
                int part = i + 1;
                equipSlots[i].onClick.AddListener(() => SelectEquippedPart(part));
            }
            detailPopup.SetActive(false);
            Refresh();
        }

        public void Open()
        {
            state = service.LoadOrCreateEmpty();
            window.SetActive(true);
            selectedUid = 0;
            SelectPart(1);
        }

        public void Close()
        {
            detailPopup.SetActive(false);
            window.SetActive(false);
        }

        public void ReloadState()
        {
            state = service.LoadOrCreateEmpty();
            Refresh();
        }

        public void SelectPart(int part)
        {
            selectedPart = Mathf.Clamp(part, 1, 6);
            selectedUid = 0;
            CloseDetails();
            Refresh();
        }

        private ProjectXPetEquipmentItem[] VisibleItems() =>
            (state?.items ?? Array.Empty<ProjectXPetEquipmentItem>())
                .Where(value => value.heroId == 0 && Template(value.templateId).part == selectedPart)
                .OrderBy(value => value.templateId).ThenBy(value => value.uid).Take(itemButtons.Length).ToArray();

        private void SelectVisibleItem(int index)
        {
            ProjectXPetEquipmentItem[] visible = VisibleItems();
            if (index < 0 || index >= visible.Length) return;
            selectedUid = visible[index].uid;
            ShowDetails();
            RefreshSelection();
        }

        private void SelectEquippedPart(int part)
        {
            ProjectXPetEquipmentItem item = (state?.items ?? Array.Empty<ProjectXPetEquipmentItem>())
                .FirstOrDefault(value => value.heroId == service.Catalog.acceptance_hero_id && value.equippedPart == part);
            if (item == null) return;
            selectedUid = item.uid;
            ShowDetails();
            RefreshSelection();
        }

        private void PerformDetailAction()
        {
            if (selectedUid == 0) return;
            ProjectXPetEquipmentItem item = state.items.Single(value => value.uid == selectedUid);
            state = item.heroId == 0
                ? service.Equip(selectedUid, service.Catalog.acceptance_hero_id)
                : service.Unequip(selectedUid);
            Refresh();
            ShowDetails();
        }

        private void ShowDetails()
        {
            ProjectXPetEquipmentItem item = state.items.FirstOrDefault(value => value.uid == selectedUid);
            if (item == null) { CloseDetails(); return; }
            ProjectXPetEquipmentTemplate template = Template(item.templateId);
            detailPopup.SetActive(true);
            detailName.text = template.name;
            detailType.text = PartName(template.part) + "  ·  " + (item.heroId == 0 ? "背包装备" : "已装备");
            detailDescription.text = $"套装 {template.suit}\n品质 {template.quality}\n星级 {item.star}\n强化等级 {item.stoneLevel}\nUID {item.uid}";
            detailIcon.sprite = Icon(template.id);
            detailIcon.enabled = detailIcon.sprite != null;
            detailActionText.text = item.heroId == 0 ? "穿戴" : "卸下";
        }

        private void CloseDetails() => detailPopup.SetActive(false);

        private void Refresh()
        {
            if (state == null) return;
            ProjectXPetEquipmentItem[] visible = VisibleItems();
            for (int i = 0; i < itemButtons.Length; i++)
            {
                bool active = i < visible.Length;
                itemButtons[i].gameObject.SetActive(active);
                if (!active) continue;
                ProjectXPetEquipmentItem item = visible[i];
                ProjectXPetEquipmentTemplate template = Template(item.templateId);
                itemNames[i].text = template.name;
                itemIcons[i].sprite = Icon(template.id);
                itemIcons[i].enabled = itemIcons[i].sprite != null;
            }
            for (int row = 0; row < itemRows.Length; row++)
                itemRows[row].SetActive(row * 2 < visible.Length);
            for (int part = 1; part <= equipSlots.Length; part++)
            {
                ProjectXPetEquipmentItem item = state.items.FirstOrDefault(value =>
                    value.heroId == service.Catalog.acceptance_hero_id && value.equippedPart == part);
                equipSlotIcons[part - 1].sprite = item == null ? null : Icon(item.templateId);
                equipSlotIcons[part - 1].enabled = item != null && equipSlotIcons[part - 1].sprite != null;
            }
            for (int i = 0; i < partButtons.Length; i++)
            {
                Transform choose = partButtons[i].transform.Find("Choose");
                if (choose != null) choose.gameObject.SetActive(i == selectedPart - 1);
            }
            bagCount.text = state.items.Count(value => value.heroId == 0) + "/1000";
            power.text = "0";
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            ProjectXPetEquipmentItem[] visible = VisibleItems();
            for (int i = 0; i < itemButtons.Length; i++)
            {
                Transform choose = itemButtons[i].transform.Find("Choose");
                if (choose != null) choose.gameObject.SetActive(i < visible.Length && visible[i].uid == selectedUid);
            }
        }

        private ProjectXPetEquipmentTemplate Template(int id) => service.Catalog.equipment.Single(value => value.id == id);
        private Sprite Icon(int templateId)
        {
            int index = Array.FindIndex(service.Catalog.equipment, value => value.id == templateId);
            return index >= 0 && index < (catalogIcons?.Length ?? 0) ? catalogIcons[index] : null;
        }
        private static string PartName(int part) => new[] { "", "武器", "护肩", "衣服", "护腕", "戒指", "鞋子" }[Mathf.Clamp(part, 1, 6)];
    }
}
