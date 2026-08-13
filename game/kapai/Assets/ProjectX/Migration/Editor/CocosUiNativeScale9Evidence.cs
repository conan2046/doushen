using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    internal sealed class CocosUiNativeScale9Evidence
    {
        private const float Tolerance = 0.01f;
        private static CocosUiNativeScale9Evidence instance;
        private static DateTime loadedWriteTimeUtc;
        private readonly Dictionary<string, NativeScale9NodeEvidence> entries =
            new Dictionary<string, NativeScale9NodeEvidence>();

        public static CocosUiNativeScale9Evidence LoadDefault()
        {
            string path = Path.GetFullPath(Path.Combine(
                Application.dataPath,
                "../../../Generated/CocosUi/NativeScale9Evidence/NativeScale9_NodeEvidence.jsonl"));
            DateTime writeTimeUtc = File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;
            if (instance != null && writeTimeUtc == loadedWriteTimeUtc)
                return instance;

            instance = new CocosUiNativeScale9Evidence();
            loadedWriteTimeUtc = writeTimeUtc;
            if (!File.Exists(path))
                return instance;

            foreach (string line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                NativeScale9NodeEvidence entry = JsonUtility.FromJson<NativeScale9NodeEvidence>(line);
                if (entry == null || !entry.found || !entry.scale9_enabled ||
                    string.IsNullOrEmpty(entry.source) || string.IsNullOrEmpty(entry.path))
                    continue;
                instance.entries[Key(entry.source, entry.path)] = entry;
            }
            return instance;
        }

        public bool Matches(string source, string nodePath, Rect targetRect)
        {
            NativeScale9NodeEvidence entry;
            if (!entries.TryGetValue(Key(source, nodePath), out entry))
                return false;
            return Mathf.Abs(targetRect.width - entry.width) <= Tolerance &&
                   Mathf.Abs(targetRect.height - entry.height) <= Tolerance;
        }

        private static string Key(string source, string nodePath)
        {
            return (source ?? string.Empty).Replace("\\", "/") + "|" +
                   (nodePath ?? string.Empty).Replace("\\", "/");
        }
    }

    [Serializable]
    internal sealed class NativeScale9NodeEvidence
    {
        public string source;
        public string path;
        public bool found;
        public bool scale9_enabled;
        public float width;
        public float height;
    }
}
