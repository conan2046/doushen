using System;
using System.Collections.Generic;
using System.IO;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiSafeVisualWarningResolver
    {
        private const string PrefabRoot = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
        private const float Tolerance = 0.01f;

        [MenuItem("ProjectX/Cocos UI Importer V2/Resolve Safe Visual Warnings")]
        public static void Resolve()
        {
            string generatedRoot = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../Generated/CocosUi/VisualWarnings"));
            string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string backupRoot = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../.local/backups/cocos-ui-visual-warnings/" + timestamp));
            Directory.CreateDirectory(generatedRoot);
            Directory.CreateDirectory(backupRoot);

            BuildReport report = new BuildReport
            {
                generatedAt = DateTime.Now.ToString("s"),
                scope = "Unity UI presentation only; runtime text sizing and acceptance classification",
                backupRoot = Normalize(backupRoot)
            };
            Manifest manifest = new Manifest { generatedAt = report.generatedAt };
            RollbackManifest rollback = new RollbackManifest { generatedAt = report.generatedAt };

            try
            {
                string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabRoot });
                Array.Sort(guids, StringComparer.OrdinalIgnoreCase);
                report.scannedPrefabs = guids.Length;
                foreach (string guid in guids)
                {
                    string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                    ResolvePrefab(prefabPath, backupRoot, report, manifest, rollback);
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }

            report.success = report.errors.Count == 0;
            File.WriteAllText(Path.Combine(generatedRoot, "cocos_ui_visual_warning_manifest.json"),
                JsonUtility.ToJson(manifest, true));
            File.WriteAllText(Path.Combine(generatedRoot, "cocos_ui_visual_warning_rollback.json"),
                JsonUtility.ToJson(rollback, true));
            File.WriteAllText(Path.Combine(generatedRoot, "cocos_ui_visual_warning_build_report.json"),
                JsonUtility.ToJson(report, true));

            if (!report.success)
                throw new InvalidOperationException("Safe visual warning resolution failed: " +
                    string.Join(" | ", report.errors));

            Debug.Log("Cocos UI safe visual warnings resolved: scannedPrefabs=" + report.scannedPrefabs +
                ", modifiedPrefabs=" + report.modifiedPrefabs + ", fittedTextNodes=" +
                report.fittedTextNodes + ", backups=" + backupRoot);
        }

        private static void ResolvePrefab(string prefabPath, string backupRoot, BuildReport report,
            Manifest manifest, RollbackManifest rollback)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                List<Text> candidates = new List<Text>();
                foreach (Text text in root.GetComponentsInChildren<Text>(true))
                {
                    Rect rect = text.rectTransform.rect;
                    if (rect.width <= Tolerance || rect.height <= Tolerance)
                        candidates.Add(text);
                }
                if (candidates.Count == 0)
                    return;

                string prefabFullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", prefabPath));
                string relative = prefabPath.Substring("Assets/".Length)
                    .Replace('/', Path.DirectorySeparatorChar);
                string backupPath = Path.Combine(backupRoot, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(backupPath));
                File.Copy(prefabFullPath, backupPath, true);
                rollback.modifiedPrefabs.Add(new RollbackEntry
                {
                    destination = Normalize(prefabFullPath),
                    backup = Normalize(backupPath)
                });

                CocosUiBinding binding = root.GetComponent<CocosUiBinding>();
                int aniBindingsBefore = root.GetComponentsInChildren<CocosUiAniBindingSet>(true).Length;
                foreach (Text text in candidates)
                {
                    Rect rect = text.rectTransform.rect;
                    ContentSizeFitter fitter = text.GetComponent<ContentSizeFitter>();
                    if (fitter == null)
                        fitter = text.gameObject.AddComponent<ContentSizeFitter>();
                    fitter.horizontalFit = rect.width <= Tolerance
                        ? ContentSizeFitter.FitMode.PreferredSize
                        : ContentSizeFitter.FitMode.Unconstrained;
                    fitter.verticalFit = rect.height <= Tolerance
                        ? ContentSizeFitter.FitMode.PreferredSize
                        : ContentSizeFitter.FitMode.Unconstrained;
                    EditorUtility.SetDirty(fitter);

                    CocosNodeMetadata metadata = text.GetComponent<CocosNodeMetadata>();
                    manifest.entries.Add(new ManifestEntry
                    {
                        source = binding != null ? binding.Source : string.Empty,
                        prefabPath = prefabPath,
                        nodePath = metadata != null ? metadata.path : BuildTransformPath(text.transform, root.transform),
                        fitWidth = rect.width <= Tolerance,
                        fitHeight = rect.height <= Tolerance,
                        fontPreserved = text.font != null
                    });
                    report.fittedTextNodes++;
                }

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                int aniBindingsAfter = root.GetComponentsInChildren<CocosUiAniBindingSet>(true).Length;
                if (aniBindingsAfter != aniBindingsBefore)
                    report.errors.Add("Animation binding component count changed: " + prefabPath);
                report.modifiedPrefabs++;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static string BuildTransformPath(Transform value, Transform root)
        {
            string path = value.name;
            Transform current = value.parent;
            while (current != null && current != root)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }

        private static string Normalize(string path)
        {
            return path.Replace('\\', '/');
        }

        [Serializable]
        private sealed class BuildReport
        {
            public string generatedAt;
            public string scope;
            public string backupRoot;
            public int scannedPrefabs;
            public int modifiedPrefabs;
            public int fittedTextNodes;
            public bool success;
            public List<string> errors = new List<string>();
        }

        [Serializable]
        private sealed class Manifest
        {
            public string generatedAt;
            public List<ManifestEntry> entries = new List<ManifestEntry>();
        }

        [Serializable]
        private sealed class ManifestEntry
        {
            public string source;
            public string prefabPath;
            public string nodePath;
            public bool fitWidth;
            public bool fitHeight;
            public bool fontPreserved;
        }

        [Serializable]
        private sealed class RollbackManifest
        {
            public string generatedAt;
            public List<RollbackEntry> modifiedPrefabs = new List<RollbackEntry>();
        }

        [Serializable]
        private sealed class RollbackEntry
        {
            public string destination;
            public string backup;
        }
    }
}
