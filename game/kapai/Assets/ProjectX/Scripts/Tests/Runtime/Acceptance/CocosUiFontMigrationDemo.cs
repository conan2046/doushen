using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUiFontMigrationDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class FontSample
        {
            public Text text;
            public string expectedFontName;
            public string requiredCharacters;
        }

        [Serializable]
        private sealed class PlayModeReport
        {
            public string generatedAtUtc;
            public int configuredSamples;
            public int loadedFonts;
            public int visibleSamples;
            public int coveredRequiredCharacters;
            public int requiredCharacters;
            public string screenshotPath;
            public string screenshotSha256;
            public long screenshotBytes;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [SerializeField] private List<FontSample> samples = new List<FontSample>();
        [SerializeField] private Text statusLabel;

        public void Configure(List<FontSample> value, Text status)
        {
            samples = value;
            statusLabel = status;
        }

        private IEnumerator Start()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            PlayModeReport report = new PlayModeReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                configuredSamples = samples.Count
            };
            foreach (FontSample sample in samples)
            {
                if (sample.text == null || sample.text.font == null)
                {
                    report.errors.Add("A configured font sample has no Text/Font asset.");
                    continue;
                }
                report.loadedFonts++;
                if (!string.Equals(sample.text.font.name, sample.expectedFontName, StringComparison.OrdinalIgnoreCase))
                    report.errors.Add("Unexpected Font asset: " + sample.text.font.name + " expected " + sample.expectedFontName + ".");
                if (sample.text.cachedTextGenerator.characterCountVisible > 0) report.visibleSamples++;
                foreach (char character in sample.requiredCharacters ?? string.Empty)
                {
                    if (char.IsWhiteSpace(character)) continue;
                    report.requiredCharacters++;
                    if (sample.text.font.HasCharacter(character)) report.coveredRequiredCharacters++;
                    else report.errors.Add(sample.text.font.name + " is missing required character U+" + ((int)character).ToString("X4") + ".");
                }
            }
            if (report.configuredSamples != 2) report.errors.Add("Configured samples were " + report.configuredSamples + "/2.");
            if (report.loadedFonts != 2) report.errors.Add("Loaded fonts were " + report.loadedFonts + "/2.");
            if (report.visibleSamples != 2) report.errors.Add("Visible samples were " + report.visibleSamples + "/2.");
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL", report);
            yield return null;
            Capture(report);
            if (report.screenshotBytes <= 0) report.errors.Add("The 1920x1080 contact sheet was not written.");
            WriteReport(report);
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL", report);
            if (report.errors.Count == 0)
                Debug.Log("Cocos UI font Play Mode acceptance passed: fonts=2/2, visible=2/2, glyphs=" +
                    report.coveredRequiredCharacters + "/" + report.requiredCharacters, this);
            else
                Debug.LogError("Cocos UI font acceptance failed: " + string.Join(" | ", report.errors), this);
        }

        private void RefreshStatus(string state, PlayModeReport report)
        {
            if (statusLabel != null)
                statusLabel.text = "COCOS UI FONT MIGRATION  |  " + state + "\nFonts " + report.loadedFonts +
                    "/2   Visible " + report.visibleSamples + "/2   Glyphs " + report.coveredRequiredCharacters +
                    "/" + report.requiredCharacters;
        }

        private static void Capture(PlayModeReport report)
        {
            Camera camera = Camera.main;
            if (camera == null) { report.errors.Add("Main Camera was not found."); return; }
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "ProjectX/Migration/Evidence/CocosUiFonts/CocosUiFonts_ContactSheet_1920x1080.png"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            RenderTexture target = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            Texture2D texture = null;
            try
            {
                target.Create();
                camera.targetTexture = target;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(1920, 1080, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0f, 0f, 1920f, 1080f), 0, 0);
                texture.Apply(false, false);
                byte[] png = texture.EncodeToPNG();
                File.WriteAllBytes(path, png);
                using (SHA256 sha = SHA256.Create())
                    report.screenshotSha256 = BitConverter.ToString(sha.ComputeHash(png)).Replace("-", string.Empty).ToLowerInvariant();
                report.screenshotPath = path.Replace('\\', '/');
                report.screenshotBytes = png.LongLength;
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                if (texture != null) Destroy(texture);
                target.Release();
                Destroy(target);
            }
        }

        private static void WriteReport(PlayModeReport report)
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Fonts"));
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "cocos_ui_font_playmode_report.json"), JsonUtility.ToJson(report, true));
        }
    }
}
