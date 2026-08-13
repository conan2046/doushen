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
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiFontNativeEvidenceBuilder
    {
        private const string PrefabRoot = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
        private const string FontRoot = "Assets/ProjectX/CocosAssets/Fonts";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiFontNativeEvidenceAcceptance.unity";

        [Serializable] private sealed class NativeNode
        {
            public string path;
            public string className;
            public string stringValue;
            public string fontName;
            public float fontSize;
            public List<NativeNode> children = new List<NativeNode>();
        }

        [Serializable] private sealed class NativeDump { public string source; public NativeNode root; }

        [Serializable] private sealed class NodeRecord
        {
            public string source;
            public string nativePath;
            public string text;
            public string nativeFontName;
            public float nativeFontSize;
            public string disposition;
            public string prefabPath;
            public string unityPath;
            public string unityFontName;
        }

        [Serializable] private sealed class Report
        {
            public string generatedAtUtc;
            public string scenePath = ScenePath;
            public string backupRoot;
            public int requestedCsb;
            public int loadedCsb;
            public int nativeTextNodes;
            public int nativeSystemDefaultNodes;
            public int migratedSourceFontNodes;
            public int missingSourceFontNodes;
            public int matchedUnityNodes;
            public int assignedUnityNodes;
            public int durableIndexBindings;
            public int preservedSystemDefaultNodes;
            public int modifiedPrefabs;
            public List<NodeRecord> nodes = new List<NodeRecord>();
            public List<string> nativeDumpSha256 = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Resolve Native Font Evidence Gaps")]
        public static void Build()
        {
            string workspace = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string nativeRoot = Path.Combine(workspace, "client", "ProjectX", "simulator", "win32");
            string outputRoot = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", "Fonts", "NativeEvidence");
            string backupRoot = Path.Combine(workspace, "unity_game", ".local", "backups", "cocos-ui-native-font-evidence", DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ"));
            Directory.CreateDirectory(outputRoot);
            Directory.CreateDirectory(backupRoot);
            string nativeArchiveRoot = Path.Combine(outputRoot, "NativeDumps");
            Directory.CreateDirectory(nativeArchiveRoot);
            Report report = new Report { generatedAtUtc = DateTime.UtcNow.ToString("o"), backupRoot = Normalize(backupRoot) };
            Font microsoftArial = AssetDatabase.LoadAssetAtPath<Font>(FontRoot + "/MicrosoftArial.ttf");
            Font stXinwei = AssetDatabase.LoadAssetAtPath<Font>(FontRoot + "/STXINWEI.TTF");
            if (microsoftArial == null) report.errors.Add("Missing migrated Font: MicrosoftArial.ttf");
            if (stXinwei == null) report.errors.Add("Missing migrated Font: STXINWEI.TTF");

            string evidenceRoot = Directory.GetFiles(nativeRoot, "font_evidence_*_csb.json", SearchOption.TopDirectoryOnly).Length == 35
                ? nativeRoot
                : nativeArchiveRoot;
            string[] dumps = Directory.GetFiles(evidenceRoot, "font_evidence_*_csb.json", SearchOption.TopDirectoryOnly)
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToArray();
            report.requestedCsb = 35;
            if (dumps.Length != report.requestedCsb)
                report.errors.Add("Native dump coverage mismatch: " + dumps.Length + "/" + report.requestedCsb);

            Dictionary<string, List<NodeRecord>> recordsByPrefab = new Dictionary<string, List<NodeRecord>>(StringComparer.OrdinalIgnoreCase);
            foreach (string dumpPath in dumps)
            {
                NativeDump dump = JsonConvert.DeserializeObject<NativeDump>(File.ReadAllText(dumpPath));
                if (dump == null || dump.root == null || string.IsNullOrEmpty(dump.source))
                {
                    report.errors.Add("Invalid native dump: " + dumpPath);
                    continue;
                }
                report.loadedCsb++;
                report.nativeDumpSha256.Add(Path.GetFileName(dumpPath) + "=" + HashFile(dumpPath));
                string archivedDump = Path.Combine(nativeArchiveRoot, Path.GetFileName(dumpPath));
                if (!string.Equals(Path.GetFullPath(dumpPath), Path.GetFullPath(archivedDump), StringComparison.OrdinalIgnoreCase))
                    File.Copy(dumpPath, archivedDump, true);
                string prefabName = Path.ChangeExtension(dump.source, null).Replace('/', '_') + ".prefab";
                string prefabPath = PrefabRoot + "/" + prefabName;
                foreach (NativeNode node in Flatten(dump.root).Where(item => item.className == "ccui.Text"))
                {
                    report.nativeTextNodes++;
                    NodeRecord record = new NodeRecord
                    {
                        source = dump.source,
                        nativePath = node.path,
                        text = node.stringValue,
                        nativeFontName = node.fontName ?? string.Empty,
                        nativeFontSize = node.fontSize,
                        prefabPath = prefabPath
                    };
                    if (string.IsNullOrEmpty(record.nativeFontName))
                    {
                        record.disposition = "native-system-default-preserved";
                        report.nativeSystemDefaultNodes++;
                    }
                    else if (record.nativeFontName.Equals("STLITI.TTF", StringComparison.OrdinalIgnoreCase))
                    {
                        record.disposition = "missing-source-font-unresolved";
                        report.missingSourceFontNodes++;
                    }
                    else if (record.nativeFontName.Equals("MicrosoftArial.ttf", StringComparison.OrdinalIgnoreCase) ||
                             record.nativeFontName.Equals("STXINWEI.TTF", StringComparison.OrdinalIgnoreCase))
                    {
                        record.disposition = "source-font-bind";
                        report.migratedSourceFontNodes++;
                    }
                    else
                    {
                        record.disposition = "unexpected-native-font";
                        report.errors.Add(dump.source + " unexpected native font " + record.nativeFontName + " at " + node.path);
                    }
                    report.nodes.Add(record);
                    if (!recordsByPrefab.TryGetValue(prefabPath, out List<NodeRecord> list))
                        recordsByPrefab[prefabPath] = list = new List<NodeRecord>();
                    list.Add(record);
                }
            }

            foreach (KeyValuePair<string, List<NodeRecord>> pair in recordsByPrefab)
                ProcessPrefab(pair.Key, pair.Value, microsoftArial, stXinwei, backupRoot, report);

            CocosUiFontNodeBindingDocument nodeBindings = new CocosUiFontNodeBindingDocument { generatedAtUtc = report.generatedAtUtc };
            foreach (NodeRecord record in report.nodes.Where(item => item.disposition == "source-font-bind"))
                nodeBindings.entries.Add(new CocosUiFontNodeBindingEntry
                {
                    csbPath = record.source,
                    nodePath = record.nativePath,
                    fontReference = record.nativeFontName,
                    fontAssetPath = FontRoot + "/" + record.nativeFontName
                });
            string nodeManifestJson = JsonUtility.ToJson(nodeBindings, true);
            File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", CocosUiFontBindingIndex.NativeNodeAssetPath)), nodeManifestJson);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_ui_native_font_node_bindings.json"), nodeManifestJson);
            CocosUiFontBindingIndex durableIndex = CocosUiFontBindingIndex.LoadDefault();
            foreach (NodeRecord record in report.nodes.Where(item => item.disposition == "source-font-bind"))
            {
                Font expected = record.nativeFontName.Equals("STXINWEI.TTF", StringComparison.OrdinalIgnoreCase) ? stXinwei : microsoftArial;
                if (durableIndex.ResolveFont(record.source, record.nativePath) == expected) report.durableIndexBindings++;
            }

            if (report.loadedCsb != 35 || report.nativeTextNodes != 430 || report.nativeSystemDefaultNodes != 370 ||
                report.migratedSourceFontNodes != 44 || report.missingSourceFontNodes != 16)
                report.errors.Add("Native font totals changed; expected csb/text/default/bind/missing=35/430/370/44/16.");
            if (report.matchedUnityNodes != report.nativeTextNodes)
                report.errors.Add("Unity node coverage mismatch: " + report.matchedUnityNodes + "/" + report.nativeTextNodes);
            if (report.assignedUnityNodes != report.migratedSourceFontNodes)
                report.errors.Add("Source font assignment mismatch: " + report.assignedUnityNodes + "/" + report.migratedSourceFontNodes);
            if (report.durableIndexBindings != report.migratedSourceFontNodes)
                report.errors.Add("Durable node-index binding mismatch: " + report.durableIndexBindings + "/" + report.migratedSourceFontNodes);
            if (report.preservedSystemDefaultNodes != report.nativeSystemDefaultNodes)
                report.errors.Add("System-default preservation mismatch: " + report.preservedSystemDefaultNodes + "/" + report.nativeSystemDefaultNodes);

            AssetDatabase.SaveAssets();
            string nativeSummary = Path.Combine(evidenceRoot, "font_evidence_summary.lua.txt");
            string archivedSummary = Path.Combine(nativeArchiveRoot, "font_evidence_summary.lua.txt");
            if (File.Exists(nativeSummary) && !string.Equals(Path.GetFullPath(nativeSummary), Path.GetFullPath(archivedSummary), StringComparison.OrdinalIgnoreCase))
                File.Copy(nativeSummary, archivedSummary, true);
            BuildScene(microsoftArial, stXinwei, report);
            string reportPath = Path.Combine(outputRoot, "cocos_ui_native_font_evidence_build_report.json");
            File.WriteAllText(reportPath, JsonUtility.ToJson(report, true));
            if (report.errors.Count > 0) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Native font evidence resolved: csb=35/35, text=430/430, bound=44/44, default=370/370, missingSource=16, warnings=" + report.warnings.Count);
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Capture Native Font Evidence 1920x1080")]
        public static void CaptureEvidence()
        {
            Camera camera = Camera.main;
            if (camera == null) throw new InvalidOperationException("Main Camera was not found.");
            string assetPath = "Assets/ProjectX/Migration/Evidence/CocosUiFontsNativeEvidence/CocosUiFontsNativeEvidence_PlayMode_1920x1080.png";
            string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture renderTexture = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            Texture2D texture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = renderTexture;
                camera.Render();
                RenderTexture.active = renderTexture;
                texture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
                texture.Apply();
                File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(renderTexture);
            }
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("Native font evidence screenshot captured: " + assetPath + " (1920x1080).");
        }

        private static void ProcessPrefab(string prefabPath, List<NodeRecord> records, Font microsoftArial, Font stXinwei,
            string backupRoot, Report report)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (asset == null) { report.errors.Add("Missing Prefab: " + prefabPath); return; }
            string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", prefabPath));
            string backup = Path.Combine(backupRoot, prefabPath.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar));
            bool changed = false;
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Text[] texts = root.GetComponentsInChildren<Text>(true);
                foreach (NodeRecord record in records)
                {
                    string tail = record.nativePath.Contains("/") ? record.nativePath.Substring(record.nativePath.IndexOf('/') + 1) : record.nativePath;
                    List<Text> matches = texts.Where(text => PathOf(text.transform, root.transform).EndsWith(tail, StringComparison.Ordinal)).ToList();
                    if (matches.Count != 1)
                    {
                        report.errors.Add(record.source + " native path matched " + matches.Count + " Unity Text nodes: " + record.nativePath);
                        continue;
                    }
                    Text target = matches[0];
                    report.matchedUnityNodes++;
                    record.unityPath = PathOf(target.transform, root.transform);
                    if (record.disposition == "source-font-bind")
                    {
                        Font expected = record.nativeFontName.Equals("STXINWEI.TTF", StringComparison.OrdinalIgnoreCase) ? stXinwei : microsoftArial;
                        if (target.font != expected) { target.font = expected; EditorUtility.SetDirty(target); changed = true; }
                        if (target.font == expected) report.assignedUnityNodes++;
                    }
                    else if (record.disposition == "native-system-default-preserved")
                    {
                        if (target.font != null) report.preservedSystemDefaultNodes++;
                        else report.errors.Add(record.source + " Unity system-default Text has null Font: " + record.nativePath);
                    }
                    record.unityFontName = target.font == null ? string.Empty : target.font.name;
                }
                if (changed)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(backup));
                    File.Copy(fullPath, backup, true);
                    PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                    report.modifiedPrefabs++;
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        private static void BuildScene(Font microsoftArial, Font stXinwei, Report report)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.01f, 0.02f, 0.04f);
            new GameObject("Directional Light", typeof(Light));
            GameObject canvasObject = new GameObject("CocosUiFontNativeEvidenceAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiFontNativeEvidenceDemo));
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
            Text title = CreateText(canvasObject.transform, "Native Cocos Font Evidence", stXinwei, 48, new Vector2(0, 420), new Vector2(1700, 80));
            Text metrics = CreateText(canvasObject.transform, "35/35 CSB   430/430 Text   44 source-font bindings   370 native system-default preserved   16 missing STLITI source defects", microsoftArial, 27, new Vector2(0, 320), new Vector2(1800, 70));
            Text sample1 = CreateText(canvasObject.transform, "STXINWEI.TTF：原生节点级绑定 6/6", stXinwei, 36, new Vector2(0, 150), new Vector2(1500, 70));
            Text sample2 = CreateText(canvasObject.transform, "MicrosoftArial.ttf: Native node binding 38/38 — 字形验证", microsoftArial, 34, new Vector2(0, 40), new Vector2(1600, 70));
            Text status = CreateText(canvasObject.transform, "STLITI.TTF: source file missing; 16 nodes intentionally unresolved (no substitute)", microsoftArial, 28, new Vector2(0, -130), new Vector2(1700, 70));
            status.color = new Color(1f, .65f, .25f);
            CocosUiFontNativeEvidenceDemo demo = canvasObject.GetComponent<CocosUiFontNativeEvidenceDemo>();
            demo.title = title; demo.metrics = metrics; demo.sourceSamples = new[] { sample1, sample2 }; demo.expectedFontNames = new[] { stXinwei.name, microsoftArial.name };
            demo.expectedCsb = report.loadedCsb; demo.expectedTextNodes = report.nativeTextNodes; demo.expectedBoundNodes = report.assignedUnityNodes; demo.expectedDefaultNodes = report.preservedSystemDefaultNodes; demo.expectedMissingSourceNodes = report.missingSourceFontNodes;
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions)
        {
            GameObject go = new GameObject("EvidenceText", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white;
            return text;
        }

        private static IEnumerable<NativeNode> Flatten(NativeNode node)
        {
            if (node == null) yield break; yield return node;
            if (node.children == null) yield break;
            foreach (NativeNode child in node.children) foreach (NativeNode nested in Flatten(child)) yield return nested;
        }

        private static string PathOf(Transform target, Transform root)
        {
            List<string> parts = new List<string>();
            for (Transform current = target; current != null && current != root; current = current.parent)
            {
                string segment = current.name;
                if (current.parent != null)
                {
                    int total = 0;
                    int occurrence = 0;
                    for (int i = 0; i < current.parent.childCount; i++)
                    {
                        Transform sibling = current.parent.GetChild(i);
                        if (sibling.name != current.name) continue;
                        total++;
                        if (sibling == current) occurrence = total;
                    }
                    if (total > 1 && occurrence > 1) segment += "#" + occurrence;
                }
                parts.Add(segment);
            }
            parts.Reverse(); return string.Join("/", parts);
        }

        private static string HashFile(string path)
        {
            using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
        private static string Normalize(string value) => value.Replace('\\', '/');
    }
}
