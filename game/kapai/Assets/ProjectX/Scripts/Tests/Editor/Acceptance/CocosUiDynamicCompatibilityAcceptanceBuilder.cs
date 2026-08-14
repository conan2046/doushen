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
    public static class CocosUiDynamicCompatibilityAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiDynamicCompatibilityAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiDynamicCompatibilityAcceptance.prefab";

        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc;
            public bool success;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string sourceManifestPath;
            public string sourceManifestSha256;
            public int dynamicCsb;
            public int dynamicGetChildByName;
            public int clone;
            public int addChild;
            public int sourceProven;
            public int boundedSourceCandidates;
            public int unresolvedStatic;
            public int inactiveComments;
            public int businessDataOrProtocolFrozen;
            public int knownMissingCsbFrozen = 3;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Dynamic Compatibility/Build Runtime Matrix")]
        public static void Build()
        {
            string manifestPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicCompatibility/cocos_ui_dynamic_reference_manifest.json"));
            if (!File.Exists(manifestPath)) throw new FileNotFoundException("Run the strict static matrix first.", manifestPath);
            JObject manifest = JObject.Parse(File.ReadAllText(manifestPath, Encoding.UTF8));
            JObject summary = (JObject)manifest["summary"];
            JObject counts = (JObject)summary["counts"];
            JObject proof = (JObject)summary["proofStatusCounts"];
            JArray records = (JArray)manifest["records"];
            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                sourceManifestPath = manifestPath.Replace('\\', '/'),
                sourceManifestSha256 = Sha256(manifestPath),
                dynamicCsb = (int)counts["dynamicCsb"], dynamicGetChildByName = (int)counts["dynamicGetChildByName"],
                clone = (int)counts["clone"], addChild = (int)counts["addChild"],
                sourceProven = (int)proof["source-proven"], boundedSourceCandidates = (int)proof["bounded-source-candidates"],
                unresolvedStatic = (int)proof["unresolved-static"], inactiveComments = (int)proof["inactive-comment"]
            };
            foreach (JObject record in records)
            {
                string classification = (string)record["classification"];
                if (classification == "business_data_clone" || classification == "business_data_driven" || classification == "protocol_server_dependency")
                    report.businessDataOrProtocolFrozen++;
            }
            if (report.dynamicCsb != 20 || report.dynamicGetChildByName != 89 || report.clone != 317 || report.addChild != 645)
                report.errors.Add("Authoritative lexical baseline changed.");

            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative registry 232/232 missing.");
            if (registry != null && !registry.TryGetPrefab("csd/ActivityLayer.csb", out GameObject sample)) report.errors.Add("ActivityLayer sample missing.");

            BuildScene(registry, report.sourceManifestSha256);
            report.success = report.errors.Count == 0;
            WriteReport(report);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos UI dynamic compatibility matrix built: calls=20/89/317/645, business/protocol frozen=" + report.businessDataOrProtocolFrozen + ", errors=0, warnings=0.");
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry, string sourceSha)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera"; cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.018f, .027f, .055f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject root = new GameObject("CocosUiDynamicCompatibilityAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(CocosUiDynamicCompatibilityAcceptance));
            Canvas canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1f;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1334f, 750f); scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, new Vector2(0f, 0f), new Vector2(1190f, 620f), new Color(.055f, .085f, .15f, .98f));
            CreateText(root.transform, "DYNAMIC COCOS UI COMPATIBILITY MATRIX", font, 38, new Vector2(0f, 245f), new Vector2(1120f, 65f), Color.white);
            Text status = CreateText(root.transform, "READY", font, 31, new Vector2(0f, 150f), new Vector2(1100f, 60f), new Color(1f, .78f, .25f));
            Text details = CreateText(root.transform, "fresh Play Mode evidence pending", font, 24, new Vector2(0f, -5f), new Vector2(1100f, 260f), new Color(.55f, .9f, 1f));
            CreateText(root.transform, "SOURCE-PROVEN FRONTEND ONLY | LUA BUSINESS / PROTOCOL / SERVER / SAVE = FROZEN", font, 19, new Vector2(0f, -255f), new Vector2(1140f, 45f), new Color(1f, .62f, .35f));

            GameObject host = new GameObject("RuntimeViewHost", typeof(RectTransform)); host.transform.SetParent(root.transform, false);
            RectTransform hostRect = host.GetComponent<RectTransform>(); hostRect.anchoredPosition = new Vector2(0f, -1200f); hostRect.sizeDelta = new Vector2(1334f, 750f);
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>(); compatibility.Initialize(registry, host.transform);
            CocosUiDynamicCompatibilityAcceptance acceptance = root.GetComponent<CocosUiDynamicCompatibilityAcceptance>();
            acceptance.compatibility = compatibility; acceptance.captureCamera = camera; acceptance.status = status; acceptance.details = details; acceptance.sourceManifestSha256 = sourceSha;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath)); Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath); PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static GameObject CreatePanel(Transform parent, Vector2 position, Vector2 size, Color color)
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size; go.GetComponent<Image>().color = color; return go;
        }

        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = color; return text;
        }

        private static void WriteReport(BuildReport report)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicCompatibility")); Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "cocos_ui_dynamic_compatibility_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
