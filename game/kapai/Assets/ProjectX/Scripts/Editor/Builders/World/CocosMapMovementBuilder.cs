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
    public static class CocosMapMovementBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosMainCharacterMapSample.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MainCharacterMapMover.prefab";
        private static string PlayerPath => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game/player_data.json"));
        private static string GmPath => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game/gm_data.json"));
        private static readonly Vector2[] Directions =
        {
            new Vector2(1f, -1f), Vector2.down, new Vector2(-1f, -1f), Vector2.left,
            new Vector2(-1f, 1f), Vector2.up, new Vector2(1f, 1f), Vector2.right
        };

        [Serializable]
        private sealed class Report
        {
            public string generatedAtUtc;
            public string sourceHeroNode;
            public string sourceAstar;
            public string scenePath;
            public string prefabPath;
            public string playerFixturePath;
            public string equipmentFixturePath;
            public string playerFixtureSha256;
            public string equipmentFixtureSha256;
            public CocosMainCharacterData resolvedCharacter;
            public int directionMappingPassed;
            public int directionMappingTotal = 8;
            public int directionRuntimePassed;
            public int directionRuntimeTotal = 8;
            public int stateTransitionsPassed;
            public int stateTransitionsTotal = 3;
            public bool diagonalSpeedNormalized;
            public bool keyboardInputPriorityPassed;
            public bool cameraFollowPassed;
            public List<TracePoint> trace = new List<TracePoint>();
            public List<CaptureResult> screenshots = new List<CaptureResult>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [Serializable]
        private sealed class TracePoint
        {
            public int step;
            public Vector2 input;
            public Vector2 position;
            public string face;
            public bool running;
        }

        [Serializable]
        private sealed class CaptureResult
        {
            public string name;
            public string path;
            public string sha256;
            public long bytes;
        }

        [MenuItem("ProjectX/Cocos ANI/Build Main Character Map Movement Scene")]
        public static void Build()
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/MapMovement"));
            string fixtureDirectory = Path.Combine(output, "Fixtures");
            string screenshotDirectory = Path.Combine(output, "Screenshots");
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                sourceHeroNode = "client/ProjectX/frameworks/runtime-src/Classes/Game/MapObj/HeroNode.cpp:13-14,437-469,575-603",
                sourceAstar = "client/ProjectX/frameworks/runtime-src/Classes/Game/Map/Astar.cpp:124-138",
                scenePath = ScenePath,
                prefabPath = PrefabPath
            };

            Scene scene = default;
            try
            {
                Directory.CreateDirectory(fixtureDirectory);
                byte[] playerBytes = ReadRequired(PlayerPath);
                byte[] equipmentBytes = ReadRequired(GmPath);
                report.playerFixturePath = Path.Combine(fixtureDirectory, "player_data.snapshot.json");
                report.equipmentFixturePath = Path.Combine(fixtureDirectory, "gm_data.snapshot.json");
                File.WriteAllBytes(report.playerFixturePath, playerBytes);
                File.WriteAllBytes(report.equipmentFixturePath, equipmentBytes);
                report.playerFixtureSha256 = Hash(playerBytes);
                report.equipmentFixtureSha256 = Hash(equipmentBytes);
                report.resolvedCharacter = CocosMainCharacterData.Resolve(
                    System.Text.Encoding.UTF8.GetString(playerBytes),
                    System.Text.Encoding.UTF8.GetString(equipmentBytes));

                scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                SceneObjects objects = BuildScene(report.resolvedCharacter);
                VerifyDirectionMapping(report);
                VerifyRuntimeStateMachine(objects, report);
                VerifyCamera(objects, report);

                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
                Capture(objects, screenshotDirectory, "MapMovement_Idle_Down", new Vector2(-320f, -120f), CocosModelFace.Down, false, 0, report);
                Capture(objects, screenshotDirectory, "MapMovement_Run_Right", new Vector2(80f, 60f), CocosModelFace.Right, true, 4, report);
                Capture(objects, screenshotDirectory, "MapMovement_Run_LeftUp", new Vector2(420f, 220f), CocosModelFace.LeftUp, true, 2, report);
                Check(report.screenshots.Count == 3, "Expected three map movement screenshots.", report);

                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "map_movement_acceptance_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Map movement acceptance failed: " + string.Join(" | ", report.errors));
            Debug.Log("Cocos map movement passed: mapping=" + report.directionMappingPassed + "/8, runtime=" + report.directionRuntimePassed + "/8, screenshots=" + report.screenshots.Count);
        }

        private sealed class SceneObjects
        {
            public Camera camera;
            public CocosMapCameraFollow cameraFollow;
            public RectTransform playerRoot;
            public CocosMainCharacterController character;
            public CocosMapCharacterMotor motor;
        }

        private static SceneObjects BuildScene(CocosMainCharacterData data)
        {
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CocosMapCameraFollow));
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.012f, 0.03f, 0.04f, 1f);
            camera.transform.position = new Vector3(0f, 0f, -10f);

            GameObject canvasObject = new GameObject("MapWorldCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosMapMovementDemoDriver));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(2400f, 1600f);
            canvasRect.localScale = Vector3.one * 0.01f;

            CreatePanel(canvasRect, "MapBackground", Vector2.zero, new Vector2(2400f, 1600f), new Color(0.055f, 0.12f, 0.105f, 1f), 0f);
            CreatePanel(canvasRect, "RoadHorizontal", Vector2.zero, new Vector2(2100f, 310f), new Color(0.16f, 0.22f, 0.18f, 1f), -4f);
            CreatePanel(canvasRect, "RoadVertical", new Vector2(120f, 0f), new Vector2(330f, 1350f), new Color(0.14f, 0.20f, 0.17f, 1f), 7f);
            for (int i = -3; i <= 3; i++)
                CreatePanel(canvasRect, "RoadMarker_" + i, new Vector2(i * 300f, -i * 21f), new Vector2(120f, 16f), new Color(0.62f, 0.64f, 0.45f, 0.75f), -4f);

            GameObject player = new GameObject("PlayerMapNode", typeof(RectTransform), typeof(CocosMainCharacterController), typeof(CocosMapCharacterMotor));
            RectTransform playerRect = player.GetComponent<RectTransform>();
            playerRect.SetParent(canvasRect, false);
            playerRect.anchorMin = playerRect.anchorMax = playerRect.pivot = new Vector2(0.5f, 0.5f);
            playerRect.sizeDelta = Vector2.zero;

            GameObject modelObject = new GameObject("CompositeModel", typeof(RectTransform), typeof(CocosModelAniPlayer));
            RectTransform modelRect = modelObject.GetComponent<RectTransform>();
            modelRect.SetParent(playerRect, false);
            modelRect.anchorMin = modelRect.anchorMax = modelRect.pivot = new Vector2(0.5f, 0.5f);
            modelRect.sizeDelta = Vector2.zero;
            modelRect.localScale = Vector3.one * 1.35f;

            CocosMainCharacterController character = player.GetComponent<CocosMainCharacterController>();
            if (!character.Configure(data)) throw new InvalidOperationException(character.Model.LoadError);
            CocosMapCharacterMotor motor = player.GetComponent<CocosMapCharacterMotor>();
            motor.Configure(character, playerRect, 220f, new Vector2(900f, 550f), true);
            CocosMapCameraFollow follow = cameraObject.GetComponent<CocosMapCameraFollow>();
            follow.Configure(playerRect, 8f, new Vector3(0f, 0f, -10f));
            follow.SnapNow();
            canvasObject.GetComponent<CocosMapMovementDemoDriver>().Configure(motor);

            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            PrefabUtility.SaveAsPrefabAssetAndConnect(player, PrefabPath, InteractionMode.AutomatedAction);

            return new SceneObjects { camera = camera, cameraFollow = follow, playerRoot = playerRect, character = character, motor = motor };
        }

        private static void VerifyDirectionMapping(Report report)
        {
            for (int i = 0; i < Directions.Length; i++)
            {
                Vector2 source = new Vector2(64f, 64f);
                Vector2 destination = source + Directions[i] * 64f;
                Vector2 actual = CocosMapCharacterMotor.CalcMoveDirection(source, destination);
                int before = report.errors.Count;
                Check(actual == Directions[i], "CAStar direction mismatch at " + i + ": " + actual, report);
                Check((int)CocosMapCharacterMotor.FaceFromDirection(actual) == i, "HeroMoveState face mismatch at " + i, report);
                if (before == report.errors.Count) report.directionMappingPassed++;
            }
            Check(CocosMapCharacterMotor.CalcMoveDirection(new Vector2(65f, 65f), new Vector2(66f, 64f)) == new Vector2(1f, -1f), "Same-tile raw delta fallback mismatch.", report);
        }

        private static void VerifyRuntimeStateMachine(SceneObjects objects, Report report)
        {
            objects.playerRoot.anchoredPosition = Vector2.zero;
            report.keyboardInputPriorityPassed = objects.motor.KeyboardInputEnabled;
            Check(report.keyboardInputPriorityPassed, "Keyboard input was disabled by the acceptance demo driver.", report);
            objects.motor.SetKeyboardInputEnabled(false);
            objects.motor.Step(Vector2.zero, 0.1f);
            Check(!objects.motor.IsMoving && !objects.character.Model.IsRunning, "Initial idle state failed.", report);
            if (!objects.motor.IsMoving && !objects.character.Model.IsRunning) report.stateTransitionsPassed++;

            for (int i = 0; i < Directions.Length; i++)
            {
                int before = report.errors.Count;
                objects.motor.Step(Directions[i], 0.1f);
                Check(objects.motor.IsMoving && objects.character.Model.IsRunning, "Run state failed at " + i, report);
                Check((int)objects.character.Model.Face == i, "Runtime face failed at " + i, report);
                if (before == report.errors.Count) report.directionRuntimePassed++;
                report.trace.Add(new TracePoint
                {
                    step = i,
                    input = Directions[i],
                    position = objects.playerRoot.anchoredPosition,
                    face = objects.character.Model.Face.ToString(),
                    running = objects.character.Model.IsRunning
                });
            }
            report.stateTransitionsPassed++;

            Vector2 beforeDiagonal = objects.playerRoot.anchoredPosition;
            objects.motor.Step(new Vector2(1f, 1f), 0.1f);
            float diagonalDistance = Vector2.Distance(beforeDiagonal, objects.playerRoot.anchoredPosition);
            report.diagonalSpeedNormalized = Mathf.Abs(diagonalDistance - 22f) < 0.001f;
            Check(report.diagonalSpeedNormalized, "Diagonal movement speed was not normalized: " + diagonalDistance, report);

            CocosModelFace retained = objects.character.Model.Face;
            objects.motor.Step(Vector2.zero, 0.1f);
            Check(!objects.motor.IsMoving && !objects.character.Model.IsRunning && objects.character.Model.Face == retained, "Run to idle did not retain face.", report);
            if (!objects.motor.IsMoving && !objects.character.Model.IsRunning && objects.character.Model.Face == retained) report.stateTransitionsPassed++;
            objects.motor.SetKeyboardInputEnabled(true);
        }

        private static void VerifyCamera(SceneObjects objects, Report report)
        {
            objects.playerRoot.anchoredPosition = new Vector2(240f, -160f);
            objects.cameraFollow.SnapNow();
            Vector3 expected = objects.playerRoot.position + new Vector3(0f, 0f, -10f);
            report.cameraFollowPassed = Vector3.Distance(objects.camera.transform.position, expected) < 0.0001f;
            Check(report.cameraFollowPassed, "Camera did not snap to player target.", report);
            objects.playerRoot.anchoredPosition = Vector2.zero;
            objects.cameraFollow.SnapNow();
        }

        private static void Capture(SceneObjects objects, string directory, string name, Vector2 position, CocosModelFace face, bool running, int frames, Report report)
        {
            RenderTexture target = null;
            Texture2D texture = null;
            RenderTexture previous = RenderTexture.active;
            try
            {
                objects.playerRoot.anchoredPosition = position;
                objects.character.SetDirection(face);
                objects.character.SetMoveState(running);
                for (int i = 0; i < frames; i++) objects.character.Model.AdvanceSynchronizedFrame();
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

        private static void CreatePanel(RectTransform parent, string name, Vector2 position, Vector2 size, Color color, float rotation)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            rect.localEulerAngles = new Vector3(0f, 0f, rotation);
            panel.GetComponent<Image>().color = color;
        }

        private static byte[] ReadRequired(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Required read-only single-player data was not found.", path);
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
