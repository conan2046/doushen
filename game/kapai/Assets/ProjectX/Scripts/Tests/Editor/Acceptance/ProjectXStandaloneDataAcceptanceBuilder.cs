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
    public static class ProjectXStandaloneDataAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXStandaloneDataAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXStandaloneDataAcceptance.prefab";

        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc;
            public bool success;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string sourceManifestSha256;
            public string validationReportSha256;
            public string publishReportSha256;
            public string catalogSha256;
            public string sourceLuaSha256;
            public string logicalTableId;
            public string targetUiIdentity;
            public int publishedTableCount;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Standalone Data/Build M2 Acceptance")]
        public static void Build()
        {
            string manifestPath = UnityPath("DataPipeline/SourceManifests/standalone_m2_frozen_sources.json");
            string validationPath = GeneratedPath("DataPipeline/standalone-dev-m2/validation_report.json");
            string publishPath = GeneratedPath("DataPipeline/standalone-dev-m2/publish_report.json");
            string catalogPath = Path.Combine(Application.streamingAssetsPath, "ProjectX/Data/standalone-dev/catalog.json");
            var report = new BuildReport { generatedAtUtc = DateTime.UtcNow.ToString("O") };
            foreach (string path in new[] { manifestPath, validationPath, publishPath, catalogPath })
                if (!File.Exists(path)) report.errors.Add("Required M2 artifact missing: " + path);
            if (report.errors.Count == 0)
            {
                JObject validation = JObject.Parse(File.ReadAllText(validationPath, Encoding.UTF8));
                JObject publish = JObject.Parse(File.ReadAllText(publishPath, Encoding.UTF8));
                JObject catalog = JObject.Parse(File.ReadAllText(catalogPath, Encoding.UTF8));
                report.sourceManifestSha256 = Sha256(manifestPath);
                report.validationReportSha256 = Sha256(validationPath);
                report.publishReportSha256 = Sha256(publishPath);
                report.catalogSha256 = Sha256(catalogPath);
                report.publishedTableCount = ((JArray)catalog["tables"]).Count;
                report.logicalTableId = (string)catalog["tables"][0]["logical_id"];
                report.sourceLuaSha256 = (string)catalog["tables"][0]["source_sha256"];
                report.targetUiIdentity = "Login.LoginUI";
                if ((bool?)validation["passed"] != true || validation["strict_failures"].HasValues ||
                    (bool?)publish["passed"] != true || publish["strict_failures"].HasValues)
                    report.errors.Add("M2 validation/publish gate is not clean.");
                if (report.publishedTableCount != 1 || report.logicalTableId != "standalone.login_defaults")
                    report.errors.Add("M2 published table scope changed.");
                if (!string.Equals(report.catalogSha256, (string)publish["catalog_sha256"], StringComparison.OrdinalIgnoreCase))
                    report.errors.Add("Published catalog SHA does not match publish report.");
            }
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative UI registry missing or changed.");
            if (report.errors.Count == 0) BuildScene(registry, report);
            report.success = report.errors.Count == 0 && report.warnings.Count == 0;
            string output = GeneratedPath("DataPipeline/standalone-dev-m2");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "unity_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("M2 standalone data acceptance built: tables=1, logical ID=standalone.login_defaults, errors=0, warnings=0.");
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
            GameObject root = new GameObject("ProjectXStandaloneDataAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(ProjectXLuaRuntime), typeof(ProjectXStandaloneDataAcceptance));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1334, 750);
            scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, new Vector2(1260, 670), new Color(.04f, .07f, .12f, .98f));
            CreateText(root.transform, "M2 STANDALONE DATA AUTHORITY", font, 34, new Vector2(0, 235), new Vector2(1100, 60), Color.white);
            Text status = CreateText(root.transform, "READY", font, 26, new Vector2(0, 115), new Vector2(1100, 55), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "fresh runtime evidence pending", font, 20, new Vector2(0, -45), new Vector2(1100, 220), new Color(.6f, .9f, 1));
            CreateText(root.transform, "SOURCE SHA → SCHEMA → CONTENT SHA → CATALOG → LUA/C# → LOCAL PROFILE", font, 16, new Vector2(0, -245), new Vector2(1150, 40), new Color(1, .62f, .35f));
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>();
            compatibility.Initialize(registry, null);
            ProjectXStandaloneDataAcceptance runner = root.GetComponent<ProjectXStandaloneDataAcceptance>();
            runner.compatibility = compatibility;
            runner.luaRuntime = root.GetComponent<ProjectXLuaRuntime>();
            runner.captureCamera = camera;
            runner.status = status;
            runner.details = details;
            runner.sourceManifestSha256 = report.sourceManifestSha256;
            runner.validationReportSha256 = report.validationReportSha256;
            runner.publishReportSha256 = report.publishReportSha256;
            runner.sourceLuaSha256 = report.sourceLuaSha256;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static void CreatePanel(Transform parent, Vector2 size, Color color)
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            go.GetComponent<Image>().color = color;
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

        private static string UnityPath(string relative) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../", relative));
        private static string GeneratedPath(string relative) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated", relative));
        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
