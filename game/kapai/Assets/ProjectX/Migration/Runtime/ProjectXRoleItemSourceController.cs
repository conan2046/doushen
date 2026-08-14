using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// ItemInfo 来源面板独立控制器。按原 LDataConstMgr 的“模块ID[-参数];”格式解析来源，
    /// 克隆原 SystemBtn 生成图标按钮；具体页面跳转由 RoleWindow 编排器决定。
    /// </summary>
    public sealed class ProjectXRoleItemSourceController : MonoBehaviour
    {
        [SerializeField] private GameObject sourcePanel;
        [SerializeField] private RectTransform sourceList;
        [SerializeField] private Button sourceButtonTemplate;
        [SerializeField] private int[] sourceIconIds;
        [SerializeField] private Sprite[] sourceIconSprites;
        [SerializeField] private int[] navigableSourceIds;

        private readonly List<GameObject> runtimeButtons = new List<GameObject>();

        public event Action<int, int> SourceRequested;
        public bool IsOpen => sourcePanel != null && sourcePanel.activeSelf;

        public void Configure(GameObject panel, RectTransform list, Button template,
            int[] iconIds, Sprite[] iconSprites, int[] navigableIds)
        {
            sourcePanel = panel;
            sourceList = list;
            sourceButtonTemplate = template;
            sourceIconIds = iconIds;
            sourceIconSprites = iconSprites;
            navigableSourceIds = navigableIds;
            Hide();
        }

        public void Show(string structuredSource)
        {
            ClearRuntimeButtons();
            ProjectXRoleItemSourceEntry[] entries = Parse(structuredSource);
            if (entries.Length == 0) return;
            sourcePanel.SetActive(true);
            sourceList.gameObject.SetActive(true);
            for (int index = 0; index < entries.Length; index++)
            {
                ProjectXRoleItemSourceEntry captured = entries[index];
                Button button = Instantiate(sourceButtonTemplate, sourceList, false);
                button.name = "RoleItemSource_" + captured.id;
                button.gameObject.SetActive(true);
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => SourceRequested?.Invoke(captured.id, captured.value));
                Sprite sprite = SpriteFor(captured.id);
                Image image = button.targetGraphic as Image ?? button.GetComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                // 外部玩法尚未迁移时仍展示原来源图标，但保持不可点击，避免“点了没反应”的假跳转。
                button.interactable = sprite != null && Array.IndexOf(navigableSourceIds, captured.id) >= 0;
                runtimeButtons.Add(button.gameObject);
            }
        }

        public void Hide()
        {
            ClearRuntimeButtons();
            if (sourcePanel != null) sourcePanel.SetActive(false);
        }

        private Sprite SpriteFor(int id)
        {
            if (sourceIconIds == null || sourceIconSprites == null) return null;
            int length = Mathf.Min(sourceIconIds.Length, sourceIconSprites.Length);
            for (int index = 0; index < length; index++)
                if (sourceIconIds[index] == id) return sourceIconSprites[index];
            return null;
        }

        private void ClearRuntimeButtons()
        {
            foreach (GameObject button in runtimeButtons)
                if (button != null) Destroy(button);
            runtimeButtons.Clear();
        }

        private static ProjectXRoleItemSourceEntry[] Parse(string source)
        {
            if (string.IsNullOrWhiteSpace(source)) return Array.Empty<ProjectXRoleItemSourceEntry>();
            var result = new List<ProjectXRoleItemSourceEntry>();
            foreach (string token in source.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] fields = token.Split('-');
                if (!int.TryParse(fields[0], out int id) || id <= 0) continue;
                int value = fields.Length > 1 && int.TryParse(fields[1], out int parsed) ? parsed : 0;
                result.Add(new ProjectXRoleItemSourceEntry { id = id, value = value });
            }
            return result.ToArray();
        }
    }

    [Serializable]
    public sealed class ProjectXRoleItemSourceEntry
    {
        public int id;
        public int value;
    }
}
