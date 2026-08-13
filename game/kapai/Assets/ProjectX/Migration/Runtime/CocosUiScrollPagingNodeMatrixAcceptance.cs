using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosUiScrollPagingNodeMatrixCase
    {
        public GameObject prefab;
        public string prefabPath;
        public string source;
        public string nodePath;
        public string className;
        public int direction;
        public Vector2 viewportSize;
        public Vector2 innerSize;
        public Vector2 initialPosition;
        public Vector2 minBoundary;
        public Vector2 maxBoundary;
        public bool touchEnabled;
        public bool bounceEnabled;
        public bool inertiaEnabled;
        public bool clippingEnabled;
        public int itemCount;
        public int currentPageIndex;
    }

    public sealed class CocosUiScrollPagingNodeMatrixAcceptance : MonoBehaviour
    {
        [Serializable]
        private sealed class NodeResult
        {
            public string prefabPath;
            public string source;
            public string nodePath;
            public string className;
            public int direction;
            public bool found;
            public bool binding;
            public bool initialPosition;
            public bool directionConfig;
            public bool sizeConfig;
            public bool touchConfig;
            public bool clippingConfig;
            public bool bounceConfig;
            public bool inertiaConfig;
            public bool boundaryBehavior;
            public bool disabledAxisInvariant;
            public bool dragBehavior;
            public bool dragTested;
            public bool localCallback;
            public bool hierarchyStable;
            public bool siblingOrderStable;
            public bool coordinatesRestored;
            public bool pageState;
            public bool pageBoundary;
            public bool pageSwitchSourceAvailable;
            public List<string> errors = new List<string>();
        }

        [Serializable]
        private sealed class ScreenshotEvidence
        {
            public string path;
            public int width;
            public int height;
            public string sha256;
        }

        [Serializable]
        private sealed class MatrixReport
        {
            public string generatedAtUtc;
            public int expectedNodes;
            public int testedNodes;
            public int passedNodes;
            public int failedNodes;
            public int listViews;
            public int scrollViews;
            public int pageViews;
            public int vertical;
            public int horizontal;
            public int both;
            public int touchEnabled;
            public int touchDisabled;
            public int clippingEnabled;
            public int clippingDisabled;
            public int bounceEnabled;
            public int bounceDisabled;
            public int inertiaEnabled;
            public int dragTested;
            public int dragPassed;
            public int pageStatePassed;
            public int sourceSwitchablePageViews;
            public int dynamicPageViewsFrozen;
            public int hierarchyStable;
            public int siblingOrderStable;
            public int coordinatesRestored;
            public int localCallbacksPassed;
            public List<NodeResult> nodes = new List<NodeResult>();
            public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> failureScreenshots = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public List<CocosUiScrollPagingNodeMatrixCase> cases = new List<CocosUiScrollPagingNodeMatrixCase>();
        public Transform instanceHost;
        public Text status;
        public Text details;
        public Camera captureCamera;
        public int expectedNodeCount = 229;
        public string outputSubdirectory = "ScrollPagingNodeMatrix";
        public string runtimeReportFileName = "cocos_scroll_paging_node_matrix_runtime_report.json";
        public string screenshotPrefix = "CocosUiScrollPagingNodeMatrix";

        private MatrixReport report;

        private IEnumerator Start()
        {
            report = new MatrixReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                expectedNodes = expectedNodeCount
            };
            PopulateSummaryCounts();
            for (int i = 0; i < cases.Count; i++)
            {
                status.text = "RUNNING REAL PREFAB NODE MATRIX  " + (i + 1) + " / " + cases.Count;
                details.text = cases[i].source + "\n" + cases[i].nodePath;
                yield return TestCase(cases[i], i);
            }

            report.testedNodes = report.nodes.Count;
            report.passedNodes = report.nodes.Count(node => node.errors.Count == 0);
            report.failedNodes = report.nodes.Count - report.passedNodes;
            if (report.expectedNodes != cases.Count)
                report.errors.Add("Serialized matrix case count changed: " + cases.Count + ".");
            if (report.testedNodes != report.expectedNodes)
                report.errors.Add("Runtime tested node count mismatch: " + report.testedNodes + ".");
            if (report.failedNodes != 0)
                report.errors.Add("Failed real nodes: " + report.failedNodes + ".");

            status.text = report.errors.Count == 0
                ? "PASS  " + report.passedNodes + " / " + report.expectedNodes + " REAL SCROLL + PAGE NODES"
                : "FAIL  " + report.passedNodes + " / " + report.expectedNodes;
            status.color = report.errors.Count == 0 ? new Color(.3f, 1f, .55f) : new Color(1f, .25f, .25f);
            details.text = "direction " + report.vertical + "V / " + report.horizontal + "H / " + report.both + "B   |   clip " +
                           report.clippingEnabled + " on / " + report.clippingDisabled + " off\n" +
                           "drag " + report.dragPassed + "/" + report.dragTested + "   |   hierarchy/order/coords " +
                           report.hierarchyStable + "/" + report.siblingOrderStable + "/" + report.coordinatesRestored +
                           "\nPageView state " + report.pageStatePassed + "/" + report.pageViews +
                           ", dynamic add-page frozen=" + report.dynamicPageViewsFrozen;
            yield return null;
            CaptureSummaryScreenshots();
            WriteReport();
            if (report.errors.Count == 0)
                Debug.Log("Cocos UI scroll/paging real-node matrix passed: nodes=" + report.passedNodes + "/" + report.expectedNodes +
                          ", hierarchy/order/coordinates=" + report.hierarchyStable + "/" + report.siblingOrderStable + "/" +
                          report.coordinatesRestored + ", errors=0, warnings=0.");
            else
                Debug.LogError("Cocos UI scroll/paging real-node matrix failed: " + string.Join(" | ", report.errors));
        }

        private IEnumerator TestCase(CocosUiScrollPagingNodeMatrixCase test, int index)
        {
            NodeResult result = new NodeResult
            {
                prefabPath = test.prefabPath,
                source = test.source,
                nodePath = test.nodePath,
                className = test.className,
                direction = test.direction,
                pageSwitchSourceAvailable = test.className == "ccui.PageView" && test.itemCount > 1
            };
            report.nodes.Add(result);
            if (test.prefab == null)
            {
                Fail(result, "Prefab reference missing.");
                yield break;
            }

            GameObject instance = Instantiate(test.prefab, instanceHost, false);
            instance.name = "MatrixCase_" + index;
            instance.SetActive(true);
            CocosNodeMetadata metadata = instance.GetComponentsInChildren<CocosNodeMetadata>(true)
                .FirstOrDefault(item => string.Equals(item.path, test.nodePath, StringComparison.Ordinal));
            result.found = metadata != null;
            if (!result.found)
            {
                Fail(result, "CocosNodeMetadata path not found.");
                CaptureFailure(instance, index, test);
                Destroy(instance);
                yield return null;
                yield break;
            }

            ActivateChain(metadata.transform, instance.transform);
            yield return null;
            Canvas.ForceUpdateCanvases();

            CocosUiScrollProxy proxy = metadata.GetComponent<CocosUiScrollProxy>();
            ScrollRect scroll = metadata.GetComponent<ScrollRect>();
            RectMask2D mask = metadata.GetComponent<RectMask2D>();
            Image image = metadata.GetComponent<Image>();
            result.binding = proxy != null && scroll != null && proxy.ContentDriver != null;
            if (!result.binding)
            {
                Fail(result, "Scroll binding components missing.");
                CaptureFailure(instance, index, test);
                Destroy(instance);
                yield return null;
                yield break;
            }

            Dictionary<string, string> hierarchyBefore = SnapshotHierarchy(instance);
            Dictionary<string, int> orderBefore = SnapshotSiblingOrder(instance);
            Dictionary<string, Vector2> coordinatesBefore = SnapshotCoordinates(instance);
            result.initialPosition = Near(proxy.CurrentPosition, test.initialPosition);
            result.directionConfig = scroll.horizontal == (test.direction == 2 || test.direction == 3) &&
                                     scroll.vertical == (test.direction == 1 || test.direction == 3) &&
                                     proxy.Direction == test.direction;
            result.sizeConfig = Near(proxy.ViewportSize, test.viewportSize) && Near(proxy.InnerSize, test.innerSize) &&
                                Near(proxy.ContentDriver.sizeDelta, test.innerSize);
            result.touchConfig = image != null && image.raycastTarget == test.touchEnabled;
            result.clippingConfig = mask != null && mask.enabled == test.clippingEnabled;
            result.bounceConfig = scroll.movementType == (test.bounceEnabled ? ScrollRect.MovementType.Elastic : ScrollRect.MovementType.Clamped);
            result.inertiaConfig = scroll.inertia == test.inertiaEnabled;
            Check(result, result.initialPosition, "Initial inner-container position mismatch.");
            Check(result, result.directionConfig, "Direction configuration mismatch.");
            Check(result, result.sizeConfig, "Viewport/inner size mismatch.");
            Check(result, result.touchConfig, "Touch/raycast configuration mismatch.");
            Check(result, result.clippingConfig, "Clipping enabled state mismatch.");
            Check(result, result.bounceConfig, "Bounce/MovementType mismatch.");
            Check(result, result.inertiaConfig, "Inertia configuration mismatch.");

            int callbacks = 0;
            proxy.LocalPositionChanged.AddListener(_ => callbacks++);
            Vector2 initial = test.initialPosition;
            Vector2 under = new Vector2(test.minBoundary.x - 123f, test.minBoundary.y - 123f);
            Vector2 over = new Vector2(test.maxBoundary.x + 123f, test.maxBoundary.y + 123f);
            proxy.SetPosition(under, true);
            Vector2 underActual = proxy.CurrentPosition;
            proxy.SetPosition(over, true);
            Vector2 overActual = proxy.CurrentPosition;
            result.boundaryBehavior = BoundaryMatches(test, underActual, overActual);
            result.disabledAxisInvariant = DisabledAxesMatch(test, underActual) && DisabledAxesMatch(test, overActual);
            Check(result, result.boundaryBehavior, "Source boundary/bounce behavior mismatch.");
            Check(result, result.disabledAxisInvariant, "Disabled axis moved.");

            proxy.SetPosition(initial, false);
            yield return null;
            Vector2 dragBefore = proxy.CurrentPosition;
            bool expectsMotion = test.touchEnabled && (HasEnabledRange(test) || test.bounceEnabled);
            result.dragTested = test.touchEnabled;
            if (test.touchEnabled)
            {
                Drag(scroll, metadata.GetComponent<RectTransform>(), EnabledDelta(test, 90f));
                yield return null;
                scroll.StopMovement();
                bool moved = !Near(proxy.CurrentPosition, dragBefore);
                if (!moved && expectsMotion)
                {
                    proxy.SetPosition(initial, false);
                    Drag(scroll, metadata.GetComponent<RectTransform>(), EnabledDelta(test, -90f));
                    yield return null;
                    scroll.StopMovement();
                    moved = !Near(proxy.CurrentPosition, dragBefore);
                }
                result.dragBehavior = expectsMotion ? moved : !moved;
            }
            else
            {
                result.dragBehavior = image != null && !image.raycastTarget;
            }
            Check(result, result.dragBehavior, "Real ScrollRect drag/touch-disabled behavior mismatch.");

            result.localCallback = callbacks > 0 || (!test.bounceEnabled && !HasEnabledRange(test));
            Check(result, result.localCallback, "Local position callback did not match movable state.");

            if (test.className == "ccui.PageView")
            {
                CocosUiPageController page = metadata.GetComponent<CocosUiPageController>();
                int expectedIndex = test.itemCount == 0 ? -1 : Mathf.Clamp(test.currentPageIndex, 0, test.itemCount - 1);
                result.pageState = page != null && page.PageCount == test.itemCount && page.CurrentPageIndex == expectedIndex;
                if (page != null)
                    page.SetPage(test.itemCount + 3, false);
                result.pageBoundary = page != null && page.CurrentPageIndex == expectedIndex;
                Check(result, result.pageState, "PageView current page/count mismatch.");
                Check(result, result.pageBoundary, "PageView source page boundary mismatch.");
                if (result.pageState && result.pageBoundary)
                    report.pageStatePassed++;
            }
            else
            {
                result.pageState = true;
                result.pageBoundary = true;
            }

            proxy.SetPosition(initial, false);
            yield return null;
            Canvas.ForceUpdateCanvases();
            result.hierarchyStable = DictionariesEqual(hierarchyBefore, SnapshotHierarchy(instance));
            result.siblingOrderStable = DictionariesEqual(orderBefore, SnapshotSiblingOrder(instance));
            result.coordinatesRestored = CoordinatesEqual(coordinatesBefore, SnapshotCoordinates(instance));
            Check(result, result.hierarchyStable, "Metadata hierarchy drift detected.");
            Check(result, result.siblingOrderStable, "Metadata sibling order drift detected.");
            Check(result, result.coordinatesRestored, "Metadata coordinates did not restore.");

            if (result.dragTested)
            {
                report.dragTested++;
                if (result.dragBehavior) report.dragPassed++;
            }
            if (result.localCallback) report.localCallbacksPassed++;
            if (result.hierarchyStable) report.hierarchyStable++;
            if (result.siblingOrderStable) report.siblingOrderStable++;
            if (result.coordinatesRestored) report.coordinatesRestored++;
            if (result.errors.Count > 0)
                CaptureFailure(instance, index, test);
            Destroy(instance);
            yield return null;
        }

        private void PopulateSummaryCounts()
        {
            report.listViews = cases.Count(item => item.className == "ccui.ListView");
            report.scrollViews = cases.Count(item => item.className == "ccui.ScrollView");
            report.pageViews = cases.Count(item => item.className == "ccui.PageView");
            report.vertical = cases.Count(item => item.direction == 1);
            report.horizontal = cases.Count(item => item.direction == 2);
            report.both = cases.Count(item => item.direction == 3);
            report.touchEnabled = cases.Count(item => item.touchEnabled);
            report.touchDisabled = cases.Count - report.touchEnabled;
            report.clippingEnabled = cases.Count(item => item.clippingEnabled);
            report.clippingDisabled = cases.Count - report.clippingEnabled;
            report.bounceEnabled = cases.Count(item => item.bounceEnabled);
            report.bounceDisabled = cases.Count - report.bounceEnabled;
            report.inertiaEnabled = cases.Count(item => item.inertiaEnabled);
            report.sourceSwitchablePageViews = cases.Count(item => item.className == "ccui.PageView" && item.itemCount > 1);
            report.dynamicPageViewsFrozen = cases.Count(item => item.className == "ccui.PageView" && item.itemCount <= 1);
        }

        private void CaptureSummaryScreenshots()
        {
            int[,] sizes = { { 1280, 720 }, { 1920, 1080 }, { 2560, 1440 } };
            string root = OutputRoot();
            string dir = Path.Combine(root, "Screenshots");
            Directory.CreateDirectory(dir);
            for (int i = 0; i < sizes.GetLength(0); i++)
            {
                int width = sizes[i, 0];
                int height = sizes[i, 1];
                string path = Path.Combine(dir, screenshotPrefix + "_" + width + "x" + height + ".png");
                Capture(path, width, height);
                report.screenshots.Add(new ScreenshotEvidence
                {
                    path = RelativeToWorkspace(path), width = width, height = height, sha256 = Sha256(path)
                });
            }
        }

        private void CaptureFailure(GameObject instance, int index, CocosUiScrollPagingNodeMatrixCase test)
        {
            Canvas.ForceUpdateCanvases();
            string dir = Path.Combine(OutputRoot(), "FailureScreenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, index.ToString("D3") + "_" + Sanitize(test.source) + ".png");
            Capture(path, 1920, 1080);
            report.failureScreenshots.Add(RelativeToWorkspace(path));
        }

        private void Capture(string path, int width, int height)
        {
            RenderTexture oldTarget = captureCamera.targetTexture;
            RenderTexture oldActive = RenderTexture.active;
            RenderTexture target = new RenderTexture(width, height, 24);
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                captureCamera.targetTexture = target;
                captureCamera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
            }
            finally
            {
                captureCamera.targetTexture = oldTarget;
                RenderTexture.active = oldActive;
                Destroy(texture);
                target.Release();
                Destroy(target);
            }
        }

        private void WriteReport()
        {
            string root = OutputRoot();
            Directory.CreateDirectory(root);
            File.WriteAllText(Path.Combine(root, runtimeReportFileName),
                JsonConvert.SerializeObject(report, Formatting.Indented));
        }

        private static void Drag(ScrollRect scroll, RectTransform viewport, Vector2 delta)
        {
            Vector2 start = RectTransformUtility.WorldToScreenPoint(null, viewport.TransformPoint(viewport.rect.center));
            PointerEventData pointer = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
                position = start,
                pressPosition = start,
                delta = Vector2.zero
            };
            scroll.OnBeginDrag(pointer);
            pointer.position = start + delta;
            pointer.delta = delta;
            scroll.OnDrag(pointer);
            scroll.OnEndDrag(pointer);
        }

        private static bool BoundaryMatches(CocosUiScrollPagingNodeMatrixCase test, Vector2 under, Vector2 over)
        {
            bool x = !AxisEnabled(test, true) || (test.bounceEnabled
                ? under.x < test.minBoundary.x - .5f && over.x > test.maxBoundary.x + .5f
                : Near(under.x, test.minBoundary.x) && Near(over.x, test.maxBoundary.x));
            bool y = !AxisEnabled(test, false) || (test.bounceEnabled
                ? under.y < test.minBoundary.y - .5f && over.y > test.maxBoundary.y + .5f
                : Near(under.y, test.minBoundary.y) && Near(over.y, test.maxBoundary.y));
            return x && y;
        }

        private static bool DisabledAxesMatch(CocosUiScrollPagingNodeMatrixCase test, Vector2 actual)
        {
            return (AxisEnabled(test, true) || Near(actual.x, test.initialPosition.x)) &&
                   (AxisEnabled(test, false) || Near(actual.y, test.initialPosition.y));
        }

        private static bool HasEnabledRange(CocosUiScrollPagingNodeMatrixCase test)
        {
            return (AxisEnabled(test, true) && Mathf.Abs(test.maxBoundary.x - test.minBoundary.x) > .5f) ||
                   (AxisEnabled(test, false) && Mathf.Abs(test.maxBoundary.y - test.minBoundary.y) > .5f);
        }

        private static bool AxisEnabled(CocosUiScrollPagingNodeMatrixCase test, bool x)
        {
            return x ? test.direction == 2 || test.direction == 3 : test.direction == 1 || test.direction == 3;
        }

        private static Vector2 EnabledDelta(CocosUiScrollPagingNodeMatrixCase test, float amount)
        {
            if (test.direction == 1) return new Vector2(0f, amount);
            if (test.direction == 2) return new Vector2(amount, 0f);
            return new Vector2(amount, amount);
        }

        private static void ActivateChain(Transform node, Transform root)
        {
            for (Transform current = node; current != null; current = current.parent)
            {
                current.gameObject.SetActive(true);
                if (current == root) break;
            }
        }

        private static Dictionary<string, string> SnapshotHierarchy(GameObject root)
        {
            return root.GetComponentsInChildren<CocosNodeMetadata>(true).ToDictionary(
                item => item.path,
                item => item.transform.parent != null && item.transform.parent.GetComponent<CocosNodeMetadata>() != null
                    ? item.transform.parent.GetComponent<CocosNodeMetadata>().path : string.Empty,
                StringComparer.Ordinal);
        }

        private static Dictionary<string, int> SnapshotSiblingOrder(GameObject root)
        {
            return root.GetComponentsInChildren<CocosNodeMetadata>(true).ToDictionary(
                item => item.path, item => MetadataSiblingIndex(item.transform), StringComparer.Ordinal);
        }

        private static int MetadataSiblingIndex(Transform transform)
        {
            int index = 0;
            for (int i = 0; i < transform.GetSiblingIndex(); i++)
                if (transform.parent.GetChild(i).GetComponent<CocosNodeMetadata>() != null) index++;
            return index;
        }

        private static Dictionary<string, Vector2> SnapshotCoordinates(GameObject root)
        {
            return root.GetComponentsInChildren<CocosNodeMetadata>(true).ToDictionary(
                item => item.path,
                item => item.GetComponent<RectTransform>() != null ? item.GetComponent<RectTransform>().anchoredPosition : Vector2.zero,
                StringComparer.Ordinal);
        }

        private static bool DictionariesEqual<T>(Dictionary<string, T> a, Dictionary<string, T> b)
        {
            return a.Count == b.Count && a.All(pair => b.ContainsKey(pair.Key) && EqualityComparer<T>.Default.Equals(pair.Value, b[pair.Key]));
        }

        private static bool CoordinatesEqual(Dictionary<string, Vector2> a, Dictionary<string, Vector2> b)
        {
            return a.Count == b.Count && a.All(pair => b.ContainsKey(pair.Key) && Near(pair.Value, b[pair.Key]));
        }

        private static void Check(NodeResult result, bool passed, string message)
        {
            if (!passed) Fail(result, message);
        }

        private static void Fail(NodeResult result, string message)
        {
            if (!result.errors.Contains(message)) result.errors.Add(message);
        }

        private static bool Near(Vector2 a, Vector2 b) { return (a - b).sqrMagnitude <= .25f; }
        private static bool Near(float a, float b) { return Mathf.Abs(a - b) <= .5f; }

        private string OutputRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi", outputSubdirectory));
        }

        private static string WorkspaceRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
        }

        private static string RelativeToWorkspace(string path)
        {
            string root = WorkspaceRoot().TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return path.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                ? path.Substring(root.Length).Replace('\\', '/') : path.Replace('\\', '/');
        }

        private static string Sanitize(string value)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) value = value.Replace(c, '_');
            return value.Replace('/', '_').Replace('\\', '_').Replace(".csb", string.Empty);
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
