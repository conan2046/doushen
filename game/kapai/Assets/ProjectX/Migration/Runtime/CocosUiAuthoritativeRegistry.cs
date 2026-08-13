using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosUiAuthoritativeRegistryEntry
    {
        public string csbPath;
        public GameObject prefab;
        public int nodeCount;
    }

    public sealed class CocosUiAuthoritativeRegistry : ScriptableObject
    {
        [SerializeField] private List<CocosUiAuthoritativeRegistryEntry> entries = new List<CocosUiAuthoritativeRegistryEntry>();

        public IReadOnlyList<CocosUiAuthoritativeRegistryEntry> Entries => entries;

        public void Initialize(List<CocosUiAuthoritativeRegistryEntry> sourceEntries)
        {
            entries = sourceEntries ?? new List<CocosUiAuthoritativeRegistryEntry>();
        }

        public bool TryGetPrefab(string cocosCsbPath, out GameObject prefab)
        {
            string normalized = NormalizeCsbPath(cocosCsbPath);
            for (int i = 0; i < entries.Count; i++)
            {
                CocosUiAuthoritativeRegistryEntry entry = entries[i];
                if (entry != null && string.Equals(entry.csbPath, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    prefab = entry.prefab;
                    return prefab != null;
                }
            }

            // Original Lua frequently uses a short csd/<file>.csb path while the
            // authoritative source lives in a subdirectory. Resolve it only when
            // the basename is unique; ambiguity remains a hard failure.
            string basename = GetBasename(normalized);
            CocosUiAuthoritativeRegistryEntry unique = null;
            for (int i = 0; i < entries.Count; i++)
            {
                CocosUiAuthoritativeRegistryEntry entry = entries[i];
                if (entry == null || !string.Equals(GetBasename(entry.csbPath), basename, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (unique != null)
                {
                    prefab = null;
                    return false;
                }
                unique = entry;
            }
            if (unique != null)
            {
                prefab = unique.prefab;
                return prefab != null;
            }

            prefab = null;
            return false;
        }

        private static string GetBasename(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            int slash = value.LastIndexOf('/');
            return slash >= 0 ? value.Substring(slash + 1) : value;
        }

        public static string NormalizeCsbPath(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;
            string normalized = value.Trim().Replace('\\', '/');
            while (normalized.StartsWith("./", StringComparison.Ordinal))
                normalized = normalized.Substring(2);
            return normalized;
        }
    }
}
