using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXLuaNodeInitAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXLuaNodeInitAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaNodeInitAcceptance.prefab";

        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc;
            public bool success;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string selectionReportSha256;
            public string dependencyMatrixSha256;
            public string importManifestSha256;
            public int selectedModules;
            public int expectedRuntimeNodeLookups;
            public int importedFiles;
            public int originalLuaFiles;
            public int nativePlugins;
            public List<string> modules = new List<string>();
            public List<string> csbPaths = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/xLua Compatibility/Build Node Init Acceptance")]
        public static void Build()
        {
            string selectionPath = Generated("LuaCompatibility/NodeInit/projectx_xlua_node_init_selection.json");
            string dependencyPath = Generated("LuaCompatibility/DependencyAudit/projectx_xlua_dependency_matrix.json");
            string manifestPath = Generated("LuaCompatibility/Import/projectx_xlua_import_manifest.json");
            var report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                selectionReportSha256 = ExistsSha(selectionPath),
                dependencyMatrixSha256 = ExistsSha(dependencyPath),
                importManifestSha256 = ExistsSha(manifestPath),
            };
            if (!File.Exists(selectionPath)) report.errors.Add("Node Init selection report missing.");
            if (!File.Exists(dependencyPath)) report.errors.Add("Dependency matrix missing.");
            if (!File.Exists(manifestPath)) report.errors.Add("Import manifest missing.");
            if (report.errors.Count == 0)
            {
                ReadSelection(report, JObject.Parse(File.ReadAllText(selectionPath, Encoding.UTF8)));
                ReadManifest(report, JObject.Parse(File.ReadAllText(manifestPath, Encoding.UTF8)));
            }
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232)
                report.errors.Add("Authoritative Cocos UI registry missing or changed.");
            if (registry != null)
                foreach (string csb in report.csbPaths)
                    if (!registry.TryGetPrefab(csb, out GameObject unused)) report.errors.Add("Prefab mapping missing: " + csb);
            if (report.errors.Count == 0) BuildScene(registry, report);
            report.success = report.errors.Count == 0 && report.warnings.Count == 0;
            WriteReport(report);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("xLua Node Init built: modules=1, original node lookups=18, imported Lua=5, rejected source defect=1, errors=0, warnings=0.");
        }

        private static void ReadSelection(BuildReport report, JObject root)
        {
            report.selectedModules = (int)root["selected_count"];
            report.expectedRuntimeNodeLookups = (int)root["expected_runtime_node_lookups"];
            if (((JArray)root["strict_failures"]).Count != 0 || report.selectedModules != 1 || report.expectedRuntimeNodeLookups != 18 || ((JArray)root["rejected_modules"]).Count != 1)
                report.errors.Add("Node Init strict selection changed.");
            if (!string.Equals((string)root["dependency_matrix_sha256"], report.dependencyMatrixSha256, StringComparison.OrdinalIgnoreCase))
                report.errors.Add("Dependency matrix changed after Node Init selection.");
            foreach (JObject item in (JArray)root["selected_modules"])
            {
                report.modules.Add((string)item["module"]);
                report.csbPaths.Add((string)item["csb"]);
                foreach (JProperty check in ((JObject)item["checks"]).Properties())
                    if (!(bool)check.Value) report.errors.Add((string)item["module"] + " failed " + check.Name);
            }
        }

        private static void ReadManifest(BuildReport report, JObject root)
        {
            var allowlist = new HashSet<string>(StringComparer.Ordinal);
            foreach (JObject item in (JArray)root["original_lua_allowlist"])
                allowlist.Add((string)item["module"]);
            JArray files = (JArray)root["files"];
            report.importedFiles = files.Count;
            foreach (JObject item in files)
            {
                string kind = (string)item["kind"];
                if (kind == "original-lua-allowlist") report.originalLuaFiles++;
                if (kind == "xlua-native-plugin") report.nativePlugins++;
                string destination = (string)item["destination"];
                if ((bool?)item["copy_verified"] != true || !File.Exists(destination) ||
                    !string.Equals(Sha256(destination), (string)item["destination_sha256"], StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals((string)item["source_sha256"], (string)item["destination_sha256"], StringComparison.OrdinalIgnoreCase))
                    report.errors.Add("Imported file missing or drifted: " + destination);
            }
            foreach (string module in report.modules)
                if (!allowlist.Contains(module)) report.errors.Add("Selected Lua absent from allowlist: " + module);
            if (report.importedFiles != 116 || report.originalLuaFiles != 7 || report.nativePlugins != 9)
                report.errors.Add("Pinned import coverage changed.");
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry, BuildReport report)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.012f, .024f, .045f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            GameObject root = new GameObject("ProjectXLuaNodeInitAcceptance", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime),
                typeof(ProjectXLuaRuntime), typeof(ProjectXLuaNodeInitAcceptance));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1334, 750);
            scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            Panel(root.transform, Vector2.zero, new Vector2(1260, 680), new Color(.04f, .07f, .12f, .98f));
            Text status = Label(root.transform, "READY", font, 26, new Vector2(0, 280), new Vector2(1100, 55), new Color(1, .78f, .25f));
            Label(root.transform, "CultivateJiBanUI | source loop resolves shuxing_1..4", font, 19, new Vector2(0, 215), new Vector2(900, 42), Color.white);
            RectTransform host1 = Host(root.transform, "JiBanPreviewHost", new Vector2(0, 25), new Vector2(850, 350));
            RectTransform testHost = Host(root.transform, "TestHost", new Vector2(0, -1800), new Vector2(100, 100));
            Text details = Label(root.transform, "fresh source-owned node query evidence pending", font, 18,
                new Vector2(0, -225), new Vector2(1120, 120), new Color(.6f, .9f, 1));
            Label(root.transform, "CONSTRUCTOR-REACHABLE METHODS ONLY | UNREACHABLE PROTOCOL METHOD ISOLATED", font, 15,
                new Vector2(0, -310), new Vector2(1120, 35), new Color(1, .62f, .35f));
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>();
            compatibility.Initialize(registry, null);
            ProjectXLuaNodeInitAcceptance runner = root.GetComponent<ProjectXLuaNodeInitAcceptance>();
            runner.compatibility = compatibility;
            runner.luaRuntime = root.GetComponent<ProjectXLuaRuntime>();
            runner.captureCamera = camera;
            runner.previewHost1 = host1;
            runner.testHost = testHost;
            runner.status = status;
            runner.details = details;
            runner.selectionReportSha256 = report.selectionReportSha256;
            runner.dependencyMatrixSha256 = report.dependencyMatrixSha256;
            runner.importManifestSha256 = report.importManifestSha256;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static RectTransform Host(Transform parent, string name, Vector2 position, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0, 0, 0, 0);
            return rect;
        }

        private static void Panel(Transform parent, Vector2 position, Vector2 size, Color color)
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = color;
        }

        private static Text Label(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color)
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

        private static string Generated(string relative) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated", relative));
        private static string ExistsSha(string path) => File.Exists(path) ? Sha256(path) : string.Empty;
        private static void WriteReport(BuildReport report)
        {
            string directory = Generated("LuaCompatibility/NodeInit");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "projectx_xlua_node_init_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }
        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
