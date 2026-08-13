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
    public static class CocosMainWorldInteractionBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity";
        private const string EffectAssetPath = "Assets/ProjectX/Migration/Data/MainWorld/effect_scene.bytes";
        private const int MapId = 1;

        [Serializable]
        private sealed class Report
        {
            public string generatedAtUtc;
            public string scenePath;
            public string sourceEffectConfig;
            public string sourceEffectRuntime;
            public string sourcePathfinder;
            public string effectSceneSha256;
            public int sourceAniFiles;
            public int sourcePngFiles;
            public int mapRecords;
            public int mapPlacements;
            public int loadedPlacements;
            public bool eightDirectionAStarPassed;
            public bool cornerCutPrevented;
            public bool blockedTargetResolved;
            public bool clickMovementCompleted;
            public bool targetMarkerBelowPlayer;
            public bool targetMarkerHiddenAfterArrival;
            public int testedPathNodes;
            public List<CaptureResult> screenshots = new List<CaptureResult>();
            public List<string> errors = new List<string>();
        }

        [Serializable]
        private sealed class CaptureResult
        {
            public string name;
            public string path;
            public string sha256;
            public long bytes;
        }

        [MenuItem("ProjectX/Cocos ANI/Integrate Main World Effects And Click Move")]
        public static void Build()
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/MainWorldInteraction"));
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                scenePath = ScenePath,
                sourceEffectConfig = "client/ProjectX/frameworks/runtime-src/Classes/Game/Data/GameDataMgr.cpp:646-707",
                sourceEffectRuntime = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/MapEffectNode.cpp:28-102",
                sourcePathfinder = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/Astar.cpp:337-665"
            };

            try
            {
                ImportReadOnlySources(report);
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
                CocosMapCharacterMotor motor = playerObject.GetComponent<CocosMapCharacterMotor>();
                CocosMapCameraFollow cameraFollow = camera.GetComponent<CocosMapCameraFollow>();
                TextAsset effectAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(EffectAssetPath);
                collision.Initialize();
                Check(collision.IsLoaded, "Map 1 collision bytes were not initialized after scene reload.", report);

                RemoveExisting(mapRoot, "SceneEffects");
                RemoveExisting(mapRoot, "ClickMoveTargetMarker");
                CocosMapClickToMove oldClick = runtimeObject.GetComponent<CocosMapClickToMove>();
                if (oldClick != null) UnityEngine.Object.DestroyImmediate(oldClick);

                GameObject effectsObject = new GameObject("SceneEffects", typeof(RectTransform), typeof(CocosSceneEffectLayer));
                RectTransform effectsRect = effectsObject.GetComponent<RectTransform>();
                effectsRect.SetParent(mapRoot, false);
                effectsRect.anchorMin = effectsRect.anchorMax = effectsRect.pivot = Vector2.zero;
                effectsRect.sizeDelta = Vector2.zero;
                effectsRect.anchoredPosition = Vector2.zero;
                effectsRect.SetSiblingIndex(playerRoot.GetSiblingIndex());
                CocosSceneEffectLayer effects = effectsObject.GetComponent<CocosSceneEffectLayer>();
                effects.Configure(effectAsset, MapId, collision, mapRoot);
                Check(effects.Rebuild(), "One or more map 1 ANI effects failed to load.", report);
                report.mapRecords = effects.RecordCount;
                report.mapPlacements = effects.PlacementCount;
                report.loadedPlacements = effects.LoadedCount;
                Check(report.mapRecords == 10, "Map 1 effect record count mismatch.", report);
                Check(report.mapPlacements == 13 && report.loadedPlacements == 13, "Map 1 effect placement count mismatch.", report);

                GameObject markerObject = new GameObject("ClickMoveTargetMarker", typeof(RectTransform), typeof(CocosAniPlayer));
                RectTransform marker = markerObject.GetComponent<RectTransform>();
                marker.SetParent(mapRoot, false);
                marker.anchorMin = marker.anchorMax = marker.pivot = Vector2.zero;
                marker.sizeDelta = Vector2.zero;
                marker.localScale = Vector3.one;
                marker.SetSiblingIndex(playerRoot.GetSiblingIndex());
                report.targetMarkerBelowPlayer = marker.GetSiblingIndex() < playerRoot.GetSiblingIndex();
                Check(report.targetMarkerBelowPlayer, "Click target marker must render below the player root.", report);
                Check(markerObject.GetComponent<CocosAniPlayer>().ConfigureAndLoad("UI/npcxuanzhong", 0, true),
                    "Click target marker ANI failed to load.", report);

                CocosMapClickToMove click = runtimeObject.AddComponent<CocosMapClickToMove>();
                click.Configure(mapRoot, playerRoot, motor, collision, camera, marker);
                VerifyPathfinding(click, collision, playerRoot, report);

                Vector2 savedPosition = playerRoot.anchoredPosition;
                CaptureAtEffect(camera, cameraFollow, collision, playerRoot, click, new Vector2(1586f, 1338f),
                    "MainWorld_Effect_Huaban", output, report);
                CaptureAtEffect(camera, cameraFollow, collision, playerRoot, click, new Vector2(1699f, 749f),
                    "MainWorld_Effect_Denglong", output, report);
                CaptureAtEffect(camera, cameraFollow, collision, playerRoot, click, new Vector2(612f, 588f),
                    "MainWorld_Effect_Foxiang", output, report);
                Check(report.screenshots.Count == 3, "Expected three main-world interaction screenshots.", report);

                click.CancelPath(true);
                playerRoot.anchoredPosition = savedPosition;
                cameraFollow.SnapNow();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "main_world_interaction_acceptance_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Main-world effects/click movement acceptance failed: " + string.Join(" | ", report.errors));
            Debug.Log("Main-world effects/click movement passed: effects=" + report.loadedPlacements + "/" + report.mapPlacements +
                ", pathNodes=" + report.testedPathNodes + ", screenshots=" + report.screenshots.Count);
        }

        private static void ImportReadOnlySources(Report report)
        {
            string steamRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game"));
            string sourceEffects = Path.Combine(steamRoot, "res/map/mapEffect");
            string targetEffects = Path.Combine(Application.streamingAssetsPath, "ProjectX/CocosAnimations/map/mapEffect");
            string sourceConfig = Path.Combine(steamRoot, "res/ConfigData/effect_scene.dat");
            string targetConfig = Path.Combine(Application.dataPath, "ProjectX/Migration/Data/MainWorld/effect_scene.bytes");
            Directory.CreateDirectory(targetEffects);
            Directory.CreateDirectory(Path.GetDirectoryName(targetConfig));
            foreach (string source in Directory.GetFiles(sourceEffects))
            {
                string extension = Path.GetExtension(source);
                if (!extension.Equals(".ani", StringComparison.OrdinalIgnoreCase) &&
                    !extension.Equals(".png", StringComparison.OrdinalIgnoreCase)) continue;
                File.Copy(source, Path.Combine(targetEffects, Path.GetFileName(source)), true);
            }
            File.Copy(sourceConfig, targetConfig, true);
            report.sourceAniFiles = Directory.GetFiles(targetEffects, "*.ani").Length;
            report.sourcePngFiles = Directory.GetFiles(targetEffects, "*.png").Length;
            report.effectSceneSha256 = Hash(File.ReadAllBytes(targetConfig));
            Check(report.sourceAniFiles == 43 && report.sourcePngFiles == 43, "Map effect ANI/PNG source pair count mismatch.", report);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        }

        private static void VerifyPathfinding(CocosMapClickToMove click, CocosMapCollisionGrid collision,
            RectTransform playerRoot, Report report)
        {
            Vector2 saved = playerRoot.anchoredPosition;
            Vector2 startCocos = collision.VisualToCocos(saved);
            Vector2 target = FindReachableTarget(click, collision, startCocos, 8);
            Check(click.RequestMoveToCocos(target), "A* could not build a representative map 1 path.", report);
            report.testedPathNodes = click.PathNodeCount;
            report.eightDirectionAStarPassed = click.PathNodeCount >= 8;
            report.cornerCutPrevented = ValidateCornerRules(click.VisualPath, collision);
            Check(report.eightDirectionAStarPassed, "Representative A* path was unexpectedly short.", report);
            Check(report.cornerCutPrevented, "A* path cut across a blocked corner.", report);
            int safety = 0;
            while (click.HasPath && safety++ < 10000) click.TickPath(1f / 60f);
            report.clickMovementCompleted = !click.HasPath &&
                Vector2.Distance(playerRoot.anchoredPosition, collision.CocosToVisual(click.EffectiveTarget)) < 1f;
            Check(report.clickMovementCompleted, "Click path did not complete at its effective target.", report);
            report.targetMarkerHiddenAfterArrival = !click.TargetMarkerVisible;
            Check(report.targetMarkerHiddenAfterArrival, "Click target marker remained visible after arrival.", report);

            Vector2 blocked = FindBlockedTileCenter(collision);
            Check(!collision.CanWalkCocosPosition(blocked), "Map 1 no longer contains a blocked tile for target resolution test.", report);
            click.RequestMoveToCocos(blocked);
            report.blockedTargetResolved = collision.CanWalkCocosPosition(click.EffectiveTarget) &&
                Vector2.Distance(blocked, click.EffectiveTarget) > 0.1f;
            Check(report.blockedTargetResolved, "Blocked click target was not resolved to a walkable tile.", report);
            click.CancelPath(true);
            playerRoot.anchoredPosition = saved;
        }

        private static Vector2 FindReachableTarget(CocosMapClickToMove click, CocosMapCollisionGrid collision,
            Vector2 start, int minimumTileDistance)
        {
            List<Vector2> path = new List<Vector2>();
            int startX = (int)(start.x / CocosMapCharacterMotor.CocosTileSize);
            int startY = (int)(start.y / CocosMapCharacterMotor.CocosTileSize);
            for (int y = 0; y < collision.GridHeight; y++)
                for (int x = 0; x < collision.GridWidth; x++)
                {
                    if (!collision.CanWalkTile(x, y) || Mathf.Abs(x - startX) + Mathf.Abs(y - startY) < minimumTileDistance) continue;
                    Vector2 target = new Vector2((x + 0.5f) * 32f, (y + 0.5f) * 32f);
                    if (click.TryBuildPath(start, target, path) && path.Count >= 8) return target;
                }
            throw new InvalidOperationException("No representative walkable target was found on map 1.");
        }

        private static bool ValidateCornerRules(IReadOnlyList<Vector2> path, CocosMapCollisionGrid collision)
        {
            Vector2 previous = collision.VisualToCocos(path.Count > 0 ? path[0] : Vector2.zero);
            for (int i = 1; i < path.Count; i++)
            {
                Vector2 next = collision.VisualToCocos(path[i]);
                int previousX = (int)(previous.x / 32f);
                int previousY = (int)(previous.y / 32f);
                int nextX = (int)(next.x / 32f);
                int nextY = (int)(next.y / 32f);
                if (previousX != nextX && previousY != nextY &&
                    (!collision.CanWalkTile(nextX, previousY) || !collision.CanWalkTile(previousX, nextY))) return false;
                previous = next;
            }
            return path.Count > 0;
        }

        private static Vector2 FindBlockedTileCenter(CocosMapCollisionGrid collision)
        {
            for (int y = 0; y < collision.GridHeight; y++)
                for (int x = 0; x < collision.GridWidth; x++)
                    if (!collision.CanWalkTile(x, y)) return new Vector2((x + 0.5f) * 32f, (y + 0.5f) * 32f);
            return Vector2.zero;
        }

        private static void CaptureAtEffect(Camera camera, CocosMapCameraFollow follow, CocosMapCollisionGrid collision,
            RectTransform playerRoot, CocosMapClickToMove click, Vector2 cocosEffectPosition, string name,
            string output, Report report)
        {
            playerRoot.anchoredPosition = collision.CocosToVisual(collision.FindNearestWalkableCocosPosition(cocosEffectPosition));
            Vector2 clickTarget = collision.FindNearestWalkableCocosPosition(cocosEffectPosition + new Vector2(160f, 64f));
            click.RequestMoveToCocos(clickTarget);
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

        private static void RemoveExisting(RectTransform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null) UnityEngine.Object.DestroyImmediate(child.gameObject);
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
