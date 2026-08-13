using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXOriginalRoleUiController : MonoBehaviour
    {
        [SerializeField] private GameObject firstClassFrame;
        [SerializeField] private GameObject rolePage;
        [SerializeField] private GameObject bagPage;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] tabButtons;
        [SerializeField] private Text title;
        [SerializeField] private CocosModelAniPlayer roleModel;
        [SerializeField] private CocosMainCharacterData character;
        [SerializeField] private int selectedTab = 1;

        public int SelectedTab => selectedTab;
        public bool IsRoleUiOpen => firstClassFrame != null && firstClassFrame.activeSelf;

        public void Configure(GameObject frame, GameObject role, GameObject bag, Button close, Button[] tabs,
            Text titleText, CocosModelAniPlayer model, CocosMainCharacterData profile)
        {
            firstClassFrame = frame;
            rolePage = role;
            bagPage = bag;
            closeButton = close;
            tabButtons = tabs;
            title = titleText;
            roleModel = model;
            character = profile;
            Bind();
            SelectTab(1);
        }

        private void Awake()
        {
            Bind();
            if (character != null && roleModel != null)
                roleModel.Configure(character.professional, character.mountId, character.wingId,
                    character.artifactId, CocosModelFace.Down, false, character.weaponEffectId);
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
                tabButtons[i].onClick.RemoveListener(() => SelectTab(index));
                tabButtons[i].onClick.AddListener(() => SelectTab(index));
            }
        }

        public void Open()
        {
            firstClassFrame.SetActive(true);
            SelectTab(1);
        }

        public void Close() => firstClassFrame.SetActive(false);

        public void SelectTab(int index)
        {
            if (firstClassFrame == null || index < 1 || index > 5) return;
            selectedTab = index;
            rolePage.SetActive(index == 1);
            bagPage.SetActive(index == 2);
            if (title != null) title.text = new[] { "人物", "背包", "合成", "炼化", "分解" }[index - 1];
            for (int i = 0; i < (tabButtons?.Length ?? 0); i++)
            {
                Button button = tabButtons[i];
                bool selected = i == index - 1;
                Transform choose = button.transform.Find("ChooseBg");
                if (choose != null) choose.gameObject.SetActive(selected);
                button.interactable = !selected;
            }
        }

        public static CocosNodeMetadata Find(GameObject root, string path) =>
            root.GetComponentsInChildren<CocosNodeMetadata>(true).Single(value => value.path == path);
    }
}
