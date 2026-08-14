using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosAudioAcceptanceBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosAudioAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosAudioAcceptance.prefab";

        private sealed class InventoryEntry
        {
            public string key;
            public string source;
            public long bytes;
            public string sha256;
            public bool referenced;
            public bool migrated;
            public string destination;
            public string destinationSha256;
        }

        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public int sourceAudio;
            public int referencedAudio;
            public int migratedAudio;
            public int shaMatched;
            public int sceneEntries;
            public string bgmSample;
            public string effectSample;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos Audio/Build Referenced Audio Acceptance")]
        public static void Build()
        {
            string workspace = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string inventoryPath = Path.Combine(workspace, "unity_game", "Generated", "CocosAudio", "Inventory", "audio_inventory.json");
            string outputRoot = Path.Combine(workspace, "unity_game", "Generated", "CocosAudio", "Acceptance");
            Directory.CreateDirectory(outputRoot);
            BuildReport report = new BuildReport { generatedAtUtc = DateTime.UtcNow.ToString("o") };
            if (!File.Exists(inventoryPath)) throw new FileNotFoundException("Audio inventory was not found.", inventoryPath);
            List<InventoryEntry> all = JsonConvert.DeserializeObject<List<InventoryEntry>>(File.ReadAllText(inventoryPath)) ?? new List<InventoryEntry>();
            List<InventoryEntry> referenced = all.Where(entry => entry.referenced).OrderBy(entry => entry.key, StringComparer.OrdinalIgnoreCase).ToList();
            report.sourceAudio = all.Count;
            report.referencedAudio = referenced.Count;
            report.migratedAudio = referenced.Count(entry => entry.migrated);
            report.shaMatched = referenced.Count(entry => string.Equals(entry.sha256, entry.destinationSha256, StringComparison.OrdinalIgnoreCase));
            report.sceneEntries = referenced.Count;
            report.bgmSample = "ProjectX/CocosAudio/res2/Sound/BGM/denglu.mp3";
            report.effectSample = "ProjectX/CocosAudio/res2/Sound/UI_Sound/Btn_Click.mp3";
            if (report.sourceAudio != 335) report.errors.Add("Source audio count changed: " + report.sourceAudio + "/335");
            if (report.referencedAudio != 120 || report.migratedAudio != 120 || report.shaMatched != 120)
                report.errors.Add("Referenced audio migration mismatch: refs/migrated/sha=" + report.referencedAudio + "/" + report.migratedAudio + "/" + report.shaMatched);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag = "MainCamera"; cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.008f, .015f, .03f);
            new GameObject("Directional Light", typeof(Light));
            GameObject canvasObject = new GameObject("CocosAudioAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosAudioAcceptanceDemo));
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreateText(canvasObject.transform, "Cocos Source Audio Coverage", font, 52, new Vector2(0, 420), new Vector2(1700, 90), Color.white);
            CreateText(canvasObject.transform, "335 source audio  |  120 literal/config referenced  |  120 SHA-matched migrated  |  215 unreferenced frozen", font, 28, new Vector2(0, 300), new Vector2(1800, 70), new Color(.55f, .9f, 1f));
            CreateText(canvasObject.transform, "BGM/denglu.mp3", font, 38, new Vector2(-430, 100), new Vector2(700, 70), Color.white);
            CreateText(canvasObject.transform, "Loop · Pause · Resume · Volume", font, 25, new Vector2(-430, 25), new Vector2(700, 60), new Color(.55f, 1f, .65f));
            CreateText(canvasObject.transform, "UI_Sound/Btn_Click.mp3", font, 38, new Vector2(430, 100), new Vector2(700, 70), Color.white);
            CreateText(canvasObject.transform, "One-shot · Completion", font, 25, new Vector2(430, 25), new Vector2(700, 60), new Color(.55f, 1f, .65f));
            Text status = CreateText(canvasObject.transform, "RUNNING  |  Loading 120 real source clips...", font, 27, new Vector2(0, -190), new Vector2(1750, 80), new Color(1f, .75f, .25f));
            AudioSource bgm = canvasObject.AddComponent<AudioSource>(); AudioSource effect = canvasObject.AddComponent<AudioSource>();
            CocosAudioAcceptanceDemo demo = canvasObject.GetComponent<CocosAudioAcceptanceDemo>();
            demo.relativePaths = referenced.Select(entry => "ProjectX/CocosAudio/" + entry.source).ToArray();
            demo.bgmPath = report.bgmSample; demo.effectPath = report.effectSample; demo.bgmSource = bgm; demo.effectSource = effect; demo.status = status;
            EditorSceneManager.SaveScene(scene, ScenePath);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(Application.dataPath, "..", PrefabPath)));
            PrefabUtility.SaveAsPrefabAsset(canvasObject, PrefabPath);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_audio_build_report.json"), JsonUtility.ToJson(report, true));
            AssetDatabase.SaveAssets();
            if (report.errors.Count > 0) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("Cocos audio acceptance built: source=335, referenced=120, migrated=120, sha=120, sceneEntries=120, errors=0, warnings=0.");
        }

        [MenuItem("ProjectX/Cocos Audio/Capture Acceptance 1920x1080")]
        public static void Capture()
        {
            Camera camera = Camera.main;
            if (camera == null) throw new InvalidOperationException("Main Camera was not found.");
            string assetPath = "Assets/ProjectX/Migration/Evidence/CocosAudio/CocosAudio_PlayMode_1920x1080.png";
            string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture renderTexture = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            Texture2D texture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = renderTexture; camera.Render(); RenderTexture.active = renderTexture;
                texture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); texture.Apply(); File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget; RenderTexture.active = previousActive;
                UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(renderTexture);
            }
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("Cocos audio evidence screenshot captured: " + assetPath + " (1920x1080).");
        }

        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = color; return text;
        }
    }
}
