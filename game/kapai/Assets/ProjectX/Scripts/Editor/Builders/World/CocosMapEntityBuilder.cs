using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectX.Migration.Editor
{
    public static class CocosMapEntityBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity";
        private const string ProfilePath = "Assets/ProjectX/Migration/Data/MainWorld/map1_entities.json";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MapNpcEntity.prefab";

        [Serializable]
        private sealed class Report
        {
            public string generatedAtUtc;
            public string sourceNpcParser;
            public string sourceNpcVisual;
            public string sourceMonsterParser;
            public string sourceServerNpc;
            public string scenePath;
            public string prefabPath;
            public string profilePath;
            public int mapId;
            public int npcCount;
            public int monsterCount;
            public int exactSpawnPassed;
            public int idleAnimationPassed;
            public int npcEffectPassed;
            public bool playerDepthItemPassed;
            public bool sharedYDepthPassed;
            public bool markerBelowActorsPassed;
            public bool prefabPassed;
            public bool runtimeProfileIndependent;
            public bool sourceHashesPassed;
            public List<CaptureResult> screenshots = new List<CaptureResult>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [Serializable]
        private sealed class CaptureResult
        {
            public string name;
            public string path;
            public string sha256;
            public long bytes;
        }

        [MenuItem("ProjectX/Cocos ANI/Integrate Main World Map Entities")]
        public static void Build()
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/MapEntities"));
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                sourceNpcParser = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/MapObjNode.cpp:2781-2859",
                sourceNpcVisual = "client/ProjectX/frameworks/runtime-src/Classes/Game/MapObj/MapObjChildNode.cpp:42-350",
                sourceMonsterParser = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/MapObjNode.cpp:2204-2249",
                sourceServerNpc = "server/src/npc_manager.cpp:11-35,38-74",
                scenePath = ScenePath,
                prefabPath = PrefabPath,
                profilePath = ProfilePath,
                mapId = 1
            };

            try
            {
                AssetDatabase.ImportAsset(ProfilePath, ImportAssetOptions.ForceSynchronousImport);
                TextAsset profileAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(ProfilePath);
                Check(profileAsset != null, "Map 1 entity profile is missing.", report);
                CocosMapEntityProfile profile = profileAsset != null
                    ? JsonUtility.FromJson<CocosMapEntityProfile>(profileAsset.text)
                    : null;
                Check(profile != null && profile.mapId == 1, "Map 1 entity profile is invalid.", report);
                if (report.errors.Count > 0) throw new InvalidOperationException(string.Join(" | ", report.errors));

                ValidateSourceHashes(profile, report);
                CocosMapEntityView prefab = BuildPrefab(report);
                Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                GameObject mapObject = GameObject.Find("MainWorldMap");
                GameObject playerObject = GameObject.Find("MainCharacterWorldPlayer");
                GameObject runtimeObject = GameObject.Find("MainWorldRuntime");
                Camera camera = Camera.main;
                Check(mapObject != null && playerObject != null && runtimeObject != null && camera != null,
                    "Formal main-world scene objects are missing.", report);
                if (report.errors.Count > 0) throw new InvalidOperationException(string.Join(" | ", report.errors));

                RectTransform mapRoot = mapObject.GetComponent<RectTransform>();
                RectTransform playerRoot = playerObject.GetComponent<RectTransform>();
                CocosMapCollisionGrid collision = mapObject.GetComponent<CocosMapCollisionGrid>();
                CocosMapCameraFollow follow = camera.GetComponent<CocosMapCameraFollow>();
                collision.Initialize();
                Check(collision.IsLoaded, "Map collision grid is not loaded.", report);

                CocosMapDepthLayer depthLayer = mapObject.GetComponent<CocosMapDepthLayer>();
                if (depthLayer == null) depthLayer = mapObject.AddComponent<CocosMapDepthLayer>();
                CocosMapDepthItem playerDepth = playerObject.GetComponent<CocosMapDepthItem>();
                if (playerDepth == null) playerDepth = playerObject.AddComponent<CocosMapDepthItem>();
                playerDepth.Configure(collision);

                CocosMapEntityLayer entityLayer = runtimeObject.GetComponent<CocosMapEntityLayer>();
                if (entityLayer == null) entityLayer = runtimeObject.AddComponent<CocosMapEntityLayer>();
                entityLayer.Configure(profileAsset, collision, mapRoot, prefab);
                Check(entityLayer.Rebuild(), "Map entities could not be rebuilt.", report);
                depthLayer.SortNow();
                Verify(profile, entityLayer, collision, playerDepth, depthLayer, mapRoot, playerRoot, report);

                Vector2 savedPlayer = playerRoot.anchoredPosition;
                CaptureNearNpc(camera, follow, collision, playerRoot, new Vector2(888f, 1240f), "MapEntities_NanJiXianWeng", output, report);
                CaptureNearNpc(camera, follow, collision, playerRoot, new Vector2(1437f, 831f), "MapEntities_LianHua", output, report);
                CaptureNearNpc(camera, follow, collision, playerRoot, new Vector2(2380f, 750f), "MapEntities_VillageEast", output, report);
                playerRoot.anchoredPosition = savedPlayer;
                follow.SnapNow();
                depthLayer.SortNow();
                Check(report.screenshots.Count == 3, "Expected three entity screenshots.", report);

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                VerifyReload(report);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "map_entities_acceptance_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Map entity acceptance failed: " + string.Join(" | ", report.errors));
            Debug.Log("Map entities passed: npc=" + report.npcCount + ", monster=" + report.monsterCount +
                ", exactSpawn=" + report.exactSpawnPassed + "/5, screenshots=" + report.screenshots.Count);
        }

        private static CocosMapEntityView BuildPrefab(Report report)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            GameObject root = new GameObject("MapNpcEntity", typeof(RectTransform), typeof(CocosMapEntityView), typeof(CocosMapDepthItem));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceSynchronousImport);
            GameObject saved = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            CocosMapEntityView prefab = saved != null ? saved.GetComponent<CocosMapEntityView>() : null;
            report.prefabPassed = prefab != null && saved.GetComponent<CocosMapDepthItem>() != null;
            Check(report.prefabPassed, "Map NPC prefab was not saved with required components.", report);
            return prefab;
        }

        private static void ValidateSourceHashes(CocosMapEntityProfile profile, Report report)
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../.."));
            string config = Path.Combine(root, "concept/data/excel/常规配置");
            report.sourceHashesPassed =
                Hash(File.ReadAllBytes(Path.Combine(config, "npc_instance.xlsx"))) == profile.npcInstanceSourceSha256 &&
                Hash(File.ReadAllBytes(Path.Combine(config, "npc_template.xlsx"))) == profile.npcTemplateSourceSha256 &&
                Hash(File.ReadAllBytes(Path.Combine(config, "monster_distribution.xlsx"))) == profile.monsterDistributionSourceSha256 &&
                Hash(File.ReadAllBytes(Path.Combine(config, "monster.xlsx"))) == profile.monsterBasicSourceSha256;
            Check(report.sourceHashesPassed, "Entity profile source workbook hashes changed.", report);
            report.runtimeProfileIndependent = AssetDatabase.GetAssetPath(AssetDatabase.LoadAssetAtPath<TextAsset>(ProfilePath)) == ProfilePath &&
                JsonUtility.ToJson(profile).IndexOf("steam_game", StringComparison.OrdinalIgnoreCase) < 0;
            Check(report.runtimeProfileIndependent, "Runtime entity profile depends on an external path.", report);
        }

        private static void Verify(CocosMapEntityProfile profile, CocosMapEntityLayer layer,
            CocosMapCollisionGrid collision, CocosMapDepthItem playerDepth, CocosMapDepthLayer depthLayer,
            RectTransform mapRoot, RectTransform playerRoot, Report report)
        {
            report.npcCount = layer.NpcCount;
            report.monsterCount = layer.MonsterCount;
            Check(profile.npcs.Length == 5 && report.npcCount == 5, "Map 1 must contain exactly five base NPCs.", report);
            Check(profile.monsters.Length == 0 && report.monsterCount == 0, "Map 1 must not fabricate monsters.", report);
            foreach (CocosMapNpcProfile npc in profile.npcs)
            {
                CocosMapEntityView view = layer.Find(CocosMapEntityKind.Npc, npc.instanceId);
                if (view == null) { report.errors.Add("NPC instance missing: " + npc.instanceId); continue; }
                if (view.RequestedSpawn == npc.requestedSpawn && view.EffectiveSpawn == npc.requestedSpawn &&
                    Vector2.Distance(((RectTransform)view.transform).anchoredPosition, collision.CocosToVisual(npc.requestedSpawn)) < 0.01f)
                    report.exactSpawnPassed++;
                else report.errors.Add("NPC spawn was altered: " + npc.instanceId);
                if (view.AnimationPlayer != null && view.AnimationPlayer.IsLoaded && view.ExpectedActionIndex == 0)
                    report.idleAnimationPassed++;
                else report.errors.Add("NPC idle animation failed: " + npc.instanceId);
                if (npc.pictureId >= 50 && view.NpcEffectPlayer != null && view.NpcEffectPlayer.IsLoaded)
                    report.npcEffectPassed++;
                else report.errors.Add("NPC source effect failed: " + npc.instanceId);
            }
            report.playerDepthItemPassed = playerDepth != null;
            Check(report.playerDepthItemPassed, "Player is not participating in map Y-depth sorting.", report);
            depthLayer.SortNow();
            report.sharedYDepthPassed = playerRoot.parent == mapRoot && mapRoot.GetComponent<CocosMapDepthLayer>() != null;
            Check(report.sharedYDepthPassed, "Player and map entities do not share the same Y-depth layer.", report);
            Transform marker = mapRoot.Find("ClickMoveTargetMarker");
            int lowestActorIndex = playerRoot.GetSiblingIndex();
            foreach (CocosMapEntityView entity in layer.Entities)
                lowestActorIndex = Mathf.Min(lowestActorIndex, entity.transform.GetSiblingIndex());
            report.markerBelowActorsPassed = marker == null || marker.GetSiblingIndex() < lowestActorIndex;
            Check(report.markerBelowActorsPassed, "Click marker is not below all actor nodes.", report);
        }

        private static void VerifyReload(Report report)
        {
            GameObject runtime = GameObject.Find("MainWorldRuntime");
            GameObject map = GameObject.Find("MainWorldMap");
            GameObject player = GameObject.Find("MainCharacterWorldPlayer");
            CocosMapEntityLayer layer = runtime != null ? runtime.GetComponent<CocosMapEntityLayer>() : null;
            Check(layer != null && layer.NpcCount == 5 && layer.MonsterCount == 0, "Entity layer did not survive scene reload.", report);
            Check(map != null && map.GetComponent<CocosMapDepthLayer>() != null && player != null && player.GetComponent<CocosMapDepthItem>() != null,
                "Shared Y-depth components did not survive scene reload.", report);
        }

        private static void CaptureNearNpc(Camera camera, CocosMapCameraFollow follow, CocosMapCollisionGrid collision,
            RectTransform playerRoot, Vector2 cocosPosition, string name, string output, Report report)
        {
            playerRoot.anchoredPosition = collision.CocosToVisual(collision.FindNearestWalkableCocosPosition(cocosPosition + new Vector2(80f, -32f)));
            follow.SnapNow();
            RenderTexture target = null;
            Texture2D texture = null;
            RenderTexture previous = RenderTexture.active;
            try
            {
                target = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(960, 540, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                texture.Apply(false, false);
                byte[] png = texture.EncodeToPNG();
                string directory = Path.Combine(output, "Screenshots");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, name + "__960x540.png");
                File.WriteAllBytes(path, png);
                report.screenshots.Add(new CaptureResult { name = name, path = path, sha256 = Hash(png), bytes = png.LongLength });
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                if (texture != null) UnityEngine.Object.DestroyImmediate(texture);
                if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
            }
        }

        private static string Hash(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty).ToLowerInvariant();
        }

        private static void Check(bool condition, string error, Report report)
        {
            if (!condition) report.errors.Add(error);
        }
    }
}
