using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiFontMigrationBuilder
    {
        private const string FontAssetRoot = "Assets/ProjectX/CocosAssets/Fonts";
        private const string PrefabRoot = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosUiFontMigrationAcceptance.unity";
        private static readonly string[] KnownFontReferences =
            { "STXINWEI.TTF", "MicrosoftArial.ttf", "STLITI.TTF" };

        [Serializable]
        private sealed class FontAssetRecord
        {
            public string fontReference;
            public string sourcePath;
            public string destinationAssetPath;
            public bool sourceExists;
            public bool migrated;
            public string sourceSha256;
            public string destinationSha256;
            public long bytes;
        }

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAtUtc;
            public string scenePath;
            public string backupRoot;
            public int scannedCsb;
            public int existingPrefabs;
            public int existingStaticAssets;
            public int validStaticAssets;
            public int importedFonts;
            public int unambiguousBindings;
            public int boundPrefabs;
            public int boundTextNodes;
            public int noExplicitFontCsb;
            public int ambiguousFontCsb;
            public int missingFontSourceCsb;
            public List<FontAssetRecord> fonts = new List<FontAssetRecord>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [Serializable]
        private sealed class RollbackEntry
        {
            public string destination;
            public string backup;
        }

        [Serializable]
        private sealed class RollbackManifest
        {
            public string generatedAtUtc;
            public string backupRoot;
            public List<string> createdAssets = new List<string>();
            public List<RollbackEntry> modifiedPrefabs = new List<RollbackEntry>();
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Migrate Source Fonts")]
        public static void Build()
        {
            string generatedAt = DateTime.UtcNow.ToString("o");
            string workspaceRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string sourceResRoot = Path.Combine(workspaceRoot, "client", "ProjectX", "res");
            string csbRoot = Path.Combine(sourceResRoot, "csd");
            string outputRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Fonts"));
            string backupRoot = Path.Combine(workspaceRoot, "unity_game", ".local", "backups", "cocos-ui-fonts",
                DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ"));
            BuildReport report = new BuildReport
            {
                generatedAtUtc = generatedAt,
                scenePath = ScenePath,
                backupRoot = Normalize(backupRoot)
            };
            CocosUiFontBindingDocument document = new CocosUiFontBindingDocument { generatedAtUtc = generatedAt };
            RollbackManifest rollback = new RollbackManifest
            {
                generatedAtUtc = generatedAt,
                backupRoot = Normalize(backupRoot)
            };

            try
            {
                Directory.CreateDirectory(outputRoot);
                Directory.CreateDirectory(backupRoot);
                Dictionary<string, FontAssetRecord> fontRecords = MigrateFonts(sourceResRoot, report, rollback);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                Dictionary<string, Font> fonts = fontRecords.Values.Where(item => item.migrated).ToDictionary(
                    item => item.fontReference,
                    item => AssetDatabase.LoadAssetAtPath<Font>(item.destinationAssetPath),
                    StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, Font> pair in fonts)
                    if (pair.Value == null) report.errors.Add("Unity did not import Font asset: " + pair.Key);

                foreach (string csbFile in Directory.GetFiles(csbRoot, "*.csb", SearchOption.AllDirectories)
                    .OrderBy(value => value, StringComparer.OrdinalIgnoreCase))
                {
                    report.scannedCsb++;
                    string csbPath = Normalize(Path.GetRelativePath(sourceResRoot, csbFile));
                    string prefabName = Path.ChangeExtension(csbPath, null).Replace('/', '_') + ".prefab";
                    string prefabPath = PrefabRoot + "/" + prefabName;
                    List<string> references = ScanFontReferences(csbFile);
                    CocosUiFontBindingEntry entry = new CocosUiFontBindingEntry
                    {
                        csbPath = csbPath,
                        prefabPath = prefabPath,
                        sourceFontReferences = references
                    };
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                    if (prefab != null) report.existingPrefabs++;

                    if (references.Count == 0)
                    {
                        entry.disposition = "no-explicit-font";
                        report.noExplicitFontCsb++;
                    }
                    else if (references.Count > 1)
                    {
                        entry.disposition = "ambiguous-multiple-fonts";
                        report.ambiguousFontCsb++;
                        report.warnings.Add(csbPath + " references multiple fonts; node-level assignment was not guessed: " +
                            string.Join(", ", references));
                    }
                    else if (!fonts.TryGetValue(references[0], out Font font) || font == null)
                    {
                        entry.disposition = "missing-source-font";
                        entry.fontReference = references[0];
                        report.missingFontSourceCsb++;
                        report.warnings.Add(csbPath + " references missing source font: " + references[0]);
                    }
                    else
                    {
                        entry.disposition = "bound";
                        entry.fontReference = references[0];
                        entry.fontAssetPath = fontRecords[references[0]].destinationAssetPath;
                        report.unambiguousBindings++;
                        if (prefab == null)
                        {
                            report.errors.Add("Expected generated Prefab was not found: " + prefabPath);
                        }
                        else
                        {
                            BindPrefab(prefabPath, font, backupRoot, entry, report, rollback);
                        }
                    }
                    document.entries.Add(entry);
                }

                string assetManifestFullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..",
                    CocosUiFontBindingIndex.DefaultAssetPath));
                Directory.CreateDirectory(Path.GetDirectoryName(assetManifestFullPath));
                string manifestJson = JsonUtility.ToJson(document, true);
                File.WriteAllText(assetManifestFullPath, manifestJson);
                File.WriteAllText(Path.Combine(outputRoot, "cocos_ui_font_manifest.json"), manifestJson);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                AssetDatabase.SaveAssets();
                VerifyStaticAssetBaseline(workspaceRoot, report);
                BuildScene(fonts, report);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }

            File.WriteAllText(Path.Combine(outputRoot, "cocos_ui_font_build_report.json"), JsonUtility.ToJson(report, true));
            File.WriteAllText(Path.Combine(outputRoot, "cocos_ui_font_rollback.json"), JsonUtility.ToJson(rollback, true));
            if (report.errors.Count > 0)
                throw new InvalidOperationException("Cocos UI font migration failed: " + string.Join(" | ", report.errors));
            Debug.Log("Cocos UI font migration built: csb=" + report.scannedCsb + ", boundPrefabs=" +
                report.boundPrefabs + ", textNodes=" + report.boundTextNodes + ", fonts=" + report.importedFonts +
                ", ambiguous=" + report.ambiguousFontCsb + ", scene=" + ScenePath);
        }

        private static Dictionary<string, FontAssetRecord> MigrateFonts(string sourceResRoot, BuildReport report,
            RollbackManifest rollback)
        {
            Dictionary<string, FontAssetRecord> result = new Dictionary<string, FontAssetRecord>(StringComparer.OrdinalIgnoreCase);
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "ProjectX/CocosAssets/Fonts"));
            foreach (string reference in KnownFontReferences)
            {
                string source = FindFileIgnoreCase(sourceResRoot, reference);
                string assetPath = FontAssetRoot + "/" + reference;
                string destination = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
                FontAssetRecord record = new FontAssetRecord
                {
                    fontReference = reference,
                    sourcePath = string.IsNullOrEmpty(source) ? string.Empty : Normalize(source),
                    destinationAssetPath = assetPath,
                    sourceExists = !string.IsNullOrEmpty(source)
                };
                if (record.sourceExists)
                {
                    File.Copy(source, destination, true);
                    record.sourceSha256 = HashFile(source);
                    record.destinationSha256 = HashFile(destination);
                    record.bytes = new FileInfo(destination).Length;
                    record.migrated = record.sourceSha256 == record.destinationSha256;
                    if (!record.migrated) report.errors.Add("Font SHA-256 mismatch: " + reference);
                    else
                    {
                        report.importedFonts++;
                        rollback.createdAssets.Add(assetPath);
                    }
                }
                result[reference] = record;
                report.fonts.Add(record);
            }
            rollback.createdAssets.Add(CocosUiFontBindingIndex.DefaultAssetPath);
            return result;
        }

        private static void BindPrefab(string prefabPath, Font font, string backupRoot,
            CocosUiFontBindingEntry entry, BuildReport report, RollbackManifest rollback)
        {
            string prefabFullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", prefabPath));
            string backup = Path.Combine(backupRoot, prefabPath.Substring("Assets/".Length).Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            File.Copy(prefabFullPath, backup, true);
            rollback.modifiedPrefabs.Add(new RollbackEntry
            {
                destination = Normalize(prefabFullPath),
                backup = Normalize(backup)
            });

            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Text[] texts = root.GetComponentsInChildren<Text>(true);
                entry.textNodes = texts.Length;
                foreach (Text text in texts)
                {
                    text.font = font;
                    EditorUtility.SetDirty(text);
                }
                entry.assignedTextNodes = texts.Count(text => text.font == font);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                report.boundPrefabs++;
                report.boundTextNodes += entry.assignedTextNodes;
                if (entry.assignedTextNodes != entry.textNodes)
                    report.errors.Add("Font assignment mismatch: " + prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void VerifyStaticAssetBaseline(string workspaceRoot, BuildReport report)
        {
            string path = Path.Combine(workspaceRoot, "unity_game", "Generated", "CocosUi", "unity_prefab_verify_report.json");
            if (!File.Exists(path))
            {
                report.warnings.Add("Static Sprite baseline report was not found.");
                return;
            }
            string json = File.ReadAllText(path);
            report.existingStaticAssets = ReadInt(json, "\"expectedImageSprites\":");
            report.validStaticAssets = ReadInt(json, "\"matchedImageSprites\":");
            if (report.existingStaticAssets != report.validStaticAssets)
                report.errors.Add("Existing static Sprite baseline is not fully matched.");
        }

        private static int ReadInt(string json, string marker)
        {
            int start = json.IndexOf(marker, StringComparison.Ordinal);
            if (start < 0) return 0;
            start += marker.Length;
            while (start < json.Length && char.IsWhiteSpace(json[start])) start++;
            int end = start;
            while (end < json.Length && char.IsDigit(json[end])) end++;
            return int.TryParse(json.Substring(start, end - start), out int value) ? value : 0;
        }

        private static void BuildScene(Dictionary<string, Font> fonts, BuildReport report)
        {
            Font titleFont = fonts["STXINWEI.TTF"];
            Font arialFont = fonts["MicrosoftArial.ttf"];
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.008f, 0.015f, 0.03f, 1f);
            GameObject lightObject = new GameObject("Directional Light", typeof(Light));
            lightObject.GetComponent<Light>().type = LightType.Directional;
            GameObject canvasObject = new GameObject("CocosUiFontMigrationAcceptance", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CocosUiFontMigrationDemo));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 100f;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            GameObject background = CreateRect("Background", canvasObject.transform, Vector2.zero, new Vector2(1920f, 1080f));
            background.AddComponent<Image>().color = new Color(0.008f, 0.015f, 0.03f, 1f);
            CreateText("Title", background.transform, "Cocos CSB Source Font Migration", titleFont, 42,
                new Vector2(0f, 455f), new Vector2(1600f, 72f)).color = new Color(0.55f, 0.9f, 1f, 1f);
            Text metrics = CreateText("Metrics", background.transform,
                "Static Sprite baseline: " + report.validStaticAssets + "/" + report.existingStaticAssets +
                "    |    Bound Prefabs: " + report.boundPrefabs + "/" + report.unambiguousBindings +
                "    |    Bound Text: " + report.boundTextNodes, arialFont, 26,
                new Vector2(0f, 370f), new Vector2(1700f, 54f));
            metrics.color = new Color(0.75f, 0.82f, 0.9f, 1f);

            List<CocosUiFontMigrationDemo.FontSample> samples = new List<CocosUiFontMigrationDemo.FontSample>();
            Text chinese = CreateFontCard(background.transform, new Vector2(-455f, 80f), "STXINWEI.TTF",
                "仙途万里 · 界面字体\n装备强化  战斗开始  任务完成\n壹贰叁肆伍  1234567890", titleFont);
            samples.Add(new CocosUiFontMigrationDemo.FontSample
            {
                text = chinese,
                expectedFontName = titleFont.name,
                requiredCharacters = "仙途界面装备任务完成"
            });
            Text latin = CreateFontCard(background.transform, new Vector2(455f, 80f), "MicrosoftArial.ttf",
                "LOGIN  ·  SCORE  ·  LOADING\nPLAYER  LEVEL  REWARD\nABCDEFGHIJKLMNOPQRSTUVWXYZ  0123456789", arialFont);
            samples.Add(new CocosUiFontMigrationDemo.FontSample
            {
                text = latin,
                expectedFontName = arialFont.name,
                requiredCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
            });

            Text policy = CreateText("Policy", background.transform,
                "Source-gated binding: " + report.unambiguousBindings + " unambiguous CSB    |    " +
                report.noExplicitFontCsb + " no explicit font (unchanged)    |    " + report.ambiguousFontCsb +
                " mixed MicrosoftArial + missing STLITI (excluded, no guessing)", arialFont, 22,
                new Vector2(0f, -315f), new Vector2(1780f, 60f));
            policy.color = new Color(1f, 0.78f, 0.38f, 1f);
            Text status = CreateText("RuntimeStatus", background.transform, "WAITING FOR PLAY MODE", arialFont, 25,
                new Vector2(0f, -435f), new Vector2(1700f, 80f));
            status.color = new Color(0.4f, 1f, 0.62f, 1f);
            canvasObject.GetComponent<CocosUiFontMigrationDemo>().Configure(samples, status);
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
        }

        private static Text CreateFontCard(Transform parent, Vector2 position, string label, string sample, Font font)
        {
            GameObject card = CreateRect("FontCard_" + label, parent, position, new Vector2(820f, 470f));
            card.AddComponent<Image>().color = new Color(0.035f, 0.065f, 0.11f, 0.98f);
            Text heading = CreateText("FontName", card.transform, label, font, 28,
                new Vector2(0f, 170f), new Vector2(760f, 54f));
            heading.color = new Color(0.45f, 0.88f, 1f, 1f);
            Text value = CreateText("Sample", card.transform, sample, font, 42,
                new Vector2(0f, -20f), new Vector2(760f, 280f));
            value.color = Color.white;
            return value;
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

        private static List<string> ScanFontReferences(string csbFile)
        {
            string ascii = Encoding.ASCII.GetString(File.ReadAllBytes(csbFile));
            return KnownFontReferences.Where(reference =>
                ascii.IndexOf(reference, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string FindFileIgnoreCase(string root, string fileName)
        {
            return Directory.GetFiles(root, "*", SearchOption.TopDirectoryOnly)
                .FirstOrDefault(path => string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase));
        }

        private static string HashFile(string path)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", string.Empty).ToLowerInvariant();
        }

        private static string Normalize(string value) => value.Replace('\\', '/');
    }
}
