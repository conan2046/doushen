using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUnifiedPresentationAcceptanceDemo : MonoBehaviour
    {
        [Serializable] private sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public int fontsLoaded;
            public int fontsWithRequiredGlyphs;
            public int aniLoaded;
            public int aniFrameAdvanced;
            public bool audioFreshPass;
            public bool particleFreshPass;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public Font[] fonts;
        public Text[] fontSamples;
        public CocosAniPlayer[] aniPlayers;
        public Text status;

        private IEnumerator Start()
        {
            DateTime gateStart = DateTime.UtcNow;
            RuntimeReport report = new RuntimeReport { generatedAtUtc = gateStart.ToString("o") };
            string required = "字体ABC123封神";
            for (int i = 0; i < (fonts == null ? 0 : fonts.Length); i++)
            {
                Font font = fonts[i];
                if (font == null) { report.errors.Add("Font asset is null at index " + i); continue; }
                report.fontsLoaded++;
                font.RequestCharactersInTexture(required, 32);
                bool valid = true;
                foreach (char ch in required) if (!font.HasCharacter(ch)) { valid = false; break; }
                if (valid) report.fontsWithRequiredGlyphs++; else report.errors.Add(font.name + ": required glyph coverage failed.");
                if (fontSamples != null && i < fontSamples.Length && fontSamples[i] != null) fontSamples[i].font = font;
            }

            int[] initialFrames = new int[aniPlayers == null ? 0 : aniPlayers.Length];
            for (int i = 0; i < initialFrames.Length; i++)
            {
                CocosAniPlayer player = aniPlayers[i];
                if (player != null && player.IsLoaded) { report.aniLoaded++; initialFrames[i] = player.CurrentActionFrame; player.PlayLoop(); }
                else report.errors.Add("ANI player failed to load at index " + i);
            }
            yield return new WaitForSecondsRealtime(.8f);
            for (int i = 0; i < initialFrames.Length; i++) if (aniPlayers[i] != null && aniPlayers[i].CurrentActionFrame != initialFrames[i]) report.aniFrameAdvanced++; else report.errors.Add("ANI frame did not advance at index " + i);

            string audioReport = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAudio/Acceptance/cocos_audio_runtime_report.json"));
            string particleReport = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosParticles/Acceptance/cocos_particle_runtime_report.json"));
            float timeout = 14f;
            while (timeout > 0f && (!IsFreshPass(audioReport, gateStart, "\"loadedAudio\": 120") || !IsFreshPass(particleReport, gateStart, "\"loadedParticles\": 7"))) { timeout -= Time.unscaledDeltaTime; yield return null; }
            report.audioFreshPass = IsFreshPass(audioReport, gateStart, "\"loadedAudio\": 120");
            report.particleFreshPass = IsFreshPass(particleReport, gateStart, "\"loadedParticles\": 7");
            if (report.fontsLoaded != 2 || report.fontsWithRequiredGlyphs != 2) report.errors.Add("Font coverage mismatch: loaded/glyphs=" + report.fontsLoaded + "/" + report.fontsWithRequiredGlyphs);
            if (report.aniLoaded != 2 || report.aniFrameAdvanced != 2) report.errors.Add("ANI coverage mismatch: loaded/advanced=" + report.aniLoaded + "/" + report.aniFrameAdvanced);
            if (!report.audioFreshPass) report.errors.Add("Fresh audio gate report did not pass.");
            if (!report.particleFreshPass) report.errors.Add("Fresh particle gate report did not pass.");
            status.text = report.errors.Count == 0 ? "PASS  |  fonts 2/2  |  ANI 2/2 advancing  |  audio 120/120 fresh  |  particles 7/7 fresh" : "FAIL  |  " + string.Join(" | ", report.errors);
            string outputRoot=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Generated/CocosPresentation/UnifiedAcceptance"));Directory.CreateDirectory(outputRoot);File.WriteAllText(Path.Combine(outputRoot,"cocos_presentation_unified_runtime_report.json"),JsonUtility.ToJson(report,true));
            if(report.errors.Count==0)Debug.Log("Unified Cocos presentation acceptance passed: fonts=2/2, ANI loaded/advanced=2/2, audio=120/120 fresh, particles=7/7 fresh, errors=0, warnings=0.");else Debug.LogError("Unified presentation acceptance failed: "+string.Join(" | ",report.errors));
        }

        private static bool IsFreshPass(string path,DateTime start,string marker)
        {
            if(!File.Exists(path)||File.GetLastWriteTimeUtc(path)<start.AddSeconds(-1))return false;
            string text=File.ReadAllText(path);return text.Contains(marker)&&text.Contains("\"errors\": []")&&text.Contains("\"warnings\": []");
        }
    }
}
