using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    internal sealed class CocosUiStretchPolicy
    {
        private static CocosUiStretchPolicy instance;
        private static DateTime loadedWriteTimeUtc;
        private readonly Dictionary<string, CocosUiStretchRule> rules = new Dictionary<string, CocosUiStretchRule>();

        public static CocosUiStretchPolicy LoadDefault()
        {
            string path = Path.GetFullPath(Path.Combine(
                Application.dataPath,
                "../../../ImporterV2/config/cocos_ui_stretch_policies.json"));
            DateTime writeTimeUtc = File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;
            if (instance != null && writeTimeUtc == loadedWriteTimeUtc)
                return instance;

            instance = new CocosUiStretchPolicy();
            loadedWriteTimeUtc = writeTimeUtc;
            if (!File.Exists(path))
                return instance;

            CocosUiStretchPolicyDocument document = JsonUtility.FromJson<CocosUiStretchPolicyDocument>(File.ReadAllText(path));
            if (document == null || document.rules == null)
                return instance;

            foreach (CocosUiStretchRule rule in document.rules)
            {
                if (rule == null || string.IsNullOrEmpty(rule.source) || string.IsNullOrEmpty(rule.nodePath))
                    continue;
                instance.rules[Key(rule.source, rule.nodePath)] = rule;
            }
            return instance;
        }

        public CocosUiStretchRule Find(string source, string nodePath)
        {
            CocosUiStretchRule rule;
            rules.TryGetValue(Key(source, nodePath), out rule);
            return rule;
        }

        private static string Key(string source, string nodePath)
        {
            return (source ?? string.Empty).Replace("\\", "/") + "|" + (nodePath ?? string.Empty).Replace("\\", "/");
        }
    }

    [Serializable]
    internal sealed class CocosUiStretchPolicyDocument
    {
        public List<CocosUiStretchRule> rules;
    }

    [Serializable]
    internal sealed class CocosUiStretchRule
    {
        public string source;
        public string nodePath;
        public string mode;
        public CocosRect capInsets;
        public string note;
    }
}
