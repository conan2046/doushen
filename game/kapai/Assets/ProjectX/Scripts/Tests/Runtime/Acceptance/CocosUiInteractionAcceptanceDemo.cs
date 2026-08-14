using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUiInteractionAcceptanceDemo : MonoBehaviour
    {
        [Serializable] private sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public bool pressedSpriteState;
            public bool disabledSpriteState;
            public bool toggleStateAndCallback;
            public bool localVisibilityToggle;
            public bool rectMaskAndContentMotion;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public Button stateButton;
        public Image stateButtonImage;
        public Toggle toggle;
        public Button visibilityButton;
        public GameObject visibilityPanel;
        public RectMask2D mask;
        public RectTransform maskContent;
        public Text status;

        private IEnumerator Start()
        {
            RuntimeReport report = new RuntimeReport { generatedAtUtc = DateTime.UtcNow.ToString("o") };
            yield return null;
            SpriteState sprites = stateButton.spriteState;
            PointerEventData pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(stateButton.gameObject, pointer, ExecuteEvents.pointerDownHandler);
            yield return null;
            report.pressedSpriteState = sprites.pressedSprite != null && stateButtonImage.overrideSprite == sprites.pressedSprite;
            ExecuteEvents.Execute(stateButton.gameObject, pointer, ExecuteEvents.pointerUpHandler);
            stateButton.interactable = false;
            yield return null;
            report.disabledSpriteState = sprites.disabledSprite != null && stateButtonImage.overrideSprite == sprites.disabledSprite;

            int toggleCallbacks = 0;
            toggle.onValueChanged.AddListener(_ => toggleCallbacks++);
            bool originalToggle = toggle.isOn;
            toggle.isOn = !originalToggle;
            yield return null;
            report.toggleStateAndCallback = toggle.isOn != originalToggle && toggleCallbacks == 1;

            bool originalVisible = visibilityPanel.activeSelf;
            visibilityButton.onClick.AddListener(() => visibilityPanel.SetActive(!visibilityPanel.activeSelf));
            visibilityButton.onClick.Invoke();
            bool changed = visibilityPanel.activeSelf != originalVisible;
            visibilityButton.onClick.Invoke();
            report.localVisibilityToggle = changed && visibilityPanel.activeSelf == originalVisible;

            Vector2 before = maskContent.anchoredPosition;
            maskContent.anchoredPosition += new Vector2(-180f, 0f);
            yield return null;
            RectTransform maskRect = mask.GetComponent<RectTransform>();
            report.rectMaskAndContentMotion = mask != null && maskContent.anchoredPosition != before && maskContent.rect.width > maskRect.rect.width;

            if (!report.pressedSpriteState) report.errors.Add("Pressed SpriteSwap state failed.");
            if (!report.disabledSpriteState) report.errors.Add("Disabled SpriteSwap state failed.");
            if (!report.toggleStateAndCallback) report.errors.Add("Toggle local state/callback failed.");
            if (!report.localVisibilityToggle) report.errors.Add("Local visibility toggle failed.");
            if (!report.rectMaskAndContentMotion) report.errors.Add("RectMask2D/content motion gate failed.");
            status.text = report.errors.Count == 0 ? "PASS  |  pressed + disabled  |  toggle callback  |  local visibility  |  mask + content motion" : "FAIL  |  " + string.Join(" | ", report.errors);
            string outputRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Interactions"));
            Directory.CreateDirectory(outputRoot);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_ui_interaction_runtime_report.json"), JsonUtility.ToJson(report, true));
            if (report.errors.Count == 0) Debug.Log("Cocos UI interaction acceptance passed: button pressed/disabled, toggle callback, local visibility, RectMask2D/content motion, errors=0, warnings=0.");
            else Debug.LogError("Cocos UI interaction acceptance failed: " + string.Join(" | ", report.errors));
        }
    }
}
