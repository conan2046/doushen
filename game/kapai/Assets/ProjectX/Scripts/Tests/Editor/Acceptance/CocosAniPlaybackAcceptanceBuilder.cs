using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosAniPlaybackAcceptanceBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosAniPlaybackAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosAniPlaybackAcceptance.prefab";

        private static readonly string[] SamplePaths =
        {
            "Skill/skill_1001_sf1_pop",
            "Skill/skill_1001_sf1_top",
            "Skill/skill_1001_sf2_pop",
            "UI/loop_blue",
            "UI/shengjichutu",
            "UI/shaizi"
        };

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath;
            public string prefabPath;
            public int skillSamples;
            public int uiSamples;
            public int loadedSamples;
            public int layeredEffects;
            public bool multiActionProbe;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos ANI/Build Skill UI Playback Acceptance")]
        public static void Build()
        {
            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                scenePath = ScenePath,
                prefabPath = PrefabPath,
                skillSamples = 3,
                uiSamples = 3
            };
            GameObject root = null;
            try
            {
                root = BuildAcceptanceRoot(report);
                Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                UnityEngine.Object.DestroyImmediate(root);
                root = null;

                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
                cameraObject.tag = "MainCamera";
                cameraObject.transform.position = new Vector3(0f, 0f, -10f);
                Camera mainCamera = cameraObject.GetComponent<Camera>();
                mainCamera.clearFlags = CameraClearFlags.SolidColor;
                Canvas sceneCanvas = instance.GetComponent<Canvas>();
                sceneCanvas.renderMode = RenderMode.ScreenSpaceCamera;
                sceneCanvas.worldCamera = mainCamera;
                sceneCanvas.planeDistance = 100f;
                GameObject lightObject = new GameObject("Directional Light", typeof(Light));
                lightObject.GetComponent<Light>().type = LightType.Directional;
                lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                if (report.loadedSamples != 6) report.errors.Add("Loaded samples were " + report.loadedSamples + "/6.");
                if (report.layeredEffects != 2) report.errors.Add("Layered effect loaded " + report.layeredEffects + "/2 layers.");
                if (!report.multiActionProbe) report.errors.Add("The multi-action hero probe was not loaded.");
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                string output = Path.GetFullPath(Path.Combine(Application.dataPath,
                    "../../../Generated/CocosAni/Playback"));
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "cocos_ani_playback_build_report.json"),
                    JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Skill/UI ANI build failed: " + string.Join(" | ", report.errors));
            Debug.Log("Skill/UI ANI playback acceptance built: samples=6/6, layers=2/2, scene=" + ScenePath);
        }

        private static GameObject BuildAcceptanceRoot(BuildReport report)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("CocosAniPlaybackAcceptance", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosAniPlaybackDemo));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject background = CreateRect("Background", root.transform, Vector2.zero, new Vector2(1920f, 1080f));
            background.AddComponent<Image>().color = new Color(0.025f, 0.04f, 0.075f, 1f);
            Text title = CreateText("Title", background.transform, "Cocos Skill / UI ANI Runtime Acceptance",
                font, 32, new Vector2(0f, 500f), new Vector2(1500f, 60f));
            title.color = new Color(0.63f, 0.87f, 1f, 1f);

            List<CocosAniPlayer> samples = new List<CocosAniPlayer>();
            for (int i = 0; i < SamplePaths.Length; i++)
            {
                int row = i / 3;
                int column = i % 3;
                Vector2 cardPosition = new Vector2((column - 1) * 530f, 225f - row * 420f);
                GameObject card = CreateRect("Sample_" + i, background.transform, cardPosition, new Vector2(480f, 360f));
                Image cardImage = card.AddComponent<Image>();
                cardImage.color = new Color(0.06f, 0.09f, 0.15f, 0.96f);
                card.AddComponent<RectMask2D>();
                CreateText("Label", card.transform, SamplePaths[i], font, 20,
                    new Vector2(0f, 145f), new Vector2(440f, 38f)).color = Color.white;

                GameObject playerObject = CreateRect("AniPlayer", card.transform, new Vector2(0f, -15f), Vector2.zero);
                playerObject.transform.localScale = Vector3.one * (i < 3 ? 0.58f : 0.78f);
                CocosAniPlayer player = playerObject.AddComponent<CocosAniPlayer>();
                if (player.ConfigureAndLoad(SamplePaths[i], 0, false)) report.loadedSamples++;
                samples.Add(player);
            }

            GameObject layeredCard = CreateRect("SynchronizedLayers", background.transform,
                new Vector2(775f, 420f), new Vector2(320f, 180f));
            layeredCard.transform.SetAsLastSibling();
            Image layeredImage = layeredCard.AddComponent<Image>();
            layeredImage.color = new Color(0.10f, 0.075f, 0.15f, 0.98f);
            CreateText("Label", layeredCard.transform, "2-LAYER SYNCHRONIZED EFFECT",
                font, 15, new Vector2(0f, -70f), new Vector2(300f, 30f)).color = new Color(1f, 0.78f, 0.35f);
            GameObject layeredObject = CreateRect("LayeredEffect", layeredCard.transform, new Vector2(0f, -4f), Vector2.zero);
            layeredObject.transform.localScale = Vector3.one * 0.35f;
            CocosLayeredAniEffect layered = layeredObject.AddComponent<CocosLayeredAniEffect>();
            layered.Configure(new[]
            {
                new CocosAniEffectLayer { resourcePath = "Skill/skill_1001_sf1_pop", actionIndex = 0 },
                new CocosAniEffectLayer { resourcePath = "Skill/skill_1001_sf2_pop", actionIndex = 0 }
            });
            report.layeredEffects = layered.IsLoaded ? layered.LayerCount : 0;

            GameObject actionProbeObject = CreateRect("MultiActionProbe", background.transform,
                new Vector2(850f, -490f), Vector2.zero);
            CocosAniPlayer actionProbe = actionProbeObject.AddComponent<CocosAniPlayer>();
            actionProbe.SetPlaybackEnabled(false);
            report.multiActionProbe = actionProbe.ConfigureAndLoad("hero/B_0_zd", 0, false) && actionProbe.ActionCount > 1;

            Text status = CreateText("RuntimeStatus", background.transform, "WAITING FOR PLAY MODE",
                font, 24, new Vector2(0f, -492f), new Vector2(1600f, 72f));
            status.color = new Color(0.45f, 1f, 0.62f, 1f);
            root.GetComponent<CocosAniPlaybackDemo>().Configure(samples, actionProbe, layered, status);
            return root;
        }

        private static GameObject CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject value = new GameObject(name, typeof(RectTransform));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return value;
        }

        private static Text CreateText(string name, Transform parent, string value, Font font,
            int size, Vector2 position, Vector2 dimensions)
        {
            GameObject textObject = CreateRect(name, parent, position, dimensions);
            Text text = textObject.AddComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return text;
        }
    }
}
