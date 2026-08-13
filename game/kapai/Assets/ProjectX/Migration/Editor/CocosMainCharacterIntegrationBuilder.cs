using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosMainCharacterIntegrationBuilder
    {
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/MainCharacterMapRole.prefab";
        private static string PlayerPath => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game/player_data.json"));
        private static string GmPath => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game/gm_data.json"));
        private static readonly int[] Actions = { 0, 1, 0, 4, 3, 2, 3, 4 };
        private static readonly bool[] Flips = { false, false, true, true, true, false, false, false };
        private static readonly int[] WingZ = { 0, 0, 0, 2, 2, 2, 2, 2 };

        [Serializable]
        private sealed class Report
        {
            public string generatedAtUtc;
            public string prefabPath;
            public string playerDataPath;
            public string equipmentDataPath;
            public CocosMainCharacterData resolvedCharacter;
            public int directionStatePassed;
            public int directionStateTotal = 16;
            public int sameStateMountId;
            public int splitStateMountId;
            public int sameStateConfigCount;
            public int splitStateConfigCount;
            public bool isSameStateBranchPassed;
            public string idleBodyResource;
            public string runningBodyResource;
            public int synchronizedTicks;
            public int rideFrame;
            public int artifactFrame;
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

        [MenuItem("ProjectX/Cocos ANI/Build Main Character Map Role")]
        public static void Build()
        {
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                prefabPath = PrefabPath,
                playerDataPath = PlayerPath,
                equipmentDataPath = GmPath
            };
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/MainCharacter"));
            string screenshots = Path.Combine(output, "Screenshots");
            GameObject root = null;
            try
            {
                RequireFile(PlayerPath);
                RequireFile(GmPath);
                report.resolvedCharacter = CocosMainCharacterData.Resolve(File.ReadAllText(PlayerPath), File.ReadAllText(GmPath));
                root = BuildRoot();
                CocosMainCharacterController controller = root.GetComponent<CocosMainCharacterController>();
                Check(controller.Configure(report.resolvedCharacter), controller.Model != null ? controller.Model.LoadError : "Model missing", report);

                VerifyResolvedData(report);
                VerifyDirectionAndStateMatrix(controller.Model, report);
                VerifySameStateSelection(controller.Model, report);
                VerifyClocks(controller.Model, report);

                Check(controller.Configure(report.resolvedCharacter), controller.Model.LoadError, report);
                Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                Capture(prefab, report.resolvedCharacter, screenshots, "MainCharacter_Idle_Down", CocosModelFace.Down, false, 0, report);
                Capture(prefab, report.resolvedCharacter, screenshots, "MainCharacter_Run_Right", CocosModelFace.Right, true, 4, report);
                Capture(prefab, report.resolvedCharacter, screenshots, "MainCharacter_Run_LeftUp", CocosModelFace.LeftUp, true, 2, report);
                Check(report.screenshots.Count == 3, "Expected three runtime captures.", report);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "main_character_integration_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Main character integration failed: " + string.Join(" | ", report.errors));
            Debug.Log("Main character map role passed: matrix=" + report.directionStatePassed + "/" + report.directionStateTotal + ", screenshots=" + report.screenshots.Count);
        }

        private static GameObject BuildRoot()
        {
            GameObject root = new GameObject("MainCharacterMapRole", typeof(RectTransform), typeof(Image), typeof(CocosMainCharacterController));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(800f, 800f);
            root.GetComponent<Image>().color = new Color(0.025f, 0.065f, 0.075f, 1f);

            GameObject ground = new GameObject("MapGround", typeof(RectTransform), typeof(Image));
            RectTransform groundRect = ground.GetComponent<RectTransform>();
            groundRect.SetParent(rect, false);
            groundRect.anchorMin = groundRect.anchorMax = groundRect.pivot = new Vector2(0.5f, 0.5f);
            groundRect.sizeDelta = new Vector2(650f, 340f);
            groundRect.anchoredPosition = new Vector2(0f, -125f);
            groundRect.localEulerAngles = new Vector3(0f, 0f, -4f);
            ground.GetComponent<Image>().color = new Color(0.11f, 0.22f, 0.20f, 1f);

            GameObject model = new GameObject("PlayerRoleNode", typeof(RectTransform), typeof(CocosModelAniPlayer));
            RectTransform modelRect = model.GetComponent<RectTransform>();
            modelRect.SetParent(rect, false);
            modelRect.anchorMin = modelRect.anchorMax = modelRect.pivot = new Vector2(0.5f, 0.5f);
            modelRect.sizeDelta = Vector2.zero;
            modelRect.anchoredPosition = new Vector2(0f, -95f);
            modelRect.localScale = Vector3.one * 1.4f;
            return root;
        }

        private static void VerifyResolvedData(Report report)
        {
            CocosMainCharacterData c = report.resolvedCharacter;
            Check(c.professional > 0, "Professional was not resolved.", report);
            Check(c.weaponId > 0, "Equipped weapon slot 5 was not resolved.", report);
            Check(c.weaponEffectId > 0, "WeaponEffectId was not resolved.", report);
            Check(c.mountId > 0, "MountId was not resolved.", report);
            Check(c.wingId > 0, "WingId was not resolved.", report);
            Check(c.artifactId > 0, "ArtifactId was not resolved.", report);
        }

        private static void VerifyDirectionAndStateMatrix(CocosModelAniPlayer model, Report report)
        {
            CocosMainCharacterData c = report.resolvedCharacter;
            foreach (bool running in new[] { false, true })
            {
                for (int i = 0; i < 8; i++)
                {
                    int before = report.errors.Count;
                    Check(model.Configure(c.professional, c.mountId, c.wingId, c.artifactId, (CocosModelFace)i, running, c.weaponEffectId), model.LoadError, report);
                    Check(model.BodyLayer.ActionIndex == Actions[i], "Body action mismatch: " + i, report);
                    Check(model.WeaponLayer.ActionIndex == Actions[i], "Weapon action mismatch: " + i, report);
                    Check(model.WingLayer.ActionIndex == Actions[i], "Wing action mismatch: " + i, report);
                    Check(model.RideLayer.ActionIndex == Actions[i], "Ride action mismatch: " + i, report);
                    Check(model.BodyLayer.IsFlippedX == Flips[i], "Body flip mismatch: " + i, report);
                    Check(model.WeaponLayer.IsFlippedX == Flips[i], "Weapon flip mismatch: " + i, report);
                    Check(model.WingLayer.IsFlippedX == Flips[i], "Wing flip mismatch: " + i, report);
                    Check(model.WingZOrder == WingZ[i], "Wing ZOrder mismatch: " + i, report);
                    Check(model.WeaponZOrder == 1, "Weapon ZOrder mismatch: " + i, report);
                    if (before == report.errors.Count) report.directionStatePassed++;
                }
            }
        }

        private static void VerifySameStateSelection(CocosModelAniPlayer model, Report report)
        {
            CocosMainCharacterData c = report.resolvedCharacter;
            foreach (KeyValuePair<int, CocosMountData> pair in CocosMountData.LoadAll())
            {
                if (pair.Value.SharesStandAndRun)
                {
                    report.sameStateConfigCount++;
                    if (report.sameStateMountId == 0) report.sameStateMountId = pair.Key;
                    Check(CocosModelAniPlayer.ResolveStateSuffix(true, true) == "zd", "isSameState=true branch did not resolve zd.", report);
                }
                else
                {
                    report.splitStateConfigCount++;
                    if (report.splitStateMountId == 0) report.splitStateMountId = pair.Key;
                }
            }
            Check(report.sameStateMountId > 0, "No isSameState mount configuration was found.", report);
            if (report.sameStateMountId > 0)
            {
                Check(model.Configure(c.professional, report.sameStateMountId, c.wingId, c.artifactId, CocosModelFace.Down, true, c.weaponEffectId), model.LoadError, report);
                Check(model.UsesStandResources && model.BodyLayer.ResourcePath.EndsWith("zd", StringComparison.Ordinal), "isSameState mount did not select zd.", report);
            }
            if (report.splitStateMountId > 0)
            {
                Check(model.Configure(c.professional, report.splitStateMountId, c.wingId, c.artifactId, CocosModelFace.Down, true, c.weaponEffectId), model.LoadError, report);
                Check(!model.UsesStandResources && model.BodyLayer.ResourcePath.EndsWith("pb", StringComparison.Ordinal), "split-state mount did not select pb.", report);
            }
            report.isSameStateBranchPassed = CocosModelAniPlayer.ResolveStateSuffix(true, true) == "zd" &&
                                             CocosModelAniPlayer.ResolveStateSuffix(true, false) == "pb" &&
                                             CocosModelAniPlayer.ResolveStateSuffix(false, false) == "zd";
            Check(report.isSameStateBranchPassed, "C++ IsUseStandAni/GetRidePbAffix branch equivalence failed.", report);

            Check(model.Configure(c.professional, c.mountId, c.wingId, c.artifactId, CocosModelFace.Down, false, c.weaponEffectId), model.LoadError, report);
            report.idleBodyResource = model.BodyLayer.ResourcePath;
            model.SetRunning(true);
            Check(model.IsLoaded && model.IsRunning, "Idle to run transition failed.", report);
            report.runningBodyResource = model.BodyLayer.ResourcePath;
            model.SetRunning(false);
            Check(model.IsLoaded && !model.IsRunning, "Run to idle transition failed.", report);
        }

        private static void VerifyClocks(CocosModelAniPlayer model, Report report)
        {
            CocosMainCharacterData c = report.resolvedCharacter;
            Check(model.Configure(c.professional, c.mountId, c.wingId, c.artifactId, CocosModelFace.Down, true, c.weaponEffectId), model.LoadError, report);
            float delta = model.WingLayer.CurrentFrameDuration * 4f + 0.00001f;
            int rideExpected = Mathf.FloorToInt(delta / model.RideLayer.CurrentFrameDuration);
            int artifactExpected = Mathf.FloorToInt(delta / model.ArtifactLayer.CurrentFrameDuration);
            model.Tick(delta);
            report.synchronizedTicks = model.SynchronizedTicks;
            report.rideFrame = model.RideLayer.CurrentActionFrame;
            report.artifactFrame = model.ArtifactLayer.CurrentActionFrame;
            Check(model.SynchronizedTicks == 4, "Body/Weapon/Wing shared clock failed.", report);
            Check(model.BodyLayer.CurrentActionFrame == 4 && model.WeaponLayer.CurrentActionFrame == 4 && model.WingLayer.CurrentActionFrame == 4, "Shared layers diverged.", report);
            Check(model.RideLayer.CurrentActionFrame == rideExpected, "Ride independent clock failed.", report);
            Check(model.ArtifactLayer.CurrentActionFrame == artifactExpected, "Artifact independent clock failed.", report);
        }

        private static void Capture(GameObject prefab, CocosMainCharacterData data, string directory, string name, CocosModelFace face, bool running, int frames, Report report)
        {
            GameObject cameraObject = null, canvasObject = null, instance = null;
            RenderTexture target = null;
            Texture2D texture = null;
            RenderTexture previous = RenderTexture.active;
            try
            {
                cameraObject = new GameObject("MainCharacterCaptureCamera", typeof(Camera));
                Camera camera = cameraObject.GetComponent<Camera>();
                camera.enabled = false;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.black;
                camera.orthographic = true;
                target = new RenderTexture(800, 800, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;

                canvasObject = new GameObject("MainCharacterCaptureCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                Canvas canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 100f;
                instance = UnityEngine.Object.Instantiate(prefab, canvasObject.transform, false);
                CocosMainCharacterController controller = instance.GetComponent<CocosMainCharacterController>();
                Check(controller.Configure(data, face, running), controller.Model.LoadError, report);
                for (int i = 0; i < frames; i++) controller.Model.AdvanceSynchronizedFrame();

                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(800, 800, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, 800, 800), 0, 0);
                texture.Apply(false, false);
                byte[] png = texture.EncodeToPNG();
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, name + "__800x800.png");
                File.WriteAllBytes(path, png);
                using (SHA256 sha = SHA256.Create())
                    report.screenshots.Add(new CaptureResult { name = name, path = path, sha256 = BitConverter.ToString(sha.ComputeHash(png)).Replace("-", string.Empty).ToLowerInvariant(), bytes = png.LongLength });
            }
            finally
            {
                RenderTexture.active = previous;
                if (texture != null) UnityEngine.Object.DestroyImmediate(texture);
                if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
                if (instance != null) UnityEngine.Object.DestroyImmediate(instance);
                if (canvasObject != null) UnityEngine.Object.DestroyImmediate(canvasObject);
                if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }

        private static void RequireFile(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Required read-only single-player data was not found.", path);
        }

        private static void Check(bool condition, string error, Report report)
        {
            if (!condition) report.errors.Add(error);
        }
    }
}
