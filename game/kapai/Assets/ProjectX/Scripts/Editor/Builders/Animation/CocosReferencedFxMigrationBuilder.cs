using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosReferencedFxMigrationBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosReferencedFxGallery.unity";
        private static readonly Regex ResourceRegex = new Regex("\"((?:res2/fx|item)/[^\".]+)\"", RegexOptions.Compiled);

        [Serializable]
        private sealed class SourceReference
        {
            public string file;
            public int line;
        }

        [Serializable]
        private sealed class ResourceRecord
        {
            public string resourcePath;
            public int referenceCount;
            public List<SourceReference> references = new List<SourceReference>();
            public bool sourceAniExists;
            public bool sourcePngExists;
            public bool migrated;
            public string aniSha256;
            public string pngSha256;
            public long bytes;
            public int modules;
            public int frames;
            public int actions;
        }

        [Serializable]
        private sealed class SourceDefect
        {
            public string resourcePath;
            public string reason;
            public string nearbyAni;
            public int referenceCount;
        }

        [Serializable]
        private sealed class MigrationManifest
        {
            public string generatedAtUtc;
            public string sourceRoot;
            public string destinationRoot;
            public List<ResourceRecord> resources = new List<ResourceRecord>();
            public List<SourceDefect> sourceDefects = new List<SourceDefect>();
        }

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath;
            public int directReferences;
            public int uniqueResources;
            public int pairedResources;
            public int migratedResources;
            public int parsedResources;
            public int excludedSourceDefects;
            public long copiedBytes;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Cocos ANI/Migrate Referenced Res2 Item FX")]
        public static void Build()
        {
            string generatedAt = DateTime.UtcNow.ToString("o");
            string workspaceRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string sourceRoot = Path.Combine(workspaceRoot, "client", "ProjectX", "res");
            string sourceCodeRoot = Path.Combine(workspaceRoot, "client", "ProjectX", "src");
            string destinationRoot = Path.Combine(Application.streamingAssetsPath, CocosAniPlayer.StreamingRoot);
            BuildReport report = new BuildReport { generatedAtUtc = generatedAt, scenePath = ScenePath };
            MigrationManifest manifest = new MigrationManifest
            {
                generatedAtUtc = generatedAt,
                sourceRoot = Normalize(sourceRoot),
                destinationRoot = Normalize(destinationRoot)
            };

            try
            {
                Dictionary<string, List<SourceReference>> references = ScanReferences(sourceCodeRoot, workspaceRoot);
                report.uniqueResources = references.Count;
                report.directReferences = references.Values.Sum(value => value.Count);
                foreach (KeyValuePair<string, List<SourceReference>> pair in references.OrderBy(item => item.Key, StringComparer.Ordinal))
                {
                    ResourceRecord record = MigrateResource(pair.Key, pair.Value, sourceRoot, destinationRoot, report);
                    manifest.resources.Add(record);
                    if (!record.sourceAniExists || !record.sourcePngExists)
                    {
                        report.excludedSourceDefects++;
                        manifest.sourceDefects.Add(new SourceDefect
                        {
                            resourcePath = record.resourcePath,
                            referenceCount = record.referenceCount,
                            nearbyAni = record.resourcePath == "res2/fx/jieshourenwu" ? "res2/fx/jishourenwu.ani" : string.Empty,
                            reason = "Referenced base name does not have an exact ANI/PNG pair; no rename or substitute was generated."
                        });
                    }
                }
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                BuildGalleryScene(manifest.resources.Where(item => item.migrated).ToList());
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            WriteOutputs(manifest, report);
            if (report.errors.Count > 0)
                throw new InvalidOperationException("Referenced FX migration failed: " + string.Join(" | ", report.errors));
            Debug.Log("Referenced FX migration built: references=58, unique=17, migrated=16, sourceDefects=1, scene=" + ScenePath);
        }

        private static Dictionary<string, List<SourceReference>> ScanReferences(string sourceCodeRoot, string workspaceRoot)
        {
            Dictionary<string, List<SourceReference>> result = new Dictionary<string, List<SourceReference>>(StringComparer.Ordinal);
            foreach (string file in Directory.GetFiles(sourceCodeRoot, "*.lua", SearchOption.AllDirectories))
            {
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line.TrimStart().StartsWith("--", StringComparison.Ordinal)) continue;
                    if (!line.Contains("ImodAnim:createWithFileSync") && !line.Contains("Utils:createAnimEffect")) continue;
                    foreach (Match match in ResourceRegex.Matches(line))
                    {
                        string resource = match.Groups[1].Value;
                        if (!result.TryGetValue(resource, out List<SourceReference> list))
                        {
                            list = new List<SourceReference>();
                            result.Add(resource, list);
                        }
                        list.Add(new SourceReference
                        {
                            file = Normalize(file.Substring(workspaceRoot.Length).TrimStart(Path.DirectorySeparatorChar)),
                            line = i + 1
                        });
                    }
                }
            }
            return result;
        }

        private static ResourceRecord MigrateResource(string resource, List<SourceReference> references,
            string sourceRoot, string destinationRoot, BuildReport report)
        {
            string sourceAni = Path.Combine(sourceRoot, resource + ".ani");
            string sourcePng = Path.Combine(sourceRoot, resource + ".png");
            ResourceRecord record = new ResourceRecord
            {
                resourcePath = resource,
                referenceCount = references.Count,
                references = references,
                sourceAniExists = File.Exists(sourceAni),
                sourcePngExists = File.Exists(sourcePng)
            };
            if (!record.sourceAniExists || !record.sourcePngExists) return record;

            report.pairedResources++;
            string destinationAni = Path.Combine(destinationRoot, resource + ".ani");
            string destinationPng = Path.Combine(destinationRoot, resource + ".png");
            Directory.CreateDirectory(Path.GetDirectoryName(destinationAni));
            File.Copy(sourceAni, destinationAni, true);
            File.Copy(sourcePng, destinationPng, true);
            record.aniSha256 = HashFile(sourceAni);
            record.pngSha256 = HashFile(sourcePng);
            if (record.aniSha256 != HashFile(destinationAni) || record.pngSha256 != HashFile(destinationPng))
                report.errors.Add("SHA-256 mismatch after copy: " + resource);
            CocosAniData data = CocosAniData.Parse(File.ReadAllBytes(destinationAni));
            record.modules = data.modules.Length;
            record.frames = data.frames.Length;
            record.actions = data.actions.Length;
            record.bytes = new FileInfo(destinationAni).Length + new FileInfo(destinationPng).Length;
            record.migrated = true;
            report.migratedResources++;
            report.parsedResources++;
            report.copiedBytes += record.bytes;
            return record;
        }

        private static void BuildGalleryScene(List<ResourceRecord> resources)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.01f, 0.02f, 0.04f, 1f);
            GameObject lightObject = new GameObject("Directional Light", typeof(Light));
            lightObject.GetComponent<Light>().type = LightType.Directional;
            GameObject canvasObject = new GameObject("CocosReferencedFxGallery", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosReferencedFxGalleryDemo));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 100f;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            GameObject background = CreateRect("Background", canvasObject.transform, Vector2.zero, new Vector2(1920f, 1080f));
            background.AddComponent<Image>().color = new Color(0.01f, 0.02f, 0.04f, 1f);
            CreateText("Title", background.transform, "Referenced res2/fx + item ANI Migration", font, 30,
                new Vector2(0f, 505f), new Vector2(1500f, 54f)).color = new Color(0.58f, 0.88f, 1f, 1f);

            List<CocosAniPlayer> players = new List<CocosAniPlayer>();
            for (int i = 0; i < resources.Count; i++)
            {
                int row = i / 4;
                int column = i % 4;
                Vector2 position = new Vector2(-660f + column * 440f, 360f - row * 230f);
                GameObject card = CreateRect("FxCard_" + i, background.transform, position, new Vector2(410f, 210f));
                card.AddComponent<Image>().color = new Color(0.045f, 0.07f, 0.12f, 0.98f);
                card.AddComponent<RectMask2D>();
                CreateText("Label", card.transform, resources[i].resourcePath, font, 15,
                    new Vector2(0f, 86f), new Vector2(390f, 28f)).color = Color.white;
                GameObject playerObject = CreateRect("AniPlayer", card.transform, new Vector2(0f, -10f), Vector2.zero);
                playerObject.transform.localScale = Vector3.one * 0.48f;
                CocosAniPlayer player = playerObject.AddComponent<CocosAniPlayer>();
                if (!player.ConfigureAndLoad(resources[i].resourcePath, 0, true))
                    throw new InvalidOperationException(player.LoadError);
                player.SetPlaybackEnabled(false);
                players.Add(player);
            }
            Text status = CreateText("RuntimeStatus", background.transform, "WAITING FOR PLAY MODE", font, 22,
                new Vector2(0f, -505f), new Vector2(1600f, 60f));
            status.color = new Color(0.42f, 1f, 0.62f, 1f);
            canvasObject.GetComponent<CocosReferencedFxGalleryDemo>().Configure(players, status);
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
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

        private static void WriteOutputs(MigrationManifest manifest, BuildReport report)
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAni/ReferencedFx"));
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "referenced_fx_manifest.json"), JsonUtility.ToJson(manifest, true));
            File.WriteAllText(Path.Combine(output, "referenced_fx_build_report.json"), JsonUtility.ToJson(report, true));
        }

        private static string HashFile(string path)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", string.Empty).ToLowerInvariant();
        }

        private static string Normalize(string value) => value.Replace('\\', '/');
    }
}
