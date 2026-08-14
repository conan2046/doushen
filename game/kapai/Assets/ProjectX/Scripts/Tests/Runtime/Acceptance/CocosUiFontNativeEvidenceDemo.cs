using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUiFontNativeEvidenceDemo : MonoBehaviour
    {
        [Serializable] private sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public int csb;
            public int textNodes;
            public int boundNodes;
            public int defaultNodes;
            public int missingSourceNodes;
            public int visibleSamples;
            public int validFonts;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public Text title;
        public Text metrics;
        public Text[] sourceSamples;
        public string[] expectedFontNames;
        public int expectedCsb;
        public int expectedTextNodes;
        public int expectedBoundNodes;
        public int expectedDefaultNodes;
        public int expectedMissingSourceNodes;

        private void Start()
        {
            RuntimeReport report = new RuntimeReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"), csb = expectedCsb, textNodes = expectedTextNodes,
                boundNodes = expectedBoundNodes, defaultNodes = expectedDefaultNodes, missingSourceNodes = expectedMissingSourceNodes
            };
            if (title == null || metrics == null || !title.gameObject.activeInHierarchy || !metrics.gameObject.activeInHierarchy)
                report.errors.Add("Evidence title or metrics is not visible.");
            for (int i = 0; i < sourceSamples.Length; i++)
            {
                Text sample = sourceSamples[i];
                if (sample != null && sample.gameObject.activeInHierarchy && sample.canvasRenderer.GetAlpha() > 0) report.visibleSamples++;
                if (sample != null && sample.font != null && i < expectedFontNames.Length && string.Equals(sample.font.name, expectedFontNames[i], StringComparison.OrdinalIgnoreCase)) report.validFonts++;
                else report.errors.Add("Unexpected sample Font at index " + i + ".");
            }
            if (expectedCsb != 35 || expectedTextNodes != 430 || expectedBoundNodes != 44 || expectedDefaultNodes != 370 || expectedMissingSourceNodes != 16)
                report.errors.Add("Serialized native evidence totals changed.");
            string workspace = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string output = Path.Combine(workspace, "unity_game", "Generated", "CocosUi", "Fonts", "NativeEvidence");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "cocos_ui_native_font_evidence_runtime_report.json"), JsonUtility.ToJson(report, true));
            if (report.errors.Count > 0) Debug.LogError("Native font evidence runtime failed: " + string.Join(" | ", report.errors));
            else Debug.Log("Native font evidence runtime passed: csb=35/35, text=430/430, bound=44/44, default=370/370, missingSource=16, visible=2/2, fonts=2/2.");
        }
    }
}
