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
    public static class CocosUiScrollPagingRecoveryBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiScrollPagingRecoveryAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiScrollPagingRecoveryAcceptance.prefab";
        private const string OutputSubdirectory = "ScrollPagingRecovery";
        private const string OverlayRelative = "unity_game/.local/native_scroll_evidence_20260811";
        private const string RecoveryPrefix = "native_scroll_recovery_20260812_";

        [Serializable]
        private sealed class PathCorrection
        {
            public string incorrectPath;
            public string correctedPath;
        }

        [Serializable]
        private sealed class RecoveryEvidence
        {
            public string generatedAtUtc;
            public string nativeRunId = "native_scroll_recovery_20260812";
            public string rootCause = "The previous request reconstructed nested CSB paths from sanitized prefab names and removed directory separators; CSLoader therefore received four non-existent paths and returned nil.";
            public int correctedCsbFiles = 4;
            public int nativeLoadSucceeded;
            public int nativeLoadFailed;
            public int recoveredNodes;
            public List<PathCorrection> pathCorrections = new List<PathCorrection>();
            public List<CocosUiScrollPagingEntry> entries = new List<CocosUiScrollPagingEntry>();
            public List<string> rawFiles = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string nativeEvidencePath;
            public string nativeEvidenceSha256;
            public int originallyFrozenNodes = 6;
            public int correctedCsbFiles;
            public int recoveredNodes;
            public int appliedRecoveredNodes;
            public int provenContainers;
            public int excludedContainers;
            public int listViews;
            public int scrollViews;
            public int pageViews;
            public int vertical;
            public int horizontal;
            public int both;
            public int scrollRects;
            public int pageControllers;
            public int rectMasks;
            public int metadataNodes;
            public int recoveredLuaCsbReferences;
            public int recoveredLuaNodeReferences;
            public int recoveredCompleteLuaChains;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Scroll Paging/Recover 6 Nested-Path Nodes")]
        public static void Build()
        {
            string workspace = WorkspaceRoot();
            string outputRoot = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", OutputSubdirectory);
            string rawRoot = Path.Combine(outputRoot, "NativeRaw");
            Directory.CreateDirectory(rawRoot);

            RecoveryEvidence evidence = BuildEvidence(workspace, rawRoot);
            string evidencePath = Path.Combine(outputRoot, "cocos_scroll_paging_recovery_native_evidence.json");
            File.WriteAllText(evidencePath, JsonConvert.SerializeObject(evidence, Formatting.Indented));

            CocosUiScrollPagingBindingIndex oldIndex = CocosUiScrollPagingBindingIndex.LoadDefault();
            CocosUiScrollPagingManifest manifest = oldIndex.Manifest;
            HashSet<string> recoveryKeys = new HashSet<string>(evidence.entries.Select(entry => Key(entry.prefabPath, entry.nodePath)), StringComparer.OrdinalIgnoreCase);
            manifest.entries.RemoveAll(entry => recoveryKeys.Contains(Key(entry.prefabPath, entry.nodePath)));
            manifest.entries.AddRange(evidence.entries);
            manifest.failures.RemoveAll(failure => recoveryKeys.Contains(Key(failure.prefabPath, failure.nodePath)));
            manifest.expectedContainers = 235;
            manifest.provenContainers = manifest.entries.Count;
            manifest.excludedContainers = manifest.failures.Count;
            manifest.listViews = manifest.entries.Count(entry => entry.className == "ccui.ListView");
            manifest.scrollViews = manifest.entries.Count(entry => entry.className == "ccui.ScrollView");
            manifest.pageViews = manifest.entries.Count(entry => entry.className == "ccui.PageView");
            manifest.luaCsbReferenceEntries = manifest.entries.Count(entry => entry.csbLuaReferences.Count > 0);
            manifest.luaNodeReferenceEntries = manifest.entries.Count(entry => entry.nodeLuaReferences.Count > 0);
            manifest.completeSameFileLuaChains = manifest.entries.Count(entry => entry.completeLuaChainReferences.Count > 0);
            string manifestFullPath = Path.Combine(Application.dataPath, CocosUiScrollPagingBindingIndex.AssetPath.Substring("Assets/".Length));
            File.WriteAllText(manifestFullPath, JsonConvert.SerializeObject(manifest, Formatting.Indented));
            AssetDatabase.ImportAsset(CocosUiScrollPagingBindingIndex.AssetPath, ImportAssetOptions.ForceSynchronousImport);

            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                nativeEvidencePath = RelativeToWorkspace(evidencePath),
                nativeEvidenceSha256 = Sha256(evidencePath),
                correctedCsbFiles = evidence.correctedCsbFiles,
                recoveredNodes = evidence.entries.Count,
                provenContainers = manifest.provenContainers,
                excludedContainers = manifest.excludedContainers,
                listViews = manifest.listViews,
                scrollViews = manifest.scrollViews,
                pageViews = manifest.pageViews,
                vertical = manifest.entries.Count(entry => entry.direction == 1),
                horizontal = manifest.entries.Count(entry => entry.direction == 2),
                both = manifest.entries.Count(entry => entry.direction == 3),
                recoveredLuaCsbReferences = evidence.entries.Count(entry => entry.csbLuaReferences.Count > 0),
                recoveredLuaNodeReferences = evidence.entries.Count(entry => entry.nodeLuaReferences.Count > 0),
                recoveredCompleteLuaChains = evidence.entries.Count(entry => entry.completeLuaChainReferences.Count > 0)
            };
            report.errors.AddRange(evidence.errors);

            CocosUiScrollPagingBindingIndex index = CocosUiScrollPagingBindingIndex.LoadDefault();
            foreach (IGrouping<string, CocosUiScrollPagingEntry> group in evidence.entries.GroupBy(entry => entry.prefabPath))
            {
                GameObject root = PrefabUtility.LoadPrefabContents(group.Key);
                try
                {
                    CocosUiScrollPagingApplyResult applied = index.Apply(root, group.First().source);
                    report.appliedRecoveredNodes += applied.applied;
                    report.errors.AddRange(applied.errors);
                    PrefabUtility.SaveAsPrefabAsset(root, group.Key);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            VerifyAllPrefabs(report);
            BuildScene(evidence.entries);
            if (evidence.nativeLoadSucceeded != 4 || evidence.nativeLoadFailed != 0 || evidence.entries.Count != 6)
                report.errors.Add("Fresh native recovery coverage must be CSB=4/4 and nodes=6/6.");
            if (manifest.provenContainers != 235 || manifest.excludedContainers != 0 || manifest.entries.Count != 235)
                report.errors.Add("Updated manifest coverage must be 235/235 with zero exclusions.");
            if (report.appliedRecoveredNodes != 6 || report.scrollRects != 235 || report.pageControllers != 3 || report.rectMasks != 235 || report.metadataNodes != 12177)
                report.errors.Add("Unity recovered binding or global component coverage mismatch.");
            string reportPath = Path.Combine(outputRoot, "cocos_scroll_paging_recovery_build_report.json");
            File.WriteAllText(reportPath, JsonConvert.SerializeObject(report, Formatting.Indented));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (report.errors.Count > 0)
                throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos scroll/paging nested-path recovery built: native CSB=4/4, recovered=6/6, total proven=235/235, ScrollRect=235, errors=0, warnings=0.");
        }

        private static RecoveryEvidence BuildEvidence(string workspace, string rawRoot)
        {
            string overlay = Path.Combine(workspace, OverlayRelative.Replace('/', Path.DirectorySeparatorChar));
            RecoveryEvidence evidence = new RecoveryEvidence { generatedAtUtc = DateTime.UtcNow.ToString("o") };
            string summarySource = Path.Combine(overlay, RecoveryPrefix + "summary.lua.txt");
            if (!File.Exists(summarySource))
            {
                evidence.errors.Add("Fresh native summary missing: " + summarySource);
                return evidence;
            }
            string summaryTarget = Path.Combine(rawRoot, Path.GetFileName(summarySource));
            File.Copy(summarySource, summaryTarget, true);
            evidence.rawFiles.Add(RelativeToWorkspace(summaryTarget));
            foreach (string line in File.ReadAllLines(summarySource))
            {
                if (line.StartsWith("ok=")) int.TryParse(line.Substring(3), out evidence.nativeLoadSucceeded);
                if (line.StartsWith("fail=")) int.TryParse(line.Substring(5), out evidence.nativeLoadFailed);
            }

            evidence.pathCorrections.Add(new PathCorrection { incorrectPath = "csd/Plist_kapaiguaiwuLayer.csb", correctedPath = "csd/Plist/kapaiguaiwuLayer.csb" });
            evidence.pathCorrections.Add(new PathCorrection { incorrectPath = "csd/zhuangbeiyangcheng_yijianduihuan.csb", correctedPath = "csd/zhuangbeiyangcheng/yijianduihuan.csb" });
            evidence.pathCorrections.Add(new PathCorrection { incorrectPath = "csd/zhuangbeiyangcheng_yijianshengxing.csb", correctedPath = "csd/zhuangbeiyangcheng/yijianshengxing.csb" });
            evidence.pathCorrections.Add(new PathCorrection { incorrectPath = "csd/zhuangbeiyangcheng_zhuangbeiyangcheng.csb", correctedPath = "csd/zhuangbeiyangcheng/zhuangbeiyangcheng.csb" });

            string luaRoot = Path.Combine(workspace, "client", "ProjectX", "src");
            foreach (string sourceFile in Directory.GetFiles(overlay, RecoveryPrefix + "*.json", SearchOption.TopDirectoryOnly).OrderBy(path => path))
            {
                string targetFile = Path.Combine(rawRoot, Path.GetFileName(sourceFile));
                File.Copy(sourceFile, targetFile, true);
                evidence.rawFiles.Add(RelativeToWorkspace(targetFile));
                JObject document = JObject.Parse(File.ReadAllText(sourceFile));
                string source = document.Value<string>("source");
                string csbFullPath = Path.Combine(workspace, "client", "ProjectX", "res", source.Replace('/', Path.DirectorySeparatorChar));
                Flatten(document["root"], source, csbFullPath, targetFile, luaRoot, evidence.entries);
            }
            evidence.recoveredNodes = evidence.entries.Count;
            if (evidence.entries.Count != 6)
                evidence.errors.Add("Expected six recovered containers, found " + evidence.entries.Count + ".");
            return evidence;
        }

        private static void Flatten(JToken node, string source, string csbFullPath, string nativeFile, string luaRoot, List<CocosUiScrollPagingEntry> entries)
        {
            if (node == null) return;
            string className = node.Value<string>("className") ?? string.Empty;
            if (className == "ccui.ListView" || className == "ccui.ScrollView" || className == "ccui.PageView")
            {
                JToken behavior = node["containerBehavior"];
                JToken viewport = behavior?["viewportSize"];
                JToken inner = behavior?["innerContainerSize"];
                JToken initial = behavior?["innerContainerPosition"];
                JToken boundary = behavior?["boundary"];
                string nodePath = node.Value<string>("path");
                string nodeName = nodePath.Split('/').Last();
                CocosUiScrollPagingEntry entry = new CocosUiScrollPagingEntry
                {
                    source = source,
                    sourceSha256 = Sha256(csbFullPath),
                    prefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/" + Sanitize(source) + ".prefab",
                    nodePath = nodePath,
                    className = className,
                    direction = Int(behavior, "direction"),
                    viewportWidth = Float(viewport, "w"), viewportHeight = Float(viewport, "h"),
                    innerWidth = Float(inner, "w"), innerHeight = Float(inner, "h"),
                    initialX = Float(initial, "x"), initialY = Float(initial, "y"),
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
                    nativeDumpPath = RelativeToWorkspace(nativeFile), nativeDumpSha256 = Sha256(nativeFile)
                };
                entry.csbLuaReferences.AddRange(FindLuaReferences(luaRoot, new Regex("[\\\"']" + Regex.Escape(source) + "[\\\"']", RegexOptions.IgnoreCase)));
                entry.nodeLuaReferences.AddRange(FindLuaReferences(luaRoot, new Regex("getChildByName\\s*\\(\\s*[\\\"']" + Regex.Escape(nodeName) + "[\\\"']", RegexOptions.IgnoreCase)));
                HashSet<string> csbFiles = new HashSet<string>(entry.csbLuaReferences.Select(reference => reference.file), StringComparer.OrdinalIgnoreCase);
                entry.completeLuaChainReferences.AddRange(entry.nodeLuaReferences.Where(reference => csbFiles.Contains(reference.file)));
                entries.Add(entry);
            }
            foreach (JToken child in node["children"] ?? new JArray())
                Flatten(child, source, csbFullPath, nativeFile, luaRoot, entries);
        }

        private static List<CocosUiSourceReference> FindLuaReferences(string luaRoot, Regex regex)
        {
            List<CocosUiSourceReference> result = new List<CocosUiSourceReference>();
            foreach (string file in Directory.GetFiles(luaRoot, "*.lua", SearchOption.AllDirectories))
            {
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (regex.IsMatch(lines[i]))
                        result.Add(new CocosUiSourceReference { file = RelativeToWorkspace(file), line = i + 1, text = lines[i].Trim() });
            }
            return result;
        }

        private static void VerifyAllPrefabs(BuildReport report)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/ProjectX/GeneratedPrefabs/CocosUi" }))
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                report.scrollRects += prefab.GetComponentsInChildren<ScrollRect>(true).Length;
                report.pageControllers += prefab.GetComponentsInChildren<CocosUiPageController>(true).Length;
                report.rectMasks += prefab.GetComponentsInChildren<RectMask2D>(true).Length;
                report.metadataNodes += prefab.GetComponentsInChildren<CocosNodeMetadata>(true).Length;
            }
        }

        private static void BuildScene(List<CocosUiScrollPagingEntry> entries)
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

            GameObject root = new GameObject("CocosUiScrollPagingRecoveryAcceptance", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiScrollPagingNodeMatrixAcceptance));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            Text title = CreateText(root.transform, "RECOVERED NESTED-PATH SCROLL NODES", font, 42, new Vector2(0f, 420f), new Vector2(1800f, 90f), Color.white);
            Text status = CreateText(root.transform, "READY  4 CSB / 6 NODES", font, 34, new Vector2(0f, 290f), new Vector2(1800f, 80f), new Color(1f, .75f, .2f));
            Text details = CreateText(root.transform, "Fresh native CSLoader evidence only. No business data.", font, 25, new Vector2(0f, 120f), new Vector2(1700f, 240f), new Color(.55f, .9f, 1f));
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
            runner.expectedNodeCount = 6;
            runner.outputSubdirectory = OutputSubdirectory;
            runner.runtimeReportFileName = "cocos_scroll_paging_recovery_runtime_report.json";
            runner.screenshotPrefix = "CocosUiScrollPagingRecovery";
            foreach (CocosUiScrollPagingEntry entry in entries)
                runner.cases.Add(ToCase(entry));
            title.transform.SetAsLastSibling();
            status.transform.SetAsLastSibling();
            details.transform.SetAsLastSibling();
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static CocosUiScrollPagingNodeMatrixCase ToCase(CocosUiScrollPagingEntry entry)
        {
            return new CocosUiScrollPagingNodeMatrixCase
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(entry.prefabPath), prefabPath = entry.prefabPath,
                source = entry.source, nodePath = entry.nodePath, className = entry.className, direction = entry.direction,
                viewportSize = new Vector2(entry.viewportWidth, entry.viewportHeight), innerSize = new Vector2(entry.innerWidth, entry.innerHeight),
                initialPosition = new Vector2(entry.initialX, entry.initialY), minBoundary = new Vector2(entry.minX, entry.minY),
                maxBoundary = new Vector2(entry.maxX, entry.maxY), touchEnabled = entry.touchEnabled, bounceEnabled = entry.bounceEnabled,
                inertiaEnabled = entry.inertiaEnabled, clippingEnabled = entry.clippingEnabled, itemCount = entry.itemCount,
                currentPageIndex = entry.currentPageIndex
            };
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

        private static string WorkspaceRoot() { return Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../")); }
        private static string RelativeToWorkspace(string path)
        {
            string root = WorkspaceRoot().TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return path.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? path.Substring(root.Length).Replace('\\', '/') : path.Replace('\\', '/');
        }
        private static string Sanitize(string source) { return source.Replace(".csb", string.Empty).Replace('/', '_').Replace('\\', '_'); }
        private static string Key(string prefabPath, string nodePath) { return prefabPath.Replace('\\', '/') + "::" + nodePath; }
        private static int Int(JToken token, string name, int fallback = 0) { return token?[name] != null && token[name].Type != JTokenType.Null ? token[name].Value<int>() : fallback; }
        private static float Float(JToken token, string name, float fallback = 0f) { return token?[name] != null && token[name].Type != JTokenType.Null ? token[name].Value<float>() : fallback; }
        private static bool Bool(JToken token, string name, bool fallback = false) { return token?[name] != null && token[name].Type != JTokenType.Null ? token[name].Value<bool>() : fallback; }
        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
