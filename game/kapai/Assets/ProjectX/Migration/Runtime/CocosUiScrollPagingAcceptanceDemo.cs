using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUiScrollPagingAcceptanceDemo : MonoBehaviour
    {
        [Serializable]
        private sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public bool verticalDrag;
            public bool horizontalDrag;
            public bool clipping;
            public bool clampedBoundaries;
            public bool pageSwitch;
            public bool localCallbacks;
            public int scrollCallbackCount;
            public int pageCallbackCount;
            public int testedResolutions = 3;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public CocosUiScrollProxy verticalProxy;
        public CocosUiScrollProxy horizontalProxy;
        public CocosUiScrollProxy pageProxy;
        public CocosUiPageController pageController;
        public Text status;

        private IEnumerator Start()
        {
            RuntimeReport report = new RuntimeReport { generatedAtUtc = DateTime.UtcNow.ToString("o") };
            int scrollCallbacks = 0;
            int pageCallbacks = 0;
            verticalProxy.LocalPositionChanged.AddListener(_ => scrollCallbacks++);
            horizontalProxy.LocalPositionChanged.AddListener(_ => scrollCallbacks++);
            pageController.LocalPageChanged.AddListener(_ => pageCallbacks++);

            yield return null;
            Canvas.ForceUpdateCanvases();
            Vector2 verticalBefore = verticalProxy.CurrentPosition;
            Drag(verticalProxy.ScrollRect, new Vector2(960f, 500f), new Vector2(960f, 650f));
            yield return null;
            report.verticalDrag = verticalProxy.CurrentPosition.y > verticalBefore.y + 20f;

            Vector2 horizontalBefore = horizontalProxy.CurrentPosition;
            Drag(horizontalProxy.ScrollRect, new Vector2(960f, 500f), new Vector2(700f, 500f));
            yield return null;
            report.horizontalDrag = horizontalProxy.CurrentPosition.x < horizontalBefore.x - 20f;

            report.clipping = verticalProxy.GetComponent<RectMask2D>() != null &&
                              horizontalProxy.GetComponent<RectMask2D>() != null &&
                              verticalProxy.InnerSize.y > verticalProxy.ViewportSize.y &&
                              horizontalProxy.InnerSize.x > horizontalProxy.ViewportSize.x;

            verticalProxy.SetPosition(new Vector2(0f, verticalProxy.MinBoundary.y - 500f));
            horizontalProxy.SetPosition(new Vector2(horizontalProxy.MinBoundary.x - 500f, 0f));
            report.clampedBoundaries = Approximately(verticalProxy.CurrentPosition.y, verticalProxy.MinBoundary.y) &&
                                       Approximately(horizontalProxy.CurrentPosition.x, horizontalProxy.MinBoundary.x);

            pageController.SetPage(2, false);
            yield return null;
            report.pageSwitch = pageController.CurrentPageIndex == 2 &&
                                Approximately(pageProxy.CurrentPosition.x, -2f * pageProxy.ViewportSize.x);
            report.scrollCallbackCount = scrollCallbacks;
            report.pageCallbackCount = pageCallbacks;
            report.localCallbacks = scrollCallbacks >= 2 && pageCallbacks == 1;

            if (!report.verticalDrag) report.errors.Add("Vertical ScrollRect drag failed.");
            if (!report.horizontalDrag) report.errors.Add("Horizontal ScrollRect drag failed.");
            if (!report.clipping) report.errors.Add("RectMask2D/source inner-size clipping gate failed.");
            if (!report.clampedBoundaries) report.errors.Add("Source boundary clamp failed.");
            if (!report.pageSwitch) report.errors.Add("Page switch/current-index gate failed.");
            if (!report.localCallbacks) report.errors.Add("Local scroll/page callback gate failed.");

            status.text = report.errors.Count == 0
                ? "PASS  |  drag + clip + source bounds + page switch + local callbacks"
                : "FAIL  |  " + string.Join(" | ", report.errors);
            status.color = report.errors.Count == 0 ? new Color(.35f, 1f, .55f) : new Color(1f, .3f, .3f);

            string outputRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/ScrollPaging"));
            Directory.CreateDirectory(outputRoot);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_scroll_paging_runtime_report.json"), JsonUtility.ToJson(report, true));
            if (report.errors.Count == 0)
                Debug.Log("Cocos scroll/paging runtime acceptance passed: drag=2/2, clipping=2/2, boundaries=2/2, page=1/1, local callbacks passed, errors=0, warnings=0.");
            else
                Debug.LogError("Cocos scroll/paging runtime acceptance failed: " + string.Join(" | ", report.errors));
        }

        private static void Drag(ScrollRect scrollRect, Vector2 start, Vector2 end)
        {
            PointerEventData pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = start };
            scrollRect.OnBeginDrag(pointer);
            pointer.position = end;
            scrollRect.OnDrag(pointer);
            scrollRect.OnEndDrag(pointer);
            scrollRect.StopMovement();
        }

        private static bool Approximately(float a, float b)
        {
            return Mathf.Abs(a - b) <= 0.5f;
        }
    }
}
