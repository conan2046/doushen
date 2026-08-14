using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiAniBindingBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiAniBindingsAcceptance.unity";

        [Serializable]
        private sealed class BindingManifest
        {
            public string generatedAtUtc;
            public string sourcePolicy;
            public List<PrefabManifest> prefabs = new List<PrefabManifest>();
        }

        [Serializable]
        private sealed class PrefabManifest
        {
            public string cocosSource;
            public string cocosSourceSha256;
            public string prefabPath;
            public string prefabSha256;
            public List<CocosUiAniBindingEntry> bindings = new List<CocosUiAniBindingEntry>();
        }

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath;
            public int prefabCount;
            public int bindingCount;
            public int validatedTargets;
            public int parsedResources;
            public int savedPrefabs;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        private sealed class PrefabSpec
        {
            public string cocosSource;
            public string prefabPath;
            public List<CocosUiAniBindingEntry> entries;
        }

        [MenuItem("ProjectX/Cocos ANI/Build CSB Dynamic ANI Bindings")]
        public static void Build()
        {
            List<PrefabSpec> specs = CreateSpecs();
            BuildReport report = new BuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                scenePath = ScenePath,
                prefabCount = specs.Count
            };
            BindingManifest manifest = new BindingManifest
            {
                generatedAtUtc = report.generatedAtUtc,
                sourcePolicy = "client/ProjectX source code plus migrated CSB node paths; no protocol, save or steam_game input"
            };

            try
            {
                for (int i = 0; i < specs.Count; i++)
                    IntegratePrefab(specs[i], manifest, report);
                BuildAcceptanceScene(specs);
                WriteOutputs(manifest, report);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
                WriteOutputs(manifest, report);
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("CSB ANI binding build failed: " + string.Join(" | ", report.errors));
            Debug.Log("CSB dynamic ANI bindings built: prefabs=4/4, bindings=7/7, scene=" + ScenePath);
        }

        private static List<PrefabSpec> CreateSpecs()
        {
            return new List<PrefabSpec>
            {
                new PrefabSpec
                {
                    cocosSource = "client/ProjectX/src/View/WorldMap/WorldMapSubUI.lua",
                    prefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_WorldMapLayer.prefab",
                    entries = new List<CocosUiAniBindingEntry>
                    {
                        Entry("world_map_role", "UI/role", "Layer/Panel_13", Vector2.zero,
                            CocosUiAniPlayMode.Loop, CocosUiAniPlacementMode.RuntimePosition,
                            "client/ProjectX/src/View/WorldMap/WorldMapSubUI.lua", 86, 90,
                            "Panel_13:addChild(UI/role); position follows selected map tag")
                    }
                },
                new PrefabSpec
                {
                    cocosSource = "client/ProjectX/src/View/WorldMap/CurMapSubUI.lua",
                    prefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_CurMapLayer.prefab",
                    entries = new List<CocosUiAniBindingEntry>
                    {
                        Entry("cur_map_role", "UI/role", "Layer/Panel_1/mapScrollView", Vector2.zero,
                            CocosUiAniPlayMode.Loop, CocosUiAniPlacementMode.RuntimeChild,
                            "client/ProjectX/src/View/WorldMap/CurMapSubUI.lua", 320, 325,
                            "mini-map image child; runtime position follows hero coordinate scale"),
                        Entry("quest_available", "UI/renwuweijie", "Layer/Panel_1/mapScrollView", Vector2.zero,
                            CocosUiAniPlayMode.Loop, CocosUiAniPlacementMode.RuntimeChild,
                            "client/ProjectX/src/View/WorldMap/CurMapSubUI.lua", 477, 486,
                            "NPC state 1; mini-map image child; scale 0.87", new Vector2(0.87f, 0.87f)),
                        Entry("quest_incomplete", "UI/renwuweiwancheng", "Layer/Panel_1/mapScrollView", Vector2.zero,
                            CocosUiAniPlayMode.Loop, CocosUiAniPlacementMode.RuntimeChild,
                            "client/ProjectX/src/View/WorldMap/CurMapSubUI.lua", 477, 486,
                            "NPC state 2; mini-map image child; scale 0.87", new Vector2(0.87f, 0.87f)),
                        Entry("quest_complete", "UI/renwuyiwancheng", "Layer/Panel_1/mapScrollView", Vector2.zero,
                            CocosUiAniPlayMode.Loop, CocosUiAniPlacementMode.RuntimeChild,
                            "client/ProjectX/src/View/WorldMap/CurMapSubUI.lua", 477, 486,
                            "NPC state 3; mini-map image child; scale 0.87", new Vector2(0.87f, 0.87f))
                    }
                },
                new PrefabSpec
                {
                    cocosSource = "client/ProjectX/src/View/Monopoly/MonopolyUI.lua",
                    prefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_GameLayer.prefab",
                    entries = new List<CocosUiAniBindingEntry>
                    {
                        Entry("monopoly_dice", "UI/shaizi", "Layer/Panel/BtnPanel",
                            new Vector2(-204.4909f, 301.0656f), CocosUiAniPlayMode.Once,
                            CocosUiAniPlacementMode.StaticLocal,
                            "client/ProjectX/src/View/Monopoly/MonopolyUI.lua", 416, 422,
                            "BtnPanel child z=5; EnterBtn position plus source offset (-350,+130)", Vector2.one, 5)
                    }
                },
                new PrefabSpec
                {
                    cocosSource = "client/ProjectX/src/View/MainUI.lua",
                    prefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_UImainLayer.prefab",
                    entries = new List<CocosUiAniBindingEntry>
                    {
                        Entry("main_exp_fly", "UI/green_experience", "Layer", Vector2.zero,
                            CocosUiAniPlayMode.Once, CocosUiAniPlacementMode.RuntimePosition,
                            "client/ProjectX/src/View/MainUI.lua", 3303, 3308,
                            "UI layer or parent child; starts at runtime task effect position")
                    }
                }
            };
        }

        private static CocosUiAniBindingEntry Entry(string id, string resource, string target,
            Vector2 position, CocosUiAniPlayMode playMode, CocosUiAniPlacementMode placement,
            string sourceFile, int lineStart, int lineEnd, string expression,
            Vector2? scale = null, int zOrder = 0)
        {
            return new CocosUiAniBindingEntry
            {
                id = id,
                resourcePath = resource,
                targetPath = target,
                localPosition = position,
                localScale = scale ?? Vector2.one,
                playMode = playMode,
                placementMode = placement,
                sourceFile = sourceFile,
                sourceLineStart = lineStart,
                sourceLineEnd = lineEnd,
                sourceExpression = expression,
                actionIndex = 0,
                localZOrder = zOrder
            };
        }

        private static void IntegratePrefab(PrefabSpec spec, BindingManifest manifest, BuildReport report)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(spec.prefabPath);
            try
            {
                CocosUiBinding nodeBinding = root.GetComponent<CocosUiBinding>();
                if (nodeBinding == null) throw new InvalidOperationException("Missing CocosUiBinding: " + spec.prefabPath);
                CocosUiAniBindingSet set = root.GetComponent<CocosUiAniBindingSet>();
                if (set == null) set = root.AddComponent<CocosUiAniBindingSet>();
                set.Configure(nodeBinding, spec.entries);

                for (int i = 0; i < spec.entries.Count; i++)
                {
                    CocosUiAniBindingEntry entry = spec.entries[i];
                    report.bindingCount++;
                    if (nodeBinding.Find(entry.targetPath) != null) report.validatedTargets++;
                    else report.errors.Add(spec.prefabPath + " missing target " + entry.targetPath);
                    if (ValidateAniResource(entry.resourcePath)) report.parsedResources++;
                    else report.errors.Add("ANI resource failed validation: " + entry.resourcePath);
                }
                PrefabUtility.SaveAsPrefabAsset(root, spec.prefabPath);
                report.savedPrefabs++;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            string absolutePrefab = Path.GetFullPath(Path.Combine(Application.dataPath, "..", spec.prefabPath));
            PrefabManifest item = new PrefabManifest
            {
                cocosSource = spec.cocosSource,
                cocosSourceSha256 = HashWorkspaceFile(spec.cocosSource),
                prefabPath = spec.prefabPath,
                prefabSha256 = HashFile(absolutePrefab),
                bindings = spec.entries
            };
            manifest.prefabs.Add(item);
        }

        private static bool ValidateAniResource(string resourcePath)
        {
            string root = Path.Combine(Application.streamingAssetsPath, CocosAniPlayer.StreamingRoot);
            string ani = Path.Combine(root, resourcePath + ".ani");
            string png = Path.Combine(root, resourcePath + ".png");
            if (!File.Exists(ani) || !File.Exists(png)) return false;
            CocosAniData.Parse(File.ReadAllBytes(ani));
            return true;
        }

        private static void BuildAcceptanceScene(List<PrefabSpec> specs)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.025f, 0.05f, 1f);
            GameObject lightObject = new GameObject("Directional Light", typeof(Light));
            lightObject.GetComponent<Light>().type = LightType.Directional;

            GameObject canvasObject = new GameObject("CocosUiAniBindingsAcceptance", typeof(RectTransform),
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiAniBindingDemo));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 100f;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject background = CreateRect("Background", canvasObject.transform, Vector2.zero, new Vector2(1920f, 1080f));
            background.AddComponent<Image>().color = new Color(0.015f, 0.025f, 0.05f, 1f);
            CreateText("Title", background.transform, "Cocos CSB Dynamic ANI Binding Acceptance", font, 30,
                new Vector2(0f, 505f), new Vector2(1500f, 52f)).color = new Color(0.58f, 0.88f, 1f, 1f);

            Vector2[] positions = { new Vector2(-430f, 235f), new Vector2(430f, 235f), new Vector2(-430f, -225f), new Vector2(430f, -225f) };
            string[] labels = { "WorldMapLayer  |  UI/role", "CurMapLayer  |  role + quest states", "GameLayer  |  UI/shaizi", "UImainLayer  |  green_experience" };
            List<CocosUiAniBindingSet> sets = new List<CocosUiAniBindingSet>();
            for (int i = 0; i < specs.Count; i++)
            {
                GameObject holder = CreateRect("Card_" + i, background.transform, positions[i], new Vector2(820f, 410f));
                holder.AddComponent<Image>().color = new Color(0.045f, 0.07f, 0.12f, 0.97f);
                holder.AddComponent<RectMask2D>();
                CreateText("Label", holder.transform, labels[i], font, 18, new Vector2(0f, 184f), new Vector2(790f, 34f)).color = Color.white;
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(specs[i].prefabPath);
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, holder.transform);
                RectTransform rect = instance.GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(-367f, -206f);
                rect.localScale = Vector3.one * 0.55f;
                sets.Add(instance.GetComponent<CocosUiAniBindingSet>());
            }
            Text status = CreateText("RuntimeStatus", background.transform, "WAITING FOR PLAY MODE", font, 22,
                new Vector2(0f, -505f), new Vector2(1600f, 60f));
            status.color = new Color(0.42f, 1f, 0.62f, 1f);
            canvasObject.GetComponent<CocosUiAniBindingDemo>().Configure(sets, status);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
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

        private static void WriteOutputs(BindingManifest manifest, BuildReport report)
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/CsbBindings"));
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "csb_ani_binding_manifest.json"), JsonUtility.ToJson(manifest, true));
            File.WriteAllText(Path.Combine(output, "csb_ani_binding_build_report.json"), JsonUtility.ToJson(report, true));
        }

        private static string HashWorkspaceFile(string workspaceRelative)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../", workspaceRelative));
            return HashFile(path);
        }

        private static string HashFile(string path)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}
