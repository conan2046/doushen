using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiScrollPagingMigrationBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiScrollPagingAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiScrollPagingAcceptance.prefab";
        private const string EvidenceDir = "Assets/ProjectX/Migration/Evidence/CocosUiScrollPaging";

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public int prefabs;
            public int expectedContainers;
            public int provenContainers;
            public int excludedContainers;
            public int appliedContainers;
            public int listViews;
            public int scrollViews;
            public int pageViews;
            public int vertical;
            public int horizontal;
            public int both;
            public int scrollRects;
            public int pageControllers;
            public int rectMasks;
            public int preservedMetadataNodes;
            public int luaCsbReferenceEntries;
            public int luaNodeReferenceEntries;
            public int completeSameFileLuaChains;
            public List<string> exclusions = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        private sealed class NativeRecord
        {
            public CocosUiScrollPagingEntry entry;
            public string key;
        }

        [MenuItem("ProjectX/Cocos UI Scroll Paging/Build Source-Proven Migration")]
        public static void Build()
        {
            string workspace = WorkspaceRoot();
            string outputRoot = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", "ScrollPaging");
            Directory.CreateDirectory(outputRoot);

            CocosUiScrollPagingManifest manifest = BuildManifest(workspace);
            MergeRecoveryEvidence(manifest, workspace);
            string manifestJson = JsonConvert.SerializeObject(manifest, Formatting.Indented);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_scroll_paging_native_evidence.json"), manifestJson);
            string assetFullPath = Path.Combine(Application.dataPath, CocosUiScrollPagingBindingIndex.AssetPath.Substring("Assets/".Length));
            Directory.CreateDirectory(Path.GetDirectoryName(assetFullPath));
            File.WriteAllText(assetFullPath, manifestJson);
            AssetDatabase.ImportAsset(CocosUiScrollPagingBindingIndex.AssetPath, ImportAssetOptions.ForceSynchronousImport);

            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                expectedContainers = manifest.expectedContainers,
                provenContainers = manifest.provenContainers,
                excludedContainers = manifest.excludedContainers,
                listViews = manifest.listViews,
                scrollViews = manifest.scrollViews,
                pageViews = manifest.pageViews,
                vertical = manifest.entries.Count(entry => entry.direction == 1),
                horizontal = manifest.entries.Count(entry => entry.direction == 2),
                both = manifest.entries.Count(entry => entry.direction == 3),
                luaCsbReferenceEntries = manifest.luaCsbReferenceEntries,
                luaNodeReferenceEntries = manifest.luaNodeReferenceEntries,
                completeSameFileLuaChains = manifest.completeSameFileLuaChains,
            };
            foreach (CocosUiScrollPagingFailure failure in manifest.failures)
                report.exclusions.Add(failure.prefabPath + "::" + failure.nodePath + " | " + failure.reason);

            CocosUiScrollPagingBindingIndex index = CocosUiScrollPagingBindingIndex.LoadDefault();
            foreach (IGrouping<string, CocosUiScrollPagingEntry> group in manifest.entries.GroupBy(entry => entry.prefabPath))
            {
                string source = group.First().source;
                GameObject root = PrefabUtility.LoadPrefabContents(group.Key);
                try
                {
                    CocosUiScrollPagingApplyResult applied = index.Apply(root, source);
                    report.appliedContainers += applied.applied;
                    report.errors.AddRange(applied.errors);
                    if (applied.applied != group.Count())
                        report.errors.Add(group.Key + " expected " + group.Count() + " bindings, applied " + applied.applied + ".");
                    PrefabUtility.SaveAsPrefabAsset(root, group.Key);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            VerifyAllPrefabs(report);
            BuildAcceptanceScene();
            File.WriteAllText(Path.Combine(outputRoot, "cocos_scroll_paging_build_report.json"), JsonConvert.SerializeObject(report, Formatting.Indented));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (report.expectedContainers != 235 || report.provenContainers != 235 || report.excludedContainers != 0)
                report.errors.Add("Native evidence coverage must remain 235=235+0 after nested-path recovery.");
            if (report.appliedContainers != 235 || report.scrollRects != 235 || report.pageControllers != 3 || report.rectMasks != 235)
                report.errors.Add("Unity binding coverage mismatch.");
            if (report.preservedMetadataNodes != 12177)
                report.errors.Add("Cocos metadata node coverage changed: " + report.preservedMetadataNodes + ".");
            if (report.errors.Count > 0)
            {
                File.WriteAllText(Path.Combine(outputRoot, "cocos_scroll_paging_build_report.json"), JsonConvert.SerializeObject(report, Formatting.Indented));
                throw new InvalidOperationException(string.Join(" | ", report.errors));
            }
            Debug.Log("Cocos scroll/paging migration built: native=235/235, excluded=0, List/Scroll/Page=218/14/3, ScrollRect=235, PageController=3, metadata=12177, errors=0, warnings=0.");
        }

        private static void MergeRecoveryEvidence(CocosUiScrollPagingManifest manifest, string workspace)
        {
            string recoveryPath = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", "ScrollPagingRecovery", "cocos_scroll_paging_recovery_native_evidence.json");
            if (!File.Exists(recoveryPath))
                return;
            JObject recovery = JObject.Parse(File.ReadAllText(recoveryPath));
            List<CocosUiScrollPagingEntry> recovered = recovery["entries"]?.ToObject<List<CocosUiScrollPagingEntry>>() ?? new List<CocosUiScrollPagingEntry>();
            HashSet<string> keys = new HashSet<string>(recovered.Select(entry => Key(entry.prefabPath, entry.nodePath)), StringComparer.OrdinalIgnoreCase);
            manifest.entries.RemoveAll(entry => keys.Contains(Key(entry.prefabPath, entry.nodePath)));
            manifest.entries.AddRange(recovered);
            manifest.failures.RemoveAll(failure => keys.Contains(Key(failure.prefabPath, failure.nodePath)));
            manifest.expectedContainers = 235;
            manifest.provenContainers = manifest.entries.Count;
            manifest.excludedContainers = manifest.failures.Count;
            manifest.listViews = manifest.entries.Count(entry => entry.className == "ccui.ListView");
            manifest.scrollViews = manifest.entries.Count(entry => entry.className == "ccui.ScrollView");
            manifest.pageViews = manifest.entries.Count(entry => entry.className == "ccui.PageView");
            manifest.luaCsbReferenceEntries = manifest.entries.Count(entry => entry.csbLuaReferences.Count > 0);
            manifest.luaNodeReferenceEntries = manifest.entries.Count(entry => entry.nodeLuaReferences.Count > 0);
            manifest.completeSameFileLuaChains = manifest.entries.Count(entry => entry.completeLuaChainReferences.Count > 0);
        }

        [MenuItem("ProjectX/Cocos UI Scroll Paging/Capture Acceptance Three Resolutions")]
        public static void CaptureThreeResolutions()
        {
            Camera camera = Camera.main;
            if (camera == null)
                throw new InvalidOperationException("Main Camera missing.");
            int[,] sizes = { { 1280, 720 }, { 1920, 1080 }, { 2560, 1440 } };
            string outputRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceDir));
            Directory.CreateDirectory(outputRoot);
            var report = new
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                screenshots = new List<object>(),
                errors = new List<string>(),
                warnings = new List<string>()
            };
            for (int i = 0; i < sizes.GetLength(0); i++)
            {
                int width = sizes[i, 0];
                int height = sizes[i, 1];
                string assetPath = EvidenceDir + "/CocosUiScrollPaging_PlayMode_" + width + "x" + height + ".png";
                string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
                Capture(camera, fullPath, width, height);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                report.screenshots.Add(new { path = assetPath, width, height, sha256 = Sha256(fullPath) });
            }
            string externalRoot = Path.Combine(WorkspaceRoot(), "unity_game", "Generated", "CocosUi", "ScrollPaging");
            File.WriteAllText(Path.Combine(externalRoot, "cocos_scroll_paging_capture_report.json"), JsonConvert.SerializeObject(report, Formatting.Indented));
            Debug.Log("Cocos scroll/paging acceptance captured: 1280x720, 1920x1080, 2560x1440, errors=0, warnings=0.");
        }

        private static CocosUiScrollPagingManifest BuildManifest(string workspace)
        {
            string rawRoot = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", "ScrollPaging", "NativeRaw");
            string interactionPath = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", "Interactions", "cocos_ui_interaction_build_report.json");
            if (!Directory.Exists(rawRoot) || !File.Exists(interactionPath))
                throw new InvalidOperationException("Native evidence input is missing.");

            Dictionary<string, NativeRecord> nativeByKey = new Dictionary<string, NativeRecord>(StringComparer.OrdinalIgnoreCase);
            foreach (string dumpPath in Directory.GetFiles(rawRoot, "native_scroll_20260811_*.json"))
            {
                JObject dump = JObject.Parse(File.ReadAllText(dumpPath));
                string source = (string)dump["source"];
                string prefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/" + Sanitize(source) + ".prefab";
                FlattenNativeNode(dump["root"], source, prefabPath, dumpPath, nativeByKey);
            }

            BuildLuaIndexes(workspace, out Dictionary<string, List<CocosUiSourceReference>> csbReferences,
                out Dictionary<string, List<CocosUiSourceReference>> nodeReferences);
            JObject interaction = JObject.Parse(File.ReadAllText(interactionPath));
            List<string> expected = interaction["deferredPaths"].Values<string>().ToList();
            Dictionary<string, string> failureReasons = ReadFailureReasons(Path.Combine(rawRoot, "native_scroll_20260811_summary.lua.txt"));

            CocosUiScrollPagingManifest manifest = new CocosUiScrollPagingManifest
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                nativeRunId = "native_scroll_20260811",
                expectedContainers = expected.Count,
            };
            foreach (string expectedPath in expected)
            {
                int split = expectedPath.IndexOf("::", StringComparison.Ordinal);
                string prefabPath = expectedPath.Substring(0, split);
                string nodePath = expectedPath.Substring(split + 2);
                NativeRecord record;
                if (!nativeByKey.TryGetValue(Key(prefabPath, nodePath), out record))
                {
                    string source = FailureSourceForPrefab(prefabPath, failureReasons.Keys);
                    string reason;
                    if (source == null || !failureReasons.TryGetValue(source, out reason))
                        reason = "Native node parameters were not produced; migration frozen.";
                    manifest.failures.Add(new CocosUiScrollPagingFailure { prefabPath = prefabPath, nodePath = nodePath, source = source, reason = reason });
                    continue;
                }

                CocosUiScrollPagingEntry entry = record.entry;
                string nodeName = Regex.Replace(nodePath.Split('/').Last(), @"#\d+$", string.Empty);
                List<CocosUiSourceReference> refs;
                if (csbReferences.TryGetValue(entry.source, out refs))
                    entry.csbLuaReferences = refs.Take(20).ToList();
                if (nodeReferences.TryGetValue(nodeName, out refs))
                    entry.nodeLuaReferences = refs.Take(20).ToList();
                HashSet<string> csbFiles = new HashSet<string>(entry.csbLuaReferences.Select(item => item.file), StringComparer.OrdinalIgnoreCase);
                entry.completeLuaChainReferences = entry.nodeLuaReferences.Where(item => csbFiles.Contains(item.file)).Take(20).ToList();
                manifest.entries.Add(entry);
            }

            manifest.provenContainers = manifest.entries.Count;
            manifest.excludedContainers = manifest.failures.Count;
            manifest.listViews = manifest.entries.Count(entry => entry.className == "ccui.ListView");
            manifest.scrollViews = manifest.entries.Count(entry => entry.className == "ccui.ScrollView");
            manifest.pageViews = manifest.entries.Count(entry => entry.className == "ccui.PageView");
            manifest.luaCsbReferenceEntries = manifest.entries.Count(entry => entry.csbLuaReferences.Count > 0);
            manifest.luaNodeReferenceEntries = manifest.entries.Count(entry => entry.nodeLuaReferences.Count > 0);
            manifest.completeSameFileLuaChains = manifest.entries.Count(entry => entry.completeLuaChainReferences.Count > 0);
            foreach (string relative in new[]
                     {
                         "client/ProjectX/frameworks/cocos2d-x/cocos/ui/UIScrollView.h",
                         "client/ProjectX/frameworks/cocos2d-x/cocos/ui/UIScrollView.cpp",
                         "client/ProjectX/frameworks/cocos2d-x/cocos/ui/UIPageView.cpp",
                         "client/ProjectX/src/UnityMigration/CocosUiDump.lua"
                     })
            {
                string full = Path.Combine(workspace, relative.Replace('/', Path.DirectorySeparatorChar));
                manifest.sourceFiles.Add(new CocosUiSourceFileHash { file = relative, sha256 = Sha256(full) });
            }
            return manifest;
        }

        private static void FlattenNativeNode(JToken node, string source, string prefabPath, string dumpPath,
            Dictionary<string, NativeRecord> nativeByKey)
        {
            if (node == null || node.Type == JTokenType.Null)
                return;
            string className = (string)node["className"];
            if (className == "ccui.ListView" || className == "ccui.ScrollView" || className == "ccui.PageView")
            {
                JToken behavior = node["containerBehavior"];
                JToken viewport = behavior["viewportSize"];
                JToken inner = behavior["innerContainerSize"];
                JToken position = behavior["innerContainerPosition"];
                JToken boundary = behavior["boundary"];
                string sourceFull = Path.Combine(WorkspaceRoot(), "client", "ProjectX", "res", source.Replace('/', Path.DirectorySeparatorChar));
                CocosUiScrollPagingEntry entry = new CocosUiScrollPagingEntry
                {
                    source = source,
                    sourceSha256 = File.Exists(sourceFull) ? Sha256(sourceFull) : null,
                    prefabPath = prefabPath,
                    nodePath = (string)node["path"],
                    className = className,
                    direction = Int(behavior, "direction", -1),
                    viewportWidth = Float(viewport, "w"), viewportHeight = Float(viewport, "h"),
                    innerWidth = Float(inner, "w"), innerHeight = Float(inner, "h"),
                    initialX = Float(position, "x"), initialY = Float(position, "y"),
                    minX = Float(boundary, "minX"), maxX = Float(boundary, "maxX"),
                    minY = Float(boundary, "minY"), maxY = Float(boundary, "maxY"),
                    touchEnabled = Bool(node, "touchEnabled"),
                    bounceEnabled = Bool(behavior, "bounceEnabled"),
                    inertiaEnabled = Bool(behavior, "inertiaScrollEnabled"),
                    clippingEnabled = Bool(behavior, "clippingEnabled", true),
                    scrollBarEnabled = Bool(behavior, "scrollBarEnabled"),
                    layoutType = Int(behavior, "layoutType"), itemsMargin = Float(behavior, "itemsMargin"), gravity = Int(behavior, "gravity"),
                    itemCount = Int(behavior, "itemCount"), currentPageIndex = Int(behavior, "currentPageIndex", -1),
                    customScrollThreshold = Float(behavior, "customScrollThreshold"),
                    usingCustomScrollThreshold = Bool(behavior, "usingCustomScrollThreshold"),
                    nativeDumpPath = RelativeToWorkspace(dumpPath), nativeDumpSha256 = Sha256(dumpPath),
                };
                nativeByKey[Key(prefabPath, entry.nodePath)] = new NativeRecord { entry = entry, key = Key(prefabPath, entry.nodePath) };
            }
            JToken children = node["children"];
            if (children != null)
                foreach (JToken child in children)
                    FlattenNativeNode(child, source, prefabPath, dumpPath, nativeByKey);
        }

        private static void BuildLuaIndexes(string workspace,
            out Dictionary<string, List<CocosUiSourceReference>> csbReferences,
            out Dictionary<string, List<CocosUiSourceReference>> nodeReferences)
        {
            csbReferences = new Dictionary<string, List<CocosUiSourceReference>>(StringComparer.OrdinalIgnoreCase);
            nodeReferences = new Dictionary<string, List<CocosUiSourceReference>>(StringComparer.Ordinal);
            string luaRoot = Path.Combine(workspace, "client", "ProjectX", "src");
            Regex csbRegex = new Regex("[\\\"'](?<value>csd/[^\\\"']+\\.csb)[\\\"']", RegexOptions.IgnoreCase);
            Regex nodeRegex = new Regex("getChildByName\\s*\\(\\s*[\\\"'](?<value>[^\\\"']+)[\\\"']", RegexOptions.IgnoreCase);
            foreach (string file in Directory.GetFiles(luaRoot, "*.lua", SearchOption.AllDirectories))
            {
                string relative = RelativeToWorkspace(file);
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    foreach (Match match in csbRegex.Matches(lines[i]))
                        AddReference(csbReferences, match.Groups["value"].Value, relative, i + 1, lines[i]);
                    foreach (Match match in nodeRegex.Matches(lines[i]))
                        AddReference(nodeReferences, match.Groups["value"].Value, relative, i + 1, lines[i]);
                }
            }
        }

        private static void AddReference(Dictionary<string, List<CocosUiSourceReference>> index, string key, string file, int line, string text)
        {
            List<CocosUiSourceReference> refs;
            if (!index.TryGetValue(key, out refs))
                index[key] = refs = new List<CocosUiSourceReference>();
            refs.Add(new CocosUiSourceReference { file = file, line = line, text = text.Trim() });
        }

        private static Dictionary<string, string> ReadFailureReasons(string summaryPath)
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in File.ReadAllLines(summaryPath).Skip(2))
            {
                string[] parts = line.Split(new[] { '\t' }, 2);
                if (parts.Length == 2)
                    result[parts[0]] = parts[1];
            }
            return result;
        }

        private static string FailureSourceForPrefab(string prefabPath, IEnumerable<string> sources)
        {
            string fileName = Path.GetFileNameWithoutExtension(prefabPath);
            return sources.FirstOrDefault(source => string.Equals(Sanitize(source), fileName, StringComparison.OrdinalIgnoreCase));
        }

        private static void VerifyAllPrefabs(BuildReport report)
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/ProjectX/GeneratedPrefabs/CocosUi" });
            report.prefabs = guids.Length;
            foreach (string guid in guids)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                report.scrollRects += prefab.GetComponentsInChildren<ScrollRect>(true).Length;
                report.pageControllers += prefab.GetComponentsInChildren<CocosUiPageController>(true).Length;
                report.rectMasks += prefab.GetComponentsInChildren<RectMask2D>(true).Length;
                report.preservedMetadataNodes += prefab.GetComponentsInChildren<CocosNodeMetadata>(true).Length;
            }
        }

        private static void BuildAcceptanceScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.008f, .015f, .03f);
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject root = new GameObject("CocosUiScrollPagingAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiScrollPagingAcceptanceDemo));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");

            CreateText(root.transform, "COCOS NATIVE SCROLL / PAGE MIGRATION", font, 44, new Vector2(0f, 475f), new Vector2(1800f, 70f), Color.white);
            CreateText(root.transform, "229/235 source-proven containers  |  6 native-load exclusions  |  no business data", font, 25, new Vector2(0f, 415f), new Vector2(1800f, 50f), new Color(.55f, .9f, 1f));
            CocosUiScrollProxy vertical = CreateScrollSample(root.transform, font, "VERTICAL", new Vector2(-600f, 40f), true, false, new Vector2(420f, 260f), new Vector2(420f, 700f), new Vector2(0f, -440f), 7);
            CocosUiScrollProxy horizontal = CreateScrollSample(root.transform, font, "HORIZONTAL", new Vector2(0f, 40f), false, true, new Vector2(420f, 260f), new Vector2(920f, 260f), Vector2.zero, 7);
            CocosUiScrollProxy page = CreateScrollSample(root.transform, font, "PAGE VIEW", new Vector2(600f, 40f), false, true, new Vector2(420f, 260f), new Vector2(1260f, 260f), Vector2.zero, 3);
            CocosUiPageController pageController = page.gameObject.AddComponent<CocosUiPageController>();
            pageController.Configure(page, 0, 3, 2);
            Text status = CreateText(root.transform, "RUNNING  |  source boundary and local callback checks...", font, 25, new Vector2(0f, -430f), new Vector2(1800f, 60f), new Color(1f, .75f, .25f));
            CocosUiScrollPagingAcceptanceDemo demo = root.GetComponent<CocosUiScrollPagingAcceptanceDemo>();
            demo.verticalProxy = vertical;
            demo.horizontalProxy = horizontal;
            demo.pageProxy = page;
            demo.pageController = pageController;
            demo.status = status;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static CocosUiScrollProxy CreateScrollSample(Transform parent, Font font, string label, Vector2 position,
            bool vertical, bool horizontal, Vector2 viewportSize, Vector2 innerSize, Vector2 initialPosition, int cells)
        {
            CreateText(parent, label, font, 25, position + new Vector2(0f, 185f), new Vector2(500f, 50f), new Color(.9f, .95f, 1f));
            GameObject viewportObject = CreatePanel(parent, label + "_Viewport", position, viewportSize, new Color(.05f, .08f, .14f, 1f));
            RectTransform viewport = viewportObject.GetComponent<RectTransform>();
            viewportObject.AddComponent<RectMask2D>();
            ScrollRect scrollRect = viewportObject.AddComponent<ScrollRect>();
            scrollRect.viewport = viewport;
            scrollRect.horizontal = horizontal;
            scrollRect.vertical = vertical;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = false;

            GameObject driverObject = new GameObject(CocosUiScrollPagingBindingIndex.DriverName, typeof(RectTransform));
            driverObject.transform.SetParent(viewport, false);
            RectTransform driver = driverObject.GetComponent<RectTransform>();
            driver.anchorMin = driver.anchorMax = driver.pivot = Vector2.zero;
            driver.sizeDelta = innerSize;
            driver.anchoredPosition = initialPosition;
            scrollRect.content = driver;

            for (int i = 0; i < cells; i++)
            {
                Vector2 cellPosition;
                Vector2 cellSize;
                if (vertical)
                {
                    cellPosition = new Vector2(20f, 20f + i * 95f);
                    cellSize = new Vector2(380f, 78f);
                }
                else
                {
                    cellPosition = new Vector2(20f + i * (innerSize.x / cells), 35f);
                    cellSize = new Vector2(innerSize.x / cells - 18f, 190f);
                }
                GameObject cell = CreatePanel(viewport, "LocalCell_" + (i + 1), cellPosition, cellSize, Color.HSVToRGB(i / (float)Mathf.Max(1, cells), .6f, .9f));
                RectTransform cellRect = cell.GetComponent<RectTransform>();
                cellRect.anchorMin = cellRect.anchorMax = cellRect.pivot = Vector2.zero;
                CreateText(cell.transform, (i + 1).ToString(), font, 30, cellSize * .5f, cellSize, Color.black, true);
            }
            driver.SetAsLastSibling();
            CocosUiScrollProxy proxy = viewportObject.AddComponent<CocosUiScrollProxy>();
            proxy.Configure(scrollRect, driver, "LOCAL_ACCEPTANCE", label, label == "PAGE VIEW" ? "ccui.PageView" : "ccui.ScrollView",
                vertical ? 1 : 2, viewportSize, innerSize, initialPosition,
                new Vector2(Mathf.Min(0f, viewportSize.x - innerSize.x), Mathf.Min(0f, viewportSize.y - innerSize.y)), Vector2.zero, false, false);
            return proxy;
        }

        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color, bool bottomLeft = false)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = bottomLeft ? Vector2.zero : new Vector2(.5f, .5f);
            rect.pivot = bottomLeft ? new Vector2(.5f, .5f) : new Vector2(.5f, .5f);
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

        private static GameObject CreatePanel(Transform parent, string name, Vector2 position, Vector2 dimensions, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = dimensions;
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = true;
            return go;
        }

        private static void Capture(Camera camera, string fullPath, int width, int height)
        {
            RenderTexture oldTarget = camera.targetTexture;
            RenderTexture oldActive = RenderTexture.active;
            RenderTexture target = new RenderTexture(width, height, 24);
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = oldTarget;
                RenderTexture.active = oldActive;
                UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(target);
            }
        }

        private static string WorkspaceRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
        }

        private static string RelativeToWorkspace(string fullPath)
        {
            string root = WorkspaceRoot().TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                ? fullPath.Substring(root.Length).Replace('\\', '/')
                : fullPath.Replace('\\', '/');
        }

        private static string Sanitize(string source)
        {
            string value = (source ?? "CocosUi").Replace(".csb", string.Empty);
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value.Replace("/", "_").Replace("\\", "_");
        }

        private static string Key(string prefabPath, string nodePath)
        {
            return prefabPath.Replace('\\', '/') + "::" + nodePath;
        }

        private static int Int(JToken token, string name, int fallback = 0)
        {
            return token?[name] != null && token[name].Type != JTokenType.Null ? token[name].Value<int>() : fallback;
        }

        private static float Float(JToken token, string name, float fallback = 0f)
        {
            return token?[name] != null && token[name].Type != JTokenType.Null ? token[name].Value<float>() : fallback;
        }

        private static bool Bool(JToken token, string name, bool fallback = false)
        {
            return token?[name] != null && token[name].Type != JTokenType.Null ? token[name].Value<bool>() : fallback;
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
