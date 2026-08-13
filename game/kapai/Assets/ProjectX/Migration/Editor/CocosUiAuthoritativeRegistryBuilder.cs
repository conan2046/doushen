using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiAuthoritativeRegistryBuilder
    {
        private const string PrefabDirectory = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
        private const string RegistryDirectory = "Assets/ProjectX/CocosAssets/UiMapping";
        private const string RegistryPath = RegistryDirectory + "/CocosUiAuthoritativeRegistry.asset";
        private const string ReportRelativePath = "../../../Generated/CocosUi/AuthoritativeMapping/cocos_ui_unity_registry_report.json";

        [Serializable]
        private sealed class RegistryReport
        {
            public string generatedAtUtc;
            public bool success;
            public string registryPath;
            public int prefabs;
            public int sources;
            public int nodes;
            public int duplicateSources;
            public int missingBindings;
            public int lookupFailures;
            public string registrySha256;
            public string[] errors;
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Build Authoritative UI Registry")]
        public static void Build()
        {
            Directory.CreateDirectory(RegistryDirectory);
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabDirectory });
            var entries = new List<CocosUiAuthoritativeRegistryEntry>();
            var errors = new List<string>();
            int missingBindings = 0;
            int nodes = 0;

            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                CocosUiBinding binding = prefab != null ? prefab.GetComponent<CocosUiBinding>() : null;
                if (binding == null || string.IsNullOrEmpty(binding.Source))
                {
                    missingBindings++;
                    errors.Add("Missing CocosUiBinding/source: " + path);
                    continue;
                }

                int nodeCount = binding.Nodes.Count;
                nodes += nodeCount;
                entries.Add(new CocosUiAuthoritativeRegistryEntry
                {
                    csbPath = CocosUiAuthoritativeRegistry.NormalizeCsbPath(binding.Source),
                    prefab = prefab,
                    nodeCount = nodeCount,
                });
            }

            entries.Sort((a, b) => string.CompareOrdinal(a.csbPath, b.csbPath));
            int duplicateSources = entries.GroupBy(e => e.csbPath, StringComparer.OrdinalIgnoreCase).Count(g => g.Count() > 1);
            if (duplicateSources != 0)
                errors.Add("Duplicate registry sources: " + duplicateSources);

            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<CocosUiAuthoritativeRegistry>();
                AssetDatabase.CreateAsset(registry, RegistryPath);
            }
            registry.Initialize(entries);
            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(RegistryPath, ImportAssetOptions.ForceUpdate);

            int lookupFailures = 0;
            foreach (CocosUiAuthoritativeRegistryEntry entry in entries)
            {
                if (!registry.TryGetPrefab(entry.csbPath, out GameObject resolved) || resolved != entry.prefab)
                    lookupFailures++;
            }
            if (lookupFailures != 0)
                errors.Add("Registry lookup failures: " + lookupFailures);

            string registryFullPath = Path.GetFullPath(RegistryPath);
            var report = new RegistryReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                success = errors.Count == 0 && entries.Count == 232 && nodes == 12177,
                registryPath = RegistryPath,
                prefabs = prefabGuids.Length,
                sources = entries.Count,
                nodes = nodes,
                duplicateSources = duplicateSources,
                missingBindings = missingBindings,
                lookupFailures = lookupFailures,
                registrySha256 = File.Exists(registryFullPath) ? ComputeSha256(registryFullPath) : string.Empty,
                errors = errors.ToArray(),
            };
            if (entries.Count != 232)
                errors.Add("Expected 232 sources, got " + entries.Count);
            if (nodes != 12177)
                errors.Add("Expected 12177 nodes, got " + nodes);
            report.errors = errors.ToArray();
            report.success = errors.Count == 0;

            string reportPath = Path.GetFullPath(Path.Combine(Application.dataPath, ReportRelativePath));
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            File.WriteAllText(reportPath, JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
            Debug.Log($"[CocosUiAuthoritativeRegistry] success={report.success} sources={report.sources} nodes={report.nodes} report={reportPath}");
            if (!report.success)
                throw new InvalidOperationException(string.Join("\n", errors));
        }

        private static string ComputeSha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
