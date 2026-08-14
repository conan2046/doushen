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
    public static class CocosCompositeAnimationBuilder
    {
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/HeroRideWingArtifactSample.prefab";

        [Serializable]
        private sealed class AcceptanceReport
        {
            public string generatedAtUtc;
            public string prefabPath;
            public int mountConfigCount;
            public int loadedLayers;
            public string[] resourcePaths;
            public LayerOrder down;
            public LayerOrder left;
            public int synchronizedTicks;
            public List<CaptureResult> screenshots = new List<CaptureResult>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [Serializable]
        private sealed class LayerOrder
        {
            public string face;
            public int rideZ;
            public int bodyZ;
            public int weaponZ;
            public int wingZ;
            public int artifactZ;
            public Vector2 wingAttachmentOffset;
            public string[] siblingOrder;
        }

        [Serializable]
        private sealed class CaptureResult
        {
            public string name;
            public string path;
            public string sha256;
            public long bytes;
        }

        [MenuItem("ProjectX/Cocos ANI/Build Composite Model Sample")]
        public static void Build()
        {
            AcceptanceReport report = new AcceptanceReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                prefabPath = PrefabPath
            };
            string outputDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "Generated", "CocosAni", "Composite"));
            string screenshotDirectory = Path.Combine(outputDirectory, "Screenshots");
            Directory.CreateDirectory(screenshotDirectory);

            GameObject root = null;
            try
            {
                report.mountConfigCount = CocosMountData.LoadAll().Count;
                root = BuildRoot();
                CocosModelAniPlayer model = root.GetComponentInChildren<CocosModelAniPlayer>(true);
                if (model == null || !model.Configure(1, 1, 1, 1, CocosModelFace.Down, false))
                    throw new InvalidOperationException(model == null ? "Composite player was not created." : model.LoadError);

                report.loadedLayers = model.LoadedLayerCount;
                report.resourcePaths = new[]
                {
                    model.BodyLayer.ResourcePath + ".ani | " + model.BodyLayer.TextureResourcePath + ".png",
                    model.WeaponLayer.ResourcePath + ".ani | " + model.WeaponLayer.TextureResourcePath + ".png",
                    model.RideLayer.ResourcePath + ".ani | " + model.RideLayer.TextureResourcePath + ".png",
                    model.WingLayer.ResourcePath + ".ani | " + model.WingLayer.TextureResourcePath + ".png",
                    model.ArtifactLayer.ResourcePath + ".ani | " + model.ArtifactLayer.TextureResourcePath + ".png"
                };
                report.down = ValidateOrder(model, CocosModelFace.Down, new[] { "RideLayer", "WingLayer", "BodyLayer", "WeaponLayer", "ArtifactLayer" }, report);
                report.left = ValidateOrder(model, CocosModelFace.Left, new[] { "RideLayer", "BodyLayer", "WeaponLayer", "WingLayer", "ArtifactLayer" }, report);
                model.SetFace(CocosModelFace.Down);

                Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                Capture(prefab, screenshotDirectory, "Composite_Down_Frame0", CocosModelFace.Down, 0, report);
                Capture(prefab, screenshotDirectory, "Composite_Down_Frame4", CocosModelFace.Down, 4, report);
                Capture(prefab, screenshotDirectory, "Composite_Left_Frame0", CocosModelFace.Left, 0, report);
                report.synchronizedTicks = 4;

                if (report.mountConfigCount != 20) report.errors.Add("Expected 20 mount entries.");
                if (report.loadedLayers != 5) report.errors.Add("Expected all five layers to load.");
                if (report.screenshots.Count != 3) report.errors.Add("Expected three screenshots.");
                if (report.screenshots.Count >= 2 && report.screenshots[0].sha256 == report.screenshots[1].sha256)
                    report.errors.Add("Frame 0 and frame 4 screenshots are identical.");
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                Directory.CreateDirectory(outputDirectory);
                File.WriteAllText(Path.Combine(outputDirectory, "composite_model_acceptance_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("Composite ANI acceptance failed: " + string.Join(" | ", report.errors));
            Debug.Log("Composite ANI sample passed: " + PrefabPath + ", screenshots=" + report.screenshots.Count);
        }

        private static GameObject BuildRoot()
        {
            GameObject root = new GameObject("HeroRideWingArtifactSample", typeof(RectTransform), typeof(Image));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(800f, 800f);
            root.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.085f, 1f);

            GameObject halo = new GameObject("ModelBackdrop", typeof(RectTransform), typeof(Image));
            RectTransform haloRect = halo.GetComponent<RectTransform>();
            haloRect.SetParent(rect, false);
            haloRect.anchorMin = haloRect.anchorMax = haloRect.pivot = new Vector2(0.5f, 0.5f);
            haloRect.sizeDelta = new Vector2(560f, 560f);
            haloRect.anchoredPosition = new Vector2(0f, -40f);
            halo.GetComponent<Image>().color = new Color(0.10f, 0.14f, 0.20f, 1f);

            GameObject modelObject = new GameObject("CompositeModel", typeof(RectTransform), typeof(CocosModelAniPlayer));
            RectTransform modelRect = modelObject.GetComponent<RectTransform>();
            modelRect.SetParent(rect, false);
            modelRect.anchorMin = modelRect.anchorMax = modelRect.pivot = new Vector2(0.5f, 0.5f);
            modelRect.sizeDelta = Vector2.zero;
            modelRect.anchoredPosition = new Vector2(0f, -60f);
            modelRect.localScale = Vector3.one * 1.35f;
            return root;
        }

        private static LayerOrder ValidateOrder(CocosModelAniPlayer model, CocosModelFace face, string[] expected, AcceptanceReport report)
        {
            model.SetFace(face);
            string[] actual = new string[model.transform.childCount];
            for (int i = 0; i < actual.Length; i++) actual[i] = model.transform.GetChild(i).name;
            if (actual.Length != expected.Length || !Same(actual, expected))
                report.errors.Add(face + " sibling order was " + string.Join(",", actual));
            return new LayerOrder
            {
                face = face.ToString(),
                rideZ = model.RideZOrder,
                bodyZ = model.BodyZOrder,
                weaponZ = model.WeaponZOrder,
                wingZ = model.WingZOrder,
                artifactZ = model.ArtifactZOrder,
                wingAttachmentOffset = model.WingAttachmentOffset,
                siblingOrder = actual
            };
        }

        private static bool Same(string[] a, string[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        private static void Capture(GameObject prefab, string directory, string name, CocosModelFace face, int frames, AcceptanceReport report)
        {
            GameObject cameraObject = null;
            GameObject canvasObject = null;
            GameObject instance = null;
            RenderTexture target = null;
            RenderTexture previous = RenderTexture.active;
            Texture2D texture = null;
            try
            {
                cameraObject = new GameObject("CompositeCaptureCamera", typeof(Camera));
                Camera camera = cameraObject.GetComponent<Camera>();
                camera.enabled = false;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.black;
                camera.orthographic = true;
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 1000f;
                target = new RenderTexture(800, 800, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;

                canvasObject = new GameObject("CompositeCaptureCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                Canvas canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 100f;
                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

                instance = UnityEngine.Object.Instantiate(prefab, canvasObject.transform, false);
                RectTransform instanceRect = instance.GetComponent<RectTransform>();
                instanceRect.anchorMin = instanceRect.anchorMax = instanceRect.pivot = new Vector2(0.5f, 0.5f);
                instanceRect.anchoredPosition = Vector2.zero;
                CocosModelAniPlayer model = instance.GetComponentInChildren<CocosModelAniPlayer>(true);
                if (!model.Configure(1, 1, 1, 1, face, false)) throw new InvalidOperationException(model.LoadError);
                for (int i = 0; i < frames; i++) model.AdvanceSynchronizedFrame();

                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(800, 800, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, 800, 800), 0, 0);
                texture.Apply(false, false);
                byte[] png = texture.EncodeToPNG();
                string path = Path.Combine(directory, name + "__800x800.png");
                File.WriteAllBytes(path, png);
                using (SHA256 sha = SHA256.Create())
                {
                    report.screenshots.Add(new CaptureResult
                    {
                        name = name,
                        path = path,
                        sha256 = BitConverter.ToString(sha.ComputeHash(png)).Replace("-", string.Empty).ToLowerInvariant(),
                        bytes = png.LongLength
                    });
                }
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
    }
}
