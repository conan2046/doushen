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
    public static class ProjectXLuaFirstInterfaceAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXLuaFirstInterfaceAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXLuaFirstInterfaceAcceptance.prefab";

        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc;
            public bool success;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string dependencyMatrixPath;
            public string dependencyMatrixSha256;
            public string importManifestPath;
            public string importManifestSha256;
            public string xluaTag;
            public string xluaCommit;
            public string xluaRuntime;
            public int auditedLuaFiles;
            public int literalRequireEdges;
            public int dynamicRequireCalls;
            public int cppExportModules;
            public int importedFiles;
            public int nativePlugins;
            public int originalLuaFiles;
            public string originalLuaModule;
            public string originalLuaSha256;
            public string csbPath;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/xLua Compatibility/Build First Interface Acceptance")]
        public static void Build()
        {
            string dependencyPath = FullGeneratedPath("LuaCompatibility/DependencyAudit/projectx_xlua_dependency_matrix.json");
            string importPath = FullGeneratedPath("LuaCompatibility/Import/projectx_xlua_import_manifest.json");
            var report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                dependencyMatrixPath = dependencyPath.Replace('\\', '/'),
                importManifestPath = importPath.Replace('\\', '/'),
                dependencyMatrixSha256 = File.Exists(dependencyPath) ? Sha256(dependencyPath) : string.Empty,
                importManifestSha256 = File.Exists(importPath) ? Sha256(importPath) : string.Empty,
            };
            if (!File.Exists(dependencyPath)) report.errors.Add("Dependency matrix missing.");
            if (!File.Exists(importPath)) report.errors.Add("Import manifest missing.");
            if (report.errors.Count == 0)
            {
                ReadDependencyMatrix(report, JObject.Parse(File.ReadAllText(dependencyPath, Encoding.UTF8)));
                ReadImportManifest(report, JObject.Parse(File.ReadAllText(importPath, Encoding.UTF8)));
            }
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232)
                report.errors.Add("Authoritative Cocos UI registry missing or changed.");
            if (registry != null && !registry.TryGetPrefab("csd/tililingquLayer.csb", out GameObject prefab))
                report.errors.Add("tililingquLayer prefab mapping missing.");
            if (report.errors.Count == 0)
                BuildScene(registry, report);
            report.success = report.errors.Count == 0 && report.warnings.Count == 0;
            WriteReport(report);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!report.success)
                throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("xLua first interface acceptance built: Lua files=538, requires=291, dynamic=46, C++ exports=45, imported=116, original Lua=7, native plugins=9, errors=0, warnings=0.");
        }

        private static void ReadDependencyMatrix(BuildReport report, JObject root)
        {
            JObject summary = (JObject)root["summary"];
            JObject selected = (JObject)root["selected_module"];
            report.auditedLuaFiles = (int)summary["lua_files"];
            report.literalRequireEdges = (int)summary["literal_require_edges"];
            report.dynamicRequireCalls = (int)summary["dynamic_require_calls"];
            report.cppExportModules = (int)summary["cpp_export_modules"];
            report.originalLuaModule = (string)selected["module"];
            report.originalLuaSha256 = (string)selected["sha256"];
            report.csbPath = (string)selected["csb_paths"][0];
            if (report.auditedLuaFiles != 538 || report.literalRequireEdges != 291 ||
                report.dynamicRequireCalls != 46 || report.cppExportModules != 45)
                report.errors.Add("Lua dependency baseline changed; rerun strict audit before building.");
            if (report.originalLuaModule != "View.WelfareActivity.ReceiveTiliUI" ||
                report.csbPath != "csd/tililingquLayer.csb" ||
                selected["literal_requires"].HasValues || selected["dynamic_requires"].HasValues ||
                selected["protocol_references"].HasValues || selected["config_access_references"].HasValues ||
                selected["config_path_references"].HasValues)
                report.errors.Add("First-interface source boundary changed.");
            if (((JArray)root["strict_failures"]).Count != 0)
                report.errors.Add("Dependency audit contains strict failures.");
        }

        private static void ReadImportManifest(BuildReport report, JObject root)
        {
            JObject xlua = (JObject)root["xlua"];
            JArray files = (JArray)root["files"];
            report.xluaTag = (string)xlua["tag"];
            report.xluaCommit = (string)xlua["commit"];
            report.xluaRuntime = (string)xlua["runtime"];
            report.importedFiles = files.Count;
            report.nativePlugins = 0;
            report.originalLuaFiles = 0;
            foreach (JObject item in files)
            {
                string kind = (string)item["kind"];
                if (kind == "xlua-native-plugin") report.nativePlugins++;
                if (kind == "original-lua-allowlist") report.originalLuaFiles++;
                string destination = (string)item["destination"];
                if ((bool?)item["copy_verified"] != true || !File.Exists(destination) ||
                    !string.Equals(Sha256(destination), (string)item["destination_sha256"], StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals((string)item["source_sha256"], (string)item["destination_sha256"], StringComparison.OrdinalIgnoreCase))
                    report.errors.Add("Imported file missing or drifted: " + destination);
            }
            if (report.xluaTag != "v2.1.16" || report.xluaCommit != "e961a93675468fb402acbe34e42d4f559c89fc46" ||
                report.importedFiles != 116 || report.nativePlugins != 9 || report.originalLuaFiles != 7)
                report.errors.Add("Pinned xLua import coverage changed.");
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

            GameObject root = new GameObject(
                "ProjectXLuaFirstInterfaceAcceptance",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster),
                typeof(CocosUiCompatibilityRuntime), typeof(ProjectXLuaRuntime), typeof(ProjectXLuaFirstInterfaceAcceptance));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1334, 750);
            scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");

            CreatePanel(root.transform, Vector2.zero, new Vector2(1260, 670), new Color(.04f, .07f, .12f, .98f));
            CreateText(root.transform, "xLua FIRST ORIGINAL INTERFACE", font, 34, new Vector2(350, 270), new Vector2(590, 60), Color.white);
            Text status = CreateText(root.transform, "READY", font, 25, new Vector2(350, 185), new Vector2(590, 50), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "fresh xLua runtime evidence pending", font, 18, new Vector2(350, 0), new Vector2(590, 280), new Color(.6f, .9f, 1));
            CreateText(root.transform, "ORIGINAL LUA + REAL PREFAB | NO PROTOCOL | NO BUSINESS DATA", font, 15, new Vector2(350, -280), new Vector2(620, 40), new Color(1, .62f, .35f));
            CreateText(root.transform, "csd/tililingquLayer.csb", font, 17, new Vector2(-405, 270), new Vector2(430, 42), new Color(.85f, .92f, 1));

            RectTransform previewHost = CreateHost(root.transform, "LuaPreviewHost", new Vector2(-405, -25), new Vector2(430, 520));
            RectTransform testHost = CreateHost(root.transform, "LuaTestHost", new Vector2(0, -1800), new Vector2(100, 100));
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>();
            compatibility.Initialize(registry, null);
            ProjectXLuaFirstInterfaceAcceptance runner = root.GetComponent<ProjectXLuaFirstInterfaceAcceptance>();
            runner.compatibility = compatibility;
            runner.luaRuntime = root.GetComponent<ProjectXLuaRuntime>();
            runner.captureCamera = camera;
            runner.previewHost = previewHost;
            runner.testHost = testHost;
            runner.status = status;
            runner.details = details;
            runner.dependencyMatrixSha256 = report.dependencyMatrixSha256;
            runner.importManifestSha256 = report.importManifestSha256;
            runner.originalLuaSha256 = report.originalLuaSha256;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static RectTransform CreateHost(Transform parent, string name, Vector2 position, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static GameObject CreatePanel(Transform parent, Vector2 position, Vector2 size, Color color)
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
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

        private static string FullGeneratedPath(string relative)
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated", relative));
        }

        private static void WriteReport(BuildReport report)
        {
            string directory = FullGeneratedPath("LuaCompatibility/Build");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "projectx_xlua_first_interface_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
