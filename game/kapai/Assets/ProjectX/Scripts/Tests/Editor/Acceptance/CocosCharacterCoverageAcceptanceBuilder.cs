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
    public static class CocosCharacterCoverageAcceptanceBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosCharacterAnimationCoverageAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosCharacterAnimationCoverageAcceptance.prefab";

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath;
            public string prefabPath;
            public int configuredPlayers;
            public int loadedPlayers;
            public int heroSamples;
            public int monsterSamples;
            public int npcSamples;
            public int uiOnceSamples;
            public List<string> resources = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        private sealed class Sample
        {
            public string label;
            public string resource;
            public Vector2 position;
            public float scale;
        }

        private static readonly Sample[] Samples =
        {
            new Sample { label = "ROLE / HERO", resource = "hero/B_0_zd", position = new Vector2(-600f, 135f), scale = 0.78f },
            new Sample { label = "DIVINE GENERAL", resource = "Monster/btm401_zd", position = new Vector2(-200f, 135f), scale = 0.72f },
            new Sample { label = "MONSTER", resource = "Monster/btm1_zd", position = new Vector2(200f, 135f), scale = 0.72f },
            new Sample { label = "NPC", resource = "NPC/NPC100", position = new Vector2(600f, 135f), scale = 0.78f }
        };

        [MenuItem("ProjectX/Cocos ANI/Build Character Animation Coverage Acceptance")]
        public static void Build()
        {
            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"), scenePath = ScenePath, prefabPath = PrefabPath,
                heroSamples = 1, monsterSamples = 2, npcSamples = 1, uiOnceSamples = 1
            };
            GameObject root = null;
            try
            {
                root = BuildRoot(report);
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
                Camera camera = cameraObject.GetComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.02f, 0.03f, 0.06f, 1f);
                Canvas canvas = instance.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 100f;
                GameObject light = new GameObject("Directional Light", typeof(Light));
                light.GetComponent<Light>().type = LightType.Directional;
                light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                string output = Path.GetFullPath(Path.Combine(Application.dataPath,
                    "../../../Generated/CocosAni/CharacterCoverage"));
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "character_animation_build_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.loadedPlayers != report.configuredPlayers)
                report.errors.Add("Loaded players were " + report.loadedPlayers + "/" + report.configuredPlayers + ".");
            if (report.errors.Count > 0)
                throw new InvalidOperationException("Character coverage build failed: " + string.Join(" | ", report.errors));
            Debug.Log("Character animation coverage scene built: loaded=" + report.loadedPlayers + "/" + report.configuredPlayers);
        }

        private static GameObject BuildRoot(BuildReport report)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("CocosCharacterAnimationCoverageAcceptance", typeof(RectTransform),
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosCharacterCoverageAcceptanceDemo));
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            GameObject background = Rect("Background", root.transform, Vector2.zero, new Vector2(1920f, 1080f));
            background.AddComponent<Image>().color = new Color(0.025f, 0.045f, 0.08f, 1f);
            Text title = Text("Title", background.transform, "Cocos Character Animation Coverage", font, 34,
                new Vector2(0f, 480f), new Vector2(1500f, 60f));
            title.color = new Color(0.55f, 0.86f, 1f, 1f);

            List<CocosAniPlayer> players = new List<CocosAniPlayer>();
            List<CocosCharacterCoverageAcceptanceDemo.TransformExpectation> expectations =
                new List<CocosCharacterCoverageAcceptanceDemo.TransformExpectation>();
            for (int i = 0; i < Samples.Length; i++)
            {
                Sample sample = Samples[i];
                GameObject card = Rect("Card_" + i, background.transform, sample.position, new Vector2(350f, 580f));
                card.AddComponent<Image>().color = new Color(0.06f, 0.09f, 0.15f, 0.96f);
                card.AddComponent<RectMask2D>();
                Text("Label", card.transform, sample.label + "\n" + sample.resource, font, 20,
                    new Vector2(0f, 245f), new Vector2(320f, 70f)).color = Color.white;
                GameObject playerObject = Rect("AniPlayer", card.transform, new Vector2(0f, -20f), Vector2.zero);
                playerObject.transform.localScale = Vector3.one * sample.scale;
                CocosAniPlayer player = playerObject.AddComponent<CocosAniPlayer>();
                report.configuredPlayers++;
                report.resources.Add(sample.resource);
                if (player.ConfigureAndLoad(sample.resource, 0, true)) report.loadedPlayers++;
                else report.errors.Add(sample.resource + ": " + player.LoadError);
                players.Add(player);
                expectations.Add(new CocosCharacterCoverageAcceptanceDemo.TransformExpectation
                {
                    player = player, anchoredPosition = new Vector2(0f, -20f), localScale = Vector2.one * sample.scale
                });
            }

            GameObject onceObject = Rect("OnceCompletionProbe", background.transform, new Vector2(0f, -395f), Vector2.zero);
            CocosAniPlayer once = onceObject.AddComponent<CocosAniPlayer>();
            report.configuredPlayers++;
            report.resources.Add("UI/shengjichutu");
            if (once.ConfigureAndLoad("UI/shengjichutu", 0, false)) report.loadedPlayers++;
            else report.errors.Add("UI/shengjichutu: " + once.LoadError);
            players.Add(once);
            expectations.Add(new CocosCharacterCoverageAcceptanceDemo.TransformExpectation
            {
                player = once, anchoredPosition = new Vector2(0f, -395f), localScale = Vector2.one
            });

            Text status = Text("Status", background.transform, "WAITING FOR PLAY MODE", font, 25,
                new Vector2(0f, -492f), new Vector2(1600f, 60f));
            status.color = new Color(0.45f, 1f, 0.62f, 1f);
            root.GetComponent<CocosCharacterCoverageAcceptanceDemo>().Configure(players, expectations, players[1], once, status);
            return root;
        }

        private static GameObject Rect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject value = new GameObject(name, typeof(RectTransform));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return value;
        }

        private static Text Text(string name, Transform parent, string value, Font font, int size,
            Vector2 position, Vector2 dimensions)
        {
            Text text = Rect(name, parent, position, dimensions).AddComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return text;
        }
    }
}
