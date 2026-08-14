using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosMainWorldBuilder
    {
        private const int MapId = 1;
        private const int MapPictureId = 1;
        private const int MapWidth = 3000;
        private const int MapHeight = 1613;
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosMainWorld.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MainCharacterWorldPlayer.prefab";
        private const string DataDirectory = "Assets/ProjectX/Migration/Data/MainWorld";
        private const string ProfileAssetPath = DataDirectory + "/main_character_profile.json";
        private const string BlockAssetPath = DataDirectory + "/map1.bytes";
        private const string TileDirectory = DataDirectory + "/Map1";

        private static string SteamGameRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game"));
        private static string PlayerSource => Path.Combine(SteamGameRoot, "player_data.json");
        private static string EquipmentSource => Path.Combine(SteamGameRoot, "gm_data.json");
        private static string BlockSource => Path.Combine(SteamGameRoot, "res/map/map_block/map1.map");
        private static string TileSource(int index) => Path.Combine(SteamGameRoot, "res/map/map_image/map1_" + index.ToString("00") + ".jpg");

        [Serializable]
        private sealed class Report
        {
            public string generatedAtUtc;
            public string sourceGameMapLayer;
            public string sourceMapNode;
            public string sourceRoleInit;
            public string scenePath;
            public string prefabPath;
            public string profileAssetPath;
            public string blockAssetPath;
            public string playerSourceSha256;
            public string equipmentSourceSha256;
            public string blockSourceSha256;
            public int mapWidth;
            public int mapHeight;
            public int gridWidth;
            public int gridHeight;
            public int walkableTiles;
            public int blockedTiles;
            public int mapSlicesPassed;
            public int mapSlicesTotal = 6;
            public Vector2 requestedSpawn;
            public bool requestedSpawnWalkable;
            public Vector2 effectiveSpawn;
            public bool effectiveSpawnWalkable;
            public bool runtimeProfileIndependent;
            public bool collisionBlockedMovement;
            public bool walkableMovementPassed;
            public bool cameraClampPassed;
            public int appearanceRefreshPassed;
            public int appearanceRefreshTotal = 2;
            public bool buildEntryPassed;
            public bool prefabLoadPassed;
            public bool sceneReloadPassed;
            public CocosMainCharacterData resolvedCharacter;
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

        private sealed class SceneObjects
        {
            public Camera camera;
            public CocosMapCameraFollow cameraFollow;
            public RectTransform playerRoot;
            public CocosMainCharacterController character;
            public CocosMapCharacterMotor motor;
            public CocosMapCollisionGrid collision;
            public CocosCharacterProfileProvider provider;
            public CocosMainWorldController world;
            public List<RectTransform> tileRects;
        }

        [MenuItem("ProjectX/Cocos ANI/Build Formal Main World")]
        public static void Build()
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/MainWorld"));
            string screenshotDirectory = Path.Combine(output, "Screenshots");
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                sourceGameMapLayer = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/GameMapLayer.cpp:471-530,570-615",
                sourceMapNode = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/MapNode.cpp:18-43,91-170",
                sourceRoleInit = "client/ProjectX/frameworks/runtime-src/Classes/Game/Local/LocalServer.cpp:336-345",
                scenePath = ScenePath,
                prefabPath = PrefabPath,
                profileAssetPath = ProfileAssetPath,
                blockAssetPath = BlockAssetPath,
                mapWidth = MapWidth,
                mapHeight = MapHeight
            };

            try
            {
                ImportReadOnlySources(report);
                TextAsset profileAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(ProfileAssetPath);
                TextAsset blockAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(BlockAssetPath);
                Check(profileAsset != null, "Unity-owned runtime profile was not imported.", report);
                Check(blockAsset != null, "Map block asset was not imported.", report);
                if (report.errors.Count > 0) throw new InvalidOperationException(string.Join(" | ", report.errors));

                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                SceneObjects objects = BuildScene(profileAsset, blockAsset, report);
                Verify(objects, report);
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                EditorSceneManager.SaveScene(scene, ScenePath);
                ConfigureBuildEntry(report);
                AssetDatabase.SaveAssets();

                Capture(objects, screenshotDirectory, "MainWorld_Spawn", report);
                objects.motor.SetKeyboardInputEnabled(false);
                objects.motor.Step(Vector2.right, 0.45f);
                Capture(objects, screenshotDirectory, "MainWorld_Run_Right", report);
                objects.motor.Step(Vector2.zero, 0.1f);
                objects.world.ApplyAppearance(1, 1, 1, 1);
                Capture(objects, screenshotDirectory, "MainWorld_Runtime_Appearance", report);
                RestoreOriginalAppearance(objects, report.resolvedCharacter);
                objects.playerRoot.anchoredPosition = objects.collision.CocosToVisual(objects.world.EffectiveSpawn);
                objects.character.SetDirection(CocosModelFace.Down);
                objects.character.SetMoveState(false);
                objects.motor.SetKeyboardInputEnabled(true);
                objects.cameraFollow.SnapNow();
                EditorSceneManager.SaveScene(scene, ScenePath);
                Check(report.screenshots.Count == 3, "Expected three formal main-world screenshots.", report);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                VerifyReloadedScene(report);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "main_world_acceptance_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Formal main world acceptance failed: " + string.Join(" | ", report.errors));
            Debug.Log("Formal main world passed: slices=" + report.mapSlicesPassed + "/6, grid=" + report.gridWidth + "x" + report.gridHeight + ", screenshots=" + report.screenshots.Count);
        }

        private static void ImportReadOnlySources(Report report)
        {
            byte[] playerBytes = ReadRequired(PlayerSource);
            byte[] equipmentBytes = ReadRequired(EquipmentSource);
            byte[] blockBytes = ReadRequired(BlockSource);
            report.playerSourceSha256 = Hash(playerBytes);
            report.equipmentSourceSha256 = Hash(equipmentBytes);
            report.blockSourceSha256 = Hash(blockBytes);
            report.resolvedCharacter = CocosMainCharacterData.Resolve(
                System.Text.Encoding.UTF8.GetString(playerBytes), System.Text.Encoding.UTF8.GetString(equipmentBytes));

            CocosUnityCharacterProfile profile = new CocosUnityCharacterProfile
            {
                playerName = report.resolvedCharacter.playerName,
                level = report.resolvedCharacter.level,
                professional = report.resolvedCharacter.professional,
                weaponId = report.resolvedCharacter.weaponId,
                weaponEffectId = report.resolvedCharacter.weaponEffectId,
                mountId = report.resolvedCharacter.mountId,
                wingId = report.resolvedCharacter.wingId,
                artifactId = report.resolvedCharacter.artifactId,
                mapId = MapId,
                mapPictureId = MapPictureId,
                requestedSpawn = new Vector2(100f, 100f),
                spawnFace = CocosModelFace.Down,
                appearanceSource = report.resolvedCharacter.weaponEffectSource,
                playerSourceSha256 = report.playerSourceSha256,
                equipmentSourceSha256 = report.equipmentSourceSha256
            };

            string dataFullPath = AssetPathToFullPath(DataDirectory);
            Directory.CreateDirectory(dataFullPath);
            Directory.CreateDirectory(AssetPathToFullPath(TileDirectory));
            File.WriteAllText(AssetPathToFullPath(ProfileAssetPath), JsonUtility.ToJson(profile, true));
            File.WriteAllBytes(AssetPathToFullPath(BlockAssetPath), blockBytes);
            for (int i = 1; i <= 6; i++) File.Copy(TileSource(i), AssetPathToFullPath(TileAssetPath(i)), true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            for (int i = 1; i <= 6; i++) ConfigureTileImporter(TileAssetPath(i));
            AssetDatabase.ImportAsset(ProfileAssetPath, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(BlockAssetPath, ImportAssetOptions.ForceSynchronousImport);
        }

        private static SceneObjects BuildScene(TextAsset profileAsset, TextAsset blockAsset, Report report)
        {
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CocosMapCameraFollow));
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;

            GameObject canvasObject = new GameObject("MainWorldMap", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CocosMapCollisionGrid), typeof(CocosMapMovementDemoDriver));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            RectTransform mapRect = canvasObject.GetComponent<RectTransform>();
            mapRect.pivot = Vector2.zero;
            mapRect.anchorMin = mapRect.anchorMax = Vector2.zero;
            mapRect.sizeDelta = new Vector2(MapWidth, MapHeight);
            mapRect.position = Vector3.zero;
            mapRect.localScale = Vector3.one * 0.01f;

            CocosMapCollisionGrid collision = canvasObject.GetComponent<CocosMapCollisionGrid>();
            collision.Configure(blockAsset, new Vector2(MapWidth, MapHeight));
            List<RectTransform> tileRects = BuildMapSlices(mapRect);

            GameObject player = new GameObject("MainCharacterWorldPlayer", typeof(RectTransform), typeof(CocosCharacterProfileProvider), typeof(CocosMainCharacterController), typeof(CocosMapCharacterMotor));
            RectTransform playerRect = player.GetComponent<RectTransform>();
            playerRect.SetParent(mapRect, false);
            playerRect.anchorMin = playerRect.anchorMax = playerRect.pivot = Vector2.zero;
            playerRect.sizeDelta = Vector2.zero;

            GameObject modelObject = new GameObject("CompositeModel", typeof(RectTransform), typeof(CocosModelAniPlayer));
            RectTransform modelRect = modelObject.GetComponent<RectTransform>();
            modelRect.SetParent(playerRect, false);
            modelRect.anchorMin = modelRect.anchorMax = modelRect.pivot = new Vector2(0.5f, 0f);
            modelRect.sizeDelta = Vector2.zero;
            modelRect.localScale = Vector3.one * 1.35f;

            CocosCharacterProfileProvider provider = player.GetComponent<CocosCharacterProfileProvider>();
            provider.Configure(profileAsset);
            CocosMainCharacterController character = player.GetComponent<CocosMainCharacterController>();
            CocosMapCharacterMotor motor = player.GetComponent<CocosMapCharacterMotor>();
            if (!character.Configure(provider.Current.ToCharacterData(), provider.Current.spawnFace, false))
                throw new InvalidOperationException(character.Model != null ? character.Model.LoadError : "Player prefab model initialization failed.");
            motor.Configure(character, playerRect, 220f, Vector2.zero, true);

            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            PrefabUtility.SaveAsPrefabAsset(player, PrefabPath);

            CocosMapCameraFollow follow = cameraObject.GetComponent<CocosMapCameraFollow>();
            follow.Configure(playerRect, 8f, new Vector3(0f, 0f, -10f));
            follow.ConfigureBounds(new Rect(0f, 0f, MapWidth * 0.01f, MapHeight * 0.01f));

            GameObject runtimeObject = new GameObject("MainWorldRuntime", typeof(CocosMainWorldController));
            CocosMainWorldController world = runtimeObject.GetComponent<CocosMainWorldController>();
            world.Configure(provider, collision, character, motor, follow, playerRect);
            if (!world.Initialize()) throw new InvalidOperationException(character.Model != null ? character.Model.LoadError : "Main-world initialization failed.");

            CocosMapMovementDemoDriver demo = canvasObject.GetComponent<CocosMapMovementDemoDriver>();
            demo.Configure(motor);
            demo.enabled = false;
            follow.SnapNow();
            return new SceneObjects
            {
                camera = camera,
                cameraFollow = follow,
                playerRoot = playerRect,
                character = character,
                motor = motor,
                collision = collision,
                provider = provider,
                world = world,
                tileRects = tileRects
            };
        }

        private static List<RectTransform> BuildMapSlices(RectTransform parent)
        {
            List<RectTransform> result = new List<RectTransform>();
            float currentX = 0f;
            float currentY = 0f;
            for (int loadedIndex = 0; loadedIndex < 6; loadedIndex++)
            {
                int fileIndex = 6 - loadedIndex;
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(TileAssetPath(fileIndex));
                if (sprite == null) throw new FileNotFoundException("Imported map slice is missing.", TileAssetPath(fileIndex));
                Vector2 size = sprite.rect.size;
                GameObject tile = new GameObject("MapSlice_" + fileIndex.ToString("00"), typeof(RectTransform), typeof(Image));
                RectTransform rect = tile.GetComponent<RectTransform>();
                rect.SetParent(parent, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
                rect.sizeDelta = size;
                rect.anchoredPosition = new Vector2(MapWidth - currentX - size.x, currentY);
                Image image = tile.GetComponent<Image>();
                image.sprite = sprite;
                image.raycastTarget = false;
                result.Add(rect);
                currentX += size.x;
                if (currentX >= MapWidth)
                {
                    currentY += size.y;
                    currentX = 0f;
                }
            }
            return result;
        }

        private static void Verify(SceneObjects objects, Report report)
        {
            report.gridWidth = objects.collision.GridWidth;
            report.gridHeight = objects.collision.GridHeight;
            report.walkableTiles = objects.collision.CountWalkableTiles();
            report.blockedTiles = report.gridWidth * report.gridHeight - report.walkableTiles;
            Check(report.gridWidth == 93 && report.gridHeight == 50, "Map 1 collision grid mismatch.", report);
            Check(report.walkableTiles == 2819 && report.blockedTiles == 1831, "Map 1 walkability counts mismatch.", report);

            Vector2[] expectedPositions =
            {
                new Vector2(2048f, 0f), new Vector2(1024f, 0f), Vector2.zero,
                new Vector2(2048f, 589f), new Vector2(1024f, 589f), new Vector2(0f, 589f)
            };
            for (int i = 0; i < objects.tileRects.Count; i++)
            {
                int before = report.errors.Count;
                Check(Vector2.Distance(objects.tileRects[i].anchoredPosition, expectedPositions[i]) < 0.01f, "Map slice arrangement mismatch at " + i, report);
                if (before == report.errors.Count) report.mapSlicesPassed++;
            }

            report.requestedSpawn = objects.world.RequestedSpawn;
            report.requestedSpawnWalkable = objects.collision.CanWalkCocosPosition(report.requestedSpawn);
            report.effectiveSpawn = objects.world.EffectiveSpawn;
            report.effectiveSpawnWalkable = objects.collision.CanWalkCocosPosition(report.effectiveSpawn);
            Check(report.requestedSpawn == new Vector2(100f, 100f), "RoleInit source spawn was not preserved.", report);
            Check(!report.requestedSpawnWalkable, "Map 1 source spawn expectation changed; audit the local-server fixture.", report);
            Check(report.effectiveSpawnWalkable, "Collision-safe spawn was not walkable.", report);

            report.runtimeProfileIndependent = objects.provider.ProfileAsset != null &&
                AssetDatabase.GetAssetPath(objects.provider.ProfileAsset).StartsWith(DataDirectory, StringComparison.Ordinal) &&
                objects.provider.ProfileAsset.text.IndexOf("steam_game", StringComparison.OrdinalIgnoreCase) < 0;
            Check(report.runtimeProfileIndependent, "Runtime profile still depends on steam_game.", report);

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                CocosMainCharacterController prefabCharacter = prefabRoot.GetComponent<CocosMainCharacterController>();
                report.prefabLoadPassed = prefabCharacter != null && prefabCharacter.Model != null && prefabCharacter.Model.LoadedLayerCount == 5;
                Check(report.prefabLoadPassed, "Formal player prefab did not load all five layers.", report);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }

            objects.motor.SetKeyboardInputEnabled(false);
            Vector2 start = objects.collision.CocosToVisual(report.effectiveSpawn);
            objects.playerRoot.anchoredPosition = start;
            objects.motor.Step(Vector2.right, 0.1f);
            report.walkableMovementPassed = objects.playerRoot.anchoredPosition.x > start.x && objects.character.Model.Face == CocosModelFace.Right && objects.character.Model.IsRunning;
            Check(report.walkableMovementPassed, "Walkable movement/state transition failed.", report);
            objects.motor.Step(Vector2.zero, 0.1f);

            objects.playerRoot.anchoredPosition = start;
            objects.motor.Step(Vector2.left, 0.2f);
            report.collisionBlockedMovement = Vector2.Distance(objects.playerRoot.anchoredPosition, start) < 0.001f;
            Check(report.collisionBlockedMovement, "Blocked tile did not reject movement.", report);

            Vector2 appearancePosition = objects.playerRoot.anchoredPosition;
            objects.world.ApplyAppearance(1, 1, 1, 1);
            if (objects.character.Model.WeaponEffectId == 1 && objects.character.Model.MountId == 1 && objects.character.Model.WingId == 1 && objects.character.Model.ArtifactId == 1)
                report.appearanceRefreshPassed++;
            Check(Vector2.Distance(appearancePosition, objects.playerRoot.anchoredPosition) < 0.001f, "Appearance refresh reset map position.", report);
            RestoreOriginalAppearance(objects, report.resolvedCharacter);
            if (objects.character.Model.WeaponEffectId == report.resolvedCharacter.weaponEffectId && objects.character.Model.MountId == report.resolvedCharacter.mountId &&
                objects.character.Model.WingId == report.resolvedCharacter.wingId && objects.character.Model.ArtifactId == report.resolvedCharacter.artifactId)
                report.appearanceRefreshPassed++;
            Check(report.appearanceRefreshPassed == report.appearanceRefreshTotal, "Runtime appearance refresh/restore failed.", report);

            objects.playerRoot.anchoredPosition = start;
            objects.cameraFollow.SnapNow();
            Vector3 cameraPosition = objects.camera.transform.position;
            float halfHeight = objects.camera.orthographicSize;
            float halfWidth = halfHeight * objects.camera.aspect;
            report.cameraClampPassed = cameraPosition.x >= halfWidth - 0.001f && cameraPosition.x <= MapWidth * 0.01f - halfWidth + 0.001f &&
                cameraPosition.y >= halfHeight - 0.001f && cameraPosition.y <= MapHeight * 0.01f - halfHeight + 0.001f;
            Check(report.cameraClampPassed, "Camera was not clamped inside map bounds.", report);
            objects.motor.SetKeyboardInputEnabled(true);
        }

        private static void ConfigureBuildEntry(Report report)
        {
            EditorBuildSettingsScene[] scenes =
            {
                new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true)
            };
            EditorBuildSettings.scenes = scenes;
            report.buildEntryPassed = EditorBuildSettings.scenes.Length > 0 && EditorBuildSettings.scenes[0].enabled && EditorBuildSettings.scenes[0].path == ScenePath;
            Check(report.buildEntryPassed, "Formal main world is not build scene 0.", report);
        }

        private static void VerifyReloadedScene(Report report)
        {
            CocosMainWorldController world = UnityEngine.Object.FindObjectOfType<CocosMainWorldController>(true);
            int missingScripts = 0;
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                missingScripts += CountMissingScripts(root);
            report.sceneReloadPassed = world != null && world.ProfileProvider != null && world.ProfileProvider.ProfileAsset != null &&
                world.CollisionGrid != null && world.Character != null && world.Motor != null && missingScripts == 0;
            Check(report.sceneReloadPassed, "Formal scene references did not survive save/reload or contain missing scripts.", report);
        }

        private static int CountMissingScripts(GameObject value)
        {
            int count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(value);
            foreach (Transform child in value.transform) count += CountMissingScripts(child.gameObject);
            return count;
        }

        private static void Capture(SceneObjects objects, string directory, string name, Report report)
        {
            RenderTexture target = null;
            Texture2D texture = null;
            RenderTexture previous = RenderTexture.active;
            try
            {
                objects.cameraFollow.SnapNow();
                target = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32);
                target.Create();
                objects.camera.targetTexture = target;
                objects.camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(960, 540, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                texture.Apply(false, false);
                byte[] png = texture.EncodeToPNG();
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, name + "__960x540.png");
                File.WriteAllBytes(path, png);
                report.screenshots.Add(new CaptureResult { name = name, path = path, sha256 = Hash(png), bytes = png.LongLength });
            }
            finally
            {
                objects.camera.targetTexture = null;
                RenderTexture.active = previous;
                if (texture != null) UnityEngine.Object.DestroyImmediate(texture);
                if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
            }
        }

        private static void RestoreOriginalAppearance(SceneObjects objects, CocosMainCharacterData data)
        {
            objects.world.ApplyAppearance(data.weaponEffectId, data.mountId, data.wingId, data.artifactId);
        }

        private static void ConfigureTileImporter(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        private static string TileAssetPath(int index)
        {
            return TileDirectory + "/map1_" + index.ToString("00") + ".jpg";
        }

        private static string AssetPathToFullPath(string assetPath)
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
        }

        private static byte[] ReadRequired(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Required read-only source was not found.", path);
            return File.ReadAllBytes(path);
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
