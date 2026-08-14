using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public static class CocosUiCallerBindingAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiCallerBindingAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiCallerBindingAcceptance.prefab";
        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc; public bool success; public string scenePath = ScenePath; public string prefabPath = PrefabPath;
            public string sourceManifestPath; public string sourceManifestSha256; public int activeCloneRecords; public int activeAddChildRecords;
            public int sourceProvenCloneCalls; public int sourceProvenTemplateVariants; public int crossFileCallerBoundTemplates;
            public int runtimeCases; public int sourceViews; public int unresolvedCloneRecords;
            public List<string> errors = new List<string>(); public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Dynamic Compatibility/Build Caller Binding Matrix")]
        public static void Build()
        {
            string manifestPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/CallerBinding/cocos_ui_clone_addchild_caller_manifest.json"));
            JObject manifest = JObject.Parse(File.ReadAllText(manifestPath, Encoding.UTF8)); JObject summary = (JObject)manifest["summary"]; JArray jsonCases = (JArray)manifest["runtimeCases"];
            var report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"), sourceManifestPath = manifestPath.Replace('\\', '/'), sourceManifestSha256 = Sha256(manifestPath),
                activeCloneRecords = (int)summary["activeUnprovenCloneRecords"], activeAddChildRecords = (int)summary["activeUnprovenAddChildRecords"],
                sourceProvenCloneCalls = (int)summary["sourceProvenCloneCalls"], sourceProvenTemplateVariants = (int)summary["sourceProvenTemplateVariants"],
                crossFileCallerBoundTemplates = (int)summary["crossFileCallerBoundTemplates"], runtimeCases = (int)summary["uniqueRuntimeCases"],
                unresolvedCloneRecords = (int)summary["cloneProofStatusCounts"]["unresolved-template"]
            };
            var cases = new List<CocosUiCallerBindingAcceptanceCase>();
            foreach (JObject item in jsonCases)
            {
                cases.Add(new CocosUiCallerBindingAcceptanceCase
                {
                    csbPath = (string)item["csbPath"], templatePath = (string)item["templatePath"], parentIdentity = (string)item["parentIdentity"],
                    sourceFile = (string)item["sourceFile"], cloneLine = (int)item["cloneLine"], addChildLine = (int)item["addChildLine"],
                    cloneRecordId = (string)item["cloneRecordId"], addChildRecordId = (string)item["addChildRecordId"],
                    crossFileCallerBound = (bool)item["crossFileCallerBound"]
                });
            }
            report.sourceViews = cases.Select(item => item.csbPath).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            if (report.activeCloneRecords != 77 || report.activeAddChildRecords != 447 || report.sourceProvenCloneCalls != 21 ||
                report.sourceProvenTemplateVariants != 24 || report.crossFileCallerBoundTemplates != 12 || report.runtimeCases != 11 ||
                report.unresolvedCloneRecords != 56 || report.sourceViews != 7 || cases.Count != 11)
                report.errors.Add("Caller binding source coverage changed.");
            if (cases.Any(item => item.parentIdentity != "cc.TableViewCell")) report.errors.Add("Unexpected runtime parent identity.");
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative registry missing.");
            BuildScene(registry, report.sourceManifestSha256, report.sourceProvenCloneCalls, report.sourceProvenTemplateVariants, report.crossFileCallerBoundTemplates, cases);
            report.success = report.errors.Count == 0; WriteReport(report); AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos UI caller binding matrix built: clone calls=21, variants=24, cross-file=12, runtime cases=11, source views=7, errors=0, warnings=0.");
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry, string sha, int calls, int variants, int crossFile, List<CocosUiCallerBindingAcceptanceCase> cases)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag = "MainCamera"; cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.012f, .024f, .045f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional; new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            GameObject root = new GameObject("CocosUiCallerBindingAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(CocosUiCallerBindingAcceptance));
            Canvas canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1334, 750); scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, Vector2.zero, new Vector2(1190, 620), new Color(.05f, .08f, .14f, .98f));
            CreateText(root.transform, "EXPLICIT LUA CALLER BINDING", font, 40, new Vector2(0, 245), new Vector2(1120, 70), Color.white);
            Text status = CreateText(root.transform, "READY", font, 31, new Vector2(0, 145), new Vector2(1120, 60), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "fresh Play Mode evidence pending", font, 23, new Vector2(0, -5), new Vector2(1120, 260), new Color(.55f, .9f, 1));
            CreateText(root.transform, "LITERAL CALL ARGUMENTS ONLY | BUSINESS-SELECTED TEMPLATES AND RUNTIME GRAPHICS FROZEN", font, 17, new Vector2(0, -255), new Vector2(1140, 45), new Color(1, .62f, .35f));
            GameObject host = new GameObject("RuntimeViewHost", typeof(RectTransform)); host.transform.SetParent(root.transform, false); host.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -1200);
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>(); compatibility.Initialize(registry, host.transform);
            CocosUiCallerBindingAcceptance runner = root.GetComponent<CocosUiCallerBindingAcceptance>(); runner.compatibility = compatibility; runner.captureCamera = camera; runner.status = status; runner.details = details;
            runner.sourceManifestSha256 = sha; runner.sourceProvenCloneCalls = calls; runner.sourceProvenTemplateVariants = variants; runner.crossFileCallerBoundTemplates = crossFile; runner.cases = cases;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath)); Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath)); EditorSceneManager.SaveScene(scene, ScenePath); PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static GameObject CreatePanel(Transform parent, Vector2 position, Vector2 size, Color color) { GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false); RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size; go.GetComponent<Image>().color = color; return go; }
        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color) { GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false); RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions; Text text = go.GetComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = color; return text; }
        private static void WriteReport(BuildReport report) { string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/CallerBinding")); Directory.CreateDirectory(directory); File.WriteAllText(Path.Combine(directory, "cocos_ui_clone_addchild_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false)); }
        private static string Sha256(string path) { using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty); }
    }
}
