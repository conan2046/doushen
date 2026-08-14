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
    public static class CocosUiFiniteDynamicPathAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiFiniteDynamicPathAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiFiniteDynamicPathAcceptance.prefab";
        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc; public bool success; public string scenePath = ScenePath; public string prefabPath = PrefabPath;
            public string sourceManifestPath; public string sourceManifestSha256; public int candidateCalls; public int sourceProvenCalls;
            public int finiteNames; public int runtimeCases; public int sourceViews; public int unresolvedCalls;
            public List<string> errors = new List<string>(); public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Dynamic Compatibility/Build Finite Path Matrix")]
        public static void Build()
        {
            string manifestPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicPathClosure/cocos_ui_finite_dynamic_path_manifest.json"));
            JObject manifest = JObject.Parse(File.ReadAllText(manifestPath, Encoding.UTF8)); JObject summary = (JObject)manifest["summary"]; JArray jsonCases = (JArray)manifest["runtimeCases"];
            var report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"), sourceManifestPath = manifestPath.Replace('\\', '/'), sourceManifestSha256 = Sha256(manifestPath),
                candidateCalls = (int)summary["activeDynamicChildCalls"], sourceProvenCalls = (int)summary["sourceProvenFiniteCalls"], finiteNames = (int)summary["sourceProvenFiniteNames"],
                runtimeCases = (int)summary["uniqueRuntimeCases"], unresolvedCalls = (int)summary["proofStatusCounts"]["unresolved"]
            };
            var cases = new List<CocosUiFiniteDynamicPathCase>(); var sources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (JObject item in jsonCases)
            {
                string path = (string)item["nodePath"]; int slash = path.LastIndexOf('/');
                cases.Add(new CocosUiFiniteDynamicPathCase { csbPath = (string)item["csbPath"], parentPath = path.Substring(0, slash), nodePath = path, nodeName = (string)item["name"], className = (string)item["className"] });
                sources.Add((string)item["csbPath"]);
            }
            report.sourceViews = sources.Count;
            if (report.candidateCalls != 43 || report.sourceProvenCalls != 30 || report.finiteNames != 161 || report.runtimeCases != 153 || cases.Count != 153)
                report.errors.Add("Finite source coverage changed.");
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative registry missing.");
            BuildScene(registry, report.sourceManifestSha256, report.sourceProvenCalls, report.finiteNames, cases);
            report.success = report.errors.Count == 0; WriteReport(report); AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos UI finite dynamic path matrix built: calls=30, names=161, exact cases=153, source views=" + report.sourceViews + ", errors=0, warnings=0.");
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry, string sha, int calls, int names, List<CocosUiFiniteDynamicPathCase> cases)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag = "MainCamera"; cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.012f, .024f, .045f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional; new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            GameObject root = new GameObject("CocosUiFiniteDynamicPathAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(CocosUiFiniteDynamicPathAcceptance));
            Canvas canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1334, 750); scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, new Vector2(0, 0), new Vector2(1190, 620), new Color(.05f, .08f, .14f, .98f));
            CreateText(root.transform, "FINITE LUA CHILD-PATH CLOSURE", font, 40, new Vector2(0, 245), new Vector2(1120, 70), Color.white);
            Text status = CreateText(root.transform, "READY", font, 32, new Vector2(0, 145), new Vector2(1100, 60), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "fresh Play Mode evidence pending", font, 24, new Vector2(0, -5), new Vector2(1100, 260), new Color(.55f, .9f, 1));
            CreateText(root.transform, "LITERAL LOOPS / TABLES ONLY | BUSINESS COLLECTION LENGTHS AND CALLER PARAMETERS FROZEN", font, 18, new Vector2(0, -255), new Vector2(1140, 45), new Color(1, .62f, .35f));
            GameObject host = new GameObject("RuntimeViewHost", typeof(RectTransform)); host.transform.SetParent(root.transform, false); host.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -1200);
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>(); compatibility.Initialize(registry, host.transform);
            CocosUiFiniteDynamicPathAcceptance runner = root.GetComponent<CocosUiFiniteDynamicPathAcceptance>(); runner.compatibility = compatibility; runner.captureCamera = camera; runner.status = status; runner.details = details; runner.sourceManifestSha256 = sha; runner.sourceProvenCalls = calls; runner.finiteNames = names; runner.cases = cases;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath)); Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath)); EditorSceneManager.SaveScene(scene, ScenePath); PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        private static GameObject CreatePanel(Transform parent, Vector2 position, Vector2 size, Color color) { GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false); RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size; go.GetComponent<Image>().color = color; return go; }
        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color) { GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false); RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions; Text text = go.GetComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = color; return text; }
        private static void WriteReport(BuildReport report) { string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicPathClosure")); Directory.CreateDirectory(directory); File.WriteAllText(Path.Combine(directory, "cocos_ui_finite_dynamic_path_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false)); }
        private static string Sha256(string path) { using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty); }
    }
}
