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
    public static class CocosUiInitializationOrderAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiInitializationOrderAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiInitializationOrderAcceptance.prefab";
        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc; public bool success; public string scenePath = ScenePath; public string prefabPath = PrefabPath;
            public string sourceManifestPath; public string sourceManifestSha256; public int previouslyUnresolvedCloneRecords;
            public int sourceProvenInitializationOrderCalls; public int runtimeCases; public int sourcePairedAddChildTemplates;
            public int sourceViews; public int remainingFrozenCloneRecords; public List<string> errors = new List<string>(); public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Dynamic Compatibility/Build Initialization Order Matrix")]
        public static void Build()
        {
            string manifestPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/InitializationOrder/cocos_ui_clone_initialization_order_manifest.json"));
            JObject manifest = JObject.Parse(File.ReadAllText(manifestPath, Encoding.UTF8)); JObject summary = (JObject)manifest["summary"]; JArray jsonCases = (JArray)manifest["runtimeCases"];
            var report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"), sourceManifestPath = manifestPath.Replace('\\', '/'), sourceManifestSha256 = Sha256(manifestPath),
                previouslyUnresolvedCloneRecords = (int)summary["previouslyUnresolvedCloneRecords"],
                sourceProvenInitializationOrderCalls = (int)summary["sourceProvenInitializationOrderCalls"], runtimeCases = (int)summary["uniqueRuntimeTemplates"],
                sourcePairedAddChildTemplates = (int)summary["sourcePairedAddChildTemplates"], sourceViews = (int)summary["sourceViews"],
                remainingFrozenCloneRecords = (int)summary["remainingFrozenCloneRecords"]
            };
            var cases = new List<CocosUiInitializationOrderCase>();
            foreach (JObject item in jsonCases)
            {
                JArray proofs = (JArray)item["orderProofs"]; JObject first = (JObject)proofs[0];
                JArray route = (JArray)first["assignmentCallRoute"];
                cases.Add(new CocosUiInitializationOrderCase
                {
                    csbPath = (string)item["csbPath"], templatePath = (string)item["templatePath"],
                    sourceFile = string.Join(" | ", item["sourceFiles"].Values<string>().Distinct()), cloneRecordIds = string.Join(",", item["cloneRecordIds"].Values<string>()),
                    lifecycleOrdering = (string)first["lifecycleOrdering"],
                    assignmentCallRoute = string.Join(" -> ", route.Select(step => (string)step["method"])),
                    supportsAddChild = (bool)item["supportsAddChild"], parentIdentity = (string)item["parentIdentity"]
                });
            }
            if (report.previouslyUnresolvedCloneRecords != 56 || report.sourceProvenInitializationOrderCalls != 12 || report.runtimeCases != 11 ||
                report.sourcePairedAddChildTemplates != 2 || report.sourceViews != 7 || report.remainingFrozenCloneRecords != 44 || cases.Count != 11)
                report.errors.Add("Initialization-order source coverage changed.");
            if (cases.Count(item => item.supportsAddChild) != 2 || cases.Where(item => item.supportsAddChild).Any(item => item.parentIdentity != "cc.TableViewCell"))
                report.errors.Add("Source-paired addChild identity changed.");
            if (cases.Any(item => string.IsNullOrEmpty(item.assignmentCallRoute))) report.errors.Add("Missing source initialization call route.");
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative registry missing.");
            BuildScene(registry, report, cases);
            report.success = report.errors.Count == 0; WriteReport(report); AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos UI initialization order matrix built: calls=12, templates=11, addChild=2, views=7, frozen=44, errors=0, warnings=0.");
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry, BuildReport report, List<CocosUiInitializationOrderCase> cases)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag = "MainCamera"; cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.012f, .024f, .045f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional; new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            GameObject root = new GameObject("CocosUiInitializationOrderAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(CocosUiInitializationOrderAcceptance));
            Canvas canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1334, 750); scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, Vector2.zero, new Vector2(1190, 620), new Color(.05f, .08f, .14f, .98f));
            CreateText(root.transform, "SOURCE INITIALIZATION ORDER", font, 40, new Vector2(0, 245), new Vector2(1120, 70), Color.white);
            Text status = CreateText(root.transform, "READY", font, 31, new Vector2(0, 145), new Vector2(1120, 60), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "fresh Play Mode evidence pending", font, 23, new Vector2(0, -5), new Vector2(1120, 260), new Color(.55f, .9f, 1));
            CreateText(root.transform, "LITERAL ROOT + UNIQUE INIT CALL ROUTE + FIELD ASSIGNMENT | NO BUSINESS DATA", font, 17, new Vector2(0, -255), new Vector2(1140, 45), new Color(1, .62f, .35f));
            GameObject host = new GameObject("RuntimeViewHost", typeof(RectTransform)); host.transform.SetParent(root.transform, false); host.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -1200);
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>(); compatibility.Initialize(registry, host.transform);
            CocosUiInitializationOrderAcceptance runner = root.GetComponent<CocosUiInitializationOrderAcceptance>(); runner.compatibility = compatibility; runner.captureCamera = camera; runner.status = status; runner.details = details;
            runner.sourceManifestSha256 = report.sourceManifestSha256; runner.previouslyUnresolvedCloneRecords = report.previouslyUnresolvedCloneRecords;
            runner.sourceProvenInitializationOrderCalls = report.sourceProvenInitializationOrderCalls; runner.remainingFrozenCloneRecords = report.remainingFrozenCloneRecords; runner.cases = cases;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath)); Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath); PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static GameObject CreatePanel(Transform parent, Vector2 position, Vector2 size, Color color) { GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false); RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size; go.GetComponent<Image>().color = color; return go; }
        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color) { GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false); RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions; Text text = go.GetComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = color; return text; }
        private static void WriteReport(BuildReport report) { string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/InitializationOrder")); Directory.CreateDirectory(directory); File.WriteAllText(Path.Combine(directory, "cocos_ui_initialization_order_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false)); }
        private static string Sha256(string path) { using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty); }
    }
}
