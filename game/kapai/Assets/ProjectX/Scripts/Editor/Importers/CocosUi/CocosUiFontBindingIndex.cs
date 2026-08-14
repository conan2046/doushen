using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    [Serializable]
    public sealed class CocosUiFontBindingEntry
    {
        public string csbPath;
        public string prefabPath;
        public string fontReference;
        public string fontAssetPath;
        public string disposition;
        public int textNodes;
        public int assignedTextNodes;
        public List<string> sourceFontReferences = new List<string>();
    }

    [Serializable]
    public sealed class CocosUiFontBindingDocument
    {
        public string generatedAtUtc;
        public List<CocosUiFontBindingEntry> entries = new List<CocosUiFontBindingEntry>();
    }

    [Serializable]
    public sealed class CocosUiFontNodeBindingEntry
    {
        public string csbPath;
        public string nodePath;
        public string fontReference;
        public string fontAssetPath;
    }

    [Serializable]
    public sealed class CocosUiFontNodeBindingDocument
    {
        public string generatedAtUtc;
        public List<CocosUiFontNodeBindingEntry> entries = new List<CocosUiFontNodeBindingEntry>();
    }

    public sealed class CocosUiFontBindingIndex
    {
        public const string DefaultAssetPath = "Assets/ProjectX/CocosAssets/Fonts/cocos_ui_font_bindings.json";
        public const string NativeNodeAssetPath = "Assets/ProjectX/CocosAssets/Fonts/cocos_ui_font_native_node_bindings.json";
        private readonly Dictionary<string, string> fontAssetBySource =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> fontAssetBySourceNode =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private CocosUiFontBindingIndex(CocosUiFontBindingDocument document)
        {
            if (document == null || document.entries == null) return;
            foreach (CocosUiFontBindingEntry entry in document.entries)
            {
                if (entry == null || entry.disposition != "bound" ||
                    string.IsNullOrEmpty(entry.csbPath) || string.IsNullOrEmpty(entry.fontAssetPath)) continue;
                fontAssetBySource[Normalize(entry.csbPath)] = entry.fontAssetPath;
            }
        }

        public static CocosUiFontBindingIndex LoadDefault()
        {
            string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", DefaultAssetPath));
            CocosUiFontBindingIndex index = new CocosUiFontBindingIndex(File.Exists(fullPath)
                ? JsonUtility.FromJson<CocosUiFontBindingDocument>(File.ReadAllText(fullPath))
                : new CocosUiFontBindingDocument());
            string nodePath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", NativeNodeAssetPath));
            if (File.Exists(nodePath))
            {
                CocosUiFontNodeBindingDocument document = JsonUtility.FromJson<CocosUiFontNodeBindingDocument>(File.ReadAllText(nodePath));
                if (document != null && document.entries != null)
                    foreach (CocosUiFontNodeBindingEntry entry in document.entries)
                        if (entry != null && !string.IsNullOrEmpty(entry.csbPath) && !string.IsNullOrEmpty(entry.nodePath) && !string.IsNullOrEmpty(entry.fontAssetPath))
                            index.fontAssetBySourceNode[NodeKey(entry.csbPath, entry.nodePath)] = entry.fontAssetPath;
            }
            return index;
        }

        public Font ResolveFont(string source)
        {
            if (string.IsNullOrEmpty(source) || !fontAssetBySource.TryGetValue(Normalize(source), out string path))
                return null;
            return AssetDatabase.LoadAssetAtPath<Font>(path);
        }

        public Font ResolveFont(string source, string nodePath)
        {
            if (!string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(nodePath) &&
                fontAssetBySourceNode.TryGetValue(NodeKey(source, nodePath), out string path))
                return AssetDatabase.LoadAssetAtPath<Font>(path);
            return ResolveFont(source);
        }

        private static string Normalize(string value) => value.Replace('\\', '/');
        private static string NodeKey(string source, string nodePath) => Normalize(source) + "|" + Normalize(nodePath);
    }
}
