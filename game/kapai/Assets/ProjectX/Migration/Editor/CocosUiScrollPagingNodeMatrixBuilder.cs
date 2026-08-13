using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiScrollPagingNodeMatrixBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiScrollPagingNodeMatrixAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiScrollPagingNodeMatrixAcceptance.prefab";

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string sourceManifestPath = CocosUiScrollPagingBindingIndex.AssetPath;
            public string sourceManifestSha256;
            public int expectedNodes;
            public int serializedCases;
            public int uniquePrefabs;
            public int appliedNodes;
            public int verifiedNodes;
            public int listViews;
            public int scrollViews;
            public int pageViews;
            public int vertical;
            public int horizontal;
            public int both;
            public int clippingEnabled;
            public int clippingDisabled;
            public int touchEnabled;
            public int touchDisabled;
            public int metadataNodes;
            public int excludedNodes;
            public List<string> exclusions = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Scroll Paging/Build 229 Node Runtime Matrix")]
        public static void Build()
        {
            CocosUiScrollPagingBindingIndex index = CocosUiScrollPagingBindingIndex.LoadDefault();
            CocosUiScrollPagingManifest manifest = index.Manifest;
            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                expectedNodes = manifest.entries.Count,
                serializedCases = manifest.entries.Count,
                uniquePrefabs = manifest.entries.Select(entry => entry.prefabPath).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
                listViews = manifest.entries.Count(entry => entry.className == "ccui.ListView"),
                scrollViews = manifest.entries.Count(entry => entry.className == "ccui.ScrollView"),
                pageViews = manifest.entries.Count(entry => entry.className == "ccui.PageView"),
                vertical = manifest.entries.Count(entry => entry.direction == 1),
                horizontal = manifest.entries.Count(entry => entry.direction == 2),
                both = manifest.entries.Count(entry => entry.direction == 3),
                clippingEnabled = manifest.entries.Count(entry => entry.clippingEnabled),
                clippingDisabled = manifest.entries.Count(entry => !entry.clippingEnabled),
                touchEnabled = manifest.entries.Count(entry => entry.touchEnabled),
                touchDisabled = manifest.entries.Count(entry => !entry.touchEnabled),
                excludedNodes = manifest.failures.Count
            };
            string manifestFullPath = Path.Combine(Application.dataPath, CocosUiScrollPagingBindingIndex.AssetPath.Substring("Assets/".Length));
            report.sourceManifestSha256 = Sha256(manifestFullPath);
            foreach (CocosUiScrollPagingFailure failure in manifest.failures)
                report.exclusions.Add(failure.prefabPath + "::" + failure.nodePath + " | " + failure.reason);

            foreach (IGrouping<string, CocosUiScrollPagingEntry> group in manifest.entries.GroupBy(entry => entry.prefabPath))
            {
                GameObject root = PrefabUtility.LoadPrefabContents(group.Key);
                try
                {
                    CocosUiScrollPagingApplyResult applied = index.Apply(root, group.First().source);
                    report.appliedNodes += applied.applied;
                    report.errors.AddRange(applied.errors);
                    PrefabUtility.SaveAsPrefabAsset(root, group.Key);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            foreach (IGrouping<string, CocosUiScrollPagingEntry> group in manifest.entries.GroupBy(entry => entry.prefabPath))
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(group.Key);
                if (prefab == null)
                {
                    report.errors.Add("Prefab missing: " + group.Key);
                    continue;
                }
                report.metadataNodes += prefab.GetComponentsInChildren<CocosNodeMetadata>(true).Length;
                foreach (CocosUiScrollPagingEntry entry in group)
                {
                    CocosNodeMetadata node = prefab.GetComponentsInChildren<CocosNodeMetadata>(true)
                        .FirstOrDefault(item => item.path == entry.nodePath);
                    if (node == null)
                    {
                        report.errors.Add(group.Key + "::" + entry.nodePath + " metadata missing.");
                        continue;
                    }
                    ScrollRect scroll = node.GetComponent<ScrollRect>();
                    CocosUiScrollProxy proxy = node.GetComponent<CocosUiScrollProxy>();
                    RectMask2D mask = node.GetComponent<RectMask2D>();
                    Image image = node.GetComponent<Image>();
                    CocosUiPageController page = node.GetComponent<CocosUiPageController>();
                    bool valid = scroll != null && proxy != null && mask != null && image != null &&
                                 scroll.horizontal == (entry.direction == 2 || entry.direction == 3) &&
                                 scroll.vertical == (entry.direction == 1 || entry.direction == 3) &&
                                 scroll.inertia == entry.inertiaEnabled &&
                                 scroll.movementType == (entry.bounceEnabled ? ScrollRect.MovementType.Elastic : ScrollRect.MovementType.Clamped) &&
                                 mask.enabled == entry.clippingEnabled && image.raycastTarget == entry.touchEnabled &&
                                 proxy.Direction == entry.direction && Near(proxy.ViewportSize, new Vector2(entry.viewportWidth, entry.viewportHeight)) &&
                                 Near(proxy.InnerSize, new Vector2(entry.innerWidth, entry.innerHeight)) &&
                                 (entry.className != "ccui.PageView" || page != null);
                    if (valid) report.verifiedNodes++;
                    else report.errors.Add(group.Key + "::" + entry.nodePath + " source configuration verification failed.");
                }
            }

            BuildScene(manifest);
            if (manifest.provenContainers != 235 || manifest.excludedContainers != 0 || report.serializedCases != 235 ||
                report.appliedNodes != 235 || report.verifiedNodes != 235)
                report.errors.Add("Coverage gate failed; expected proven/applied/verified=235 and excluded=0.");
            WriteReport(report);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (report.errors.Count > 0)
                throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos UI scroll/paging full runtime matrix built: cases/applied/verified=235/235/235, errors=0, warnings=0.");
        }

        private static void BuildScene(CocosUiScrollPagingManifest manifest)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.008f, .015f, .03f);
            GameObject light = new GameObject("Directional Light", typeof(Light));
            light.GetComponent<Light>().type = LightType.Directional;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject root = new GameObject("CocosUiScrollPagingNodeMatrixAcceptance", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiScrollPagingNodeMatrixAcceptance));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            Text title = CreateText(root.transform, manifest.entries.Count + " REAL COCOS PREFAB SCROLL / PAGE NODE MATRIX", font, 42,
                new Vector2(0f, 420f), new Vector2(1800f, 90f), Color.white);
            Text status = CreateText(root.transform, "READY", font, 34, new Vector2(0f, 290f), new Vector2(1800f, 80f), new Color(1f, .75f, .2f));
            Text details = CreateText(root.transform, "Each source-proven node is instantiated and tested independently.", font, 25,
                new Vector2(0f, 120f), new Vector2(1700f, 240f), new Color(.55f, .9f, 1f));
            GameObject hostObject = new GameObject("RuntimePrefabHost", typeof(RectTransform));
            hostObject.transform.SetParent(root.transform, false);
            RectTransform host = hostObject.GetComponent<RectTransform>();
            host.anchorMin = host.anchorMax = new Vector2(.5f, .5f);
            host.sizeDelta = new Vector2(1334f, 750f);
            host.anchoredPosition = new Vector2(0f, -1200f);

            CocosUiScrollPagingNodeMatrixAcceptance runner = root.GetComponent<CocosUiScrollPagingNodeMatrixAcceptance>();
            runner.instanceHost = host;
            runner.status = status;
            runner.details = details;
            runner.captureCamera = camera;
            runner.expectedNodeCount = manifest.entries.Count;
            foreach (CocosUiScrollPagingEntry entry in manifest.entries)
            {
                runner.cases.Add(new CocosUiScrollPagingNodeMatrixCase
                {
                    prefab = AssetDatabase.LoadAssetAtPath<GameObject>(entry.prefabPath),
                    prefabPath = entry.prefabPath,
                    source = entry.source,
                    nodePath = entry.nodePath,
                    className = entry.className,
                    direction = entry.direction,
                    viewportSize = new Vector2(entry.viewportWidth, entry.viewportHeight),
                    innerSize = new Vector2(entry.innerWidth, entry.innerHeight),
                    initialPosition = new Vector2(entry.initialX, entry.initialY),
                    minBoundary = new Vector2(entry.minX, entry.minY),
                    maxBoundary = new Vector2(entry.maxX, entry.maxY),
                    touchEnabled = entry.touchEnabled,
                    bounceEnabled = entry.bounceEnabled,
                    inertiaEnabled = entry.inertiaEnabled,
                    clippingEnabled = entry.clippingEnabled,
                    itemCount = entry.itemCount,
                    currentPageIndex = entry.currentPageIndex
                });
            }
            title.transform.SetAsLastSibling();
            status.transform.SetAsLastSibling();
            details.transform.SetAsLastSibling();
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            return text;
        }

        private static void WriteReport(BuildReport report)
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/ScrollPagingNodeMatrix"));
            Directory.CreateDirectory(root);
            File.WriteAllText(Path.Combine(root, "cocos_scroll_paging_node_matrix_build_report.json"),
                JsonConvert.SerializeObject(report, Formatting.Indented));
        }

        private static bool Near(Vector2 a, Vector2 b) { return (a - b).sqrMagnitude <= .25f; }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
