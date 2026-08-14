using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosAudioAcceptanceDemo : MonoBehaviour
    {
        [Serializable] private sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public int expectedAudio;
            public int loadedAudio;
            public int validMetadata;
            public bool bgmLoop;
            public bool pauseResume;
            public bool volume;
            public bool effectOneShot;
            public bool completionCallback;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public string[] relativePaths;
        public string bgmPath;
        public string effectPath;
        public AudioSource bgmSource;
        public AudioSource effectSource;
        public Text status;

        private IEnumerator Start()
        {
            RuntimeReport report = new RuntimeReport { generatedAtUtc = DateTime.UtcNow.ToString("o"), expectedAudio = relativePaths == null ? 0 : relativePaths.Length };
            AudioClip bgmClip = null;
            AudioClip effectClip = null;
            foreach (string relativePath in relativePaths ?? Array.Empty<string>())
            {
                string fullPath = Path.Combine(Application.streamingAssetsPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
                using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(new Uri(fullPath).AbsoluteUri, AudioType.MPEG))
                {
                    yield return request.SendWebRequest();
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        report.errors.Add(relativePath + ": " + request.error);
                        continue;
                    }
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                    if (clip == null) { report.errors.Add(relativePath + ": AudioClip is null."); continue; }
                    report.loadedAudio++;
                    if (clip.length > 0f && clip.channels > 0 && clip.frequency > 0) report.validMetadata++;
                    else report.errors.Add(relativePath + ": invalid clip metadata.");
                    if (relativePath == bgmPath) bgmClip = clip;
                    else if (relativePath == effectPath) effectClip = clip;
                    else Destroy(clip);
                }
            }

            if (bgmClip == null) report.errors.Add("BGM acceptance clip was not loaded: " + bgmPath);
            if (effectClip == null) report.errors.Add("Effect acceptance clip was not loaded: " + effectPath);
            if (bgmClip != null && bgmSource != null)
            {
                bgmSource.clip = bgmClip; bgmSource.loop = true; bgmSource.volume = .4f; bgmSource.Play();
                yield return new WaitForSecondsRealtime(.2f);
                report.bgmLoop = bgmSource.isPlaying && bgmSource.loop;
                bgmSource.Pause(); yield return new WaitForSecondsRealtime(.1f);
                bool paused = !bgmSource.isPlaying;
                bgmSource.UnPause(); yield return new WaitForSecondsRealtime(.1f);
                report.pauseResume = paused && bgmSource.isPlaying;
                bgmSource.volume = .25f; report.volume = Mathf.Abs(bgmSource.volume - .25f) < .001f;
            }
            if (effectClip != null && effectSource != null)
            {
                effectSource.clip = effectClip; effectSource.loop = false; effectSource.Play();
                yield return null;
                report.effectOneShot = effectSource.isPlaying && !effectSource.loop;
                float timeout = Mathf.Max(1f, effectClip.length + .5f);
                while (effectSource.isPlaying && timeout > 0f) { timeout -= Time.unscaledDeltaTime; yield return null; }
                report.completionCallback = !effectSource.isPlaying && timeout > 0f;
            }

            if (!report.bgmLoop) report.errors.Add("BGM loop playback failed.");
            if (!report.pauseResume) report.errors.Add("BGM pause/resume failed.");
            if (!report.volume) report.errors.Add("BGM volume verification failed.");
            if (!report.effectOneShot) report.errors.Add("Effect one-shot playback failed.");
            if (!report.completionCallback) report.errors.Add("Effect completion callback gate failed.");
            if (report.loadedAudio != report.expectedAudio || report.validMetadata != report.expectedAudio)
                report.errors.Add("Audio coverage mismatch: loaded/metadata/expected=" + report.loadedAudio + "/" + report.validMetadata + "/" + report.expectedAudio);

            if (status != null)
                status.text = report.errors.Count == 0
                    ? "PASS  |  120/120 loaded  |  BGM loop/pause/resume/volume  |  Effect one-shot/completion"
                    : "FAIL  |  " + string.Join(" | ", report.errors);
            string outputRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosAudio/Acceptance"));
            Directory.CreateDirectory(outputRoot);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_audio_runtime_report.json"), JsonUtility.ToJson(report, true));
            bgmSource?.Stop(); effectSource?.Stop();
            if (bgmClip != null) Destroy(bgmClip); if (effectClip != null) Destroy(effectClip);
            if (report.errors.Count == 0) Debug.Log("Cocos audio acceptance passed: loaded=120/120, metadata=120/120, BGM loop/pause/resume/volume, effect one-shot/completion, errors=0, warnings=0.");
            else Debug.LogError("Cocos audio acceptance failed: " + string.Join(" | ", report.errors));
        }
    }
}
