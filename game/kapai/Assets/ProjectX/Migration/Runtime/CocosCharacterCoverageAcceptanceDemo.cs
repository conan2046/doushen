using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosCharacterCoverageAcceptanceDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public int configuredPlayers;
            public int loadedPlayers;
            public int frameSequenceChecks;
            public int frameSequencePassed;
            public bool directionActionPassed;
            public bool horizontalFlipPassed;
            public int transformChecks;
            public int transformPassed;
            public int loopChecks;
            public int loopPassed;
            public bool onceCompleted;
            public bool onceStoppedAtLastFrame;
            public string screenshotPath;
            public string screenshotSha256;
            public List<string> resources = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [Serializable]
        public sealed class TransformExpectation
        {
            public CocosAniPlayer player;
            public Vector2 anchoredPosition;
            public Vector2 localScale;
        }

        [SerializeField] private List<CocosAniPlayer> players = new List<CocosAniPlayer>();
        [SerializeField] private List<TransformExpectation> transforms = new List<TransformExpectation>();
        [SerializeField] private CocosAniPlayer directionProbe;
        [SerializeField] private CocosAniPlayer onceProbe;
        [SerializeField] private Text status;

        public void Configure(List<CocosAniPlayer> valuePlayers, List<TransformExpectation> valueTransforms,
            CocosAniPlayer valueDirectionProbe, CocosAniPlayer valueOnceProbe, Text valueStatus)
        {
            players = valuePlayers;
            transforms = valueTransforms;
            directionProbe = valueDirectionProbe;
            onceProbe = valueOnceProbe;
            status = valueStatus;
        }

        private IEnumerator Start()
        {
            RuntimeReport report = new RuntimeReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                configuredPlayers = players.Count
            };
            foreach (CocosAniPlayer player in players)
            {
                report.resources.Add(player.ResourcePath);
                if (player.IsLoaded) report.loadedPlayers++;
                if (!player.IsLoaded) report.errors.Add(player.ResourcePath + ": " + player.LoadError);
                report.frameSequenceChecks++;
                int before = player.CurrentActionFrame;
                player.AdvanceOneFrame();
                int expected = player.CurrentActionFrameCount > 1 ? 1 : 0;
                if (before == 0 && player.CurrentActionFrame == expected) report.frameSequencePassed++;
            }

            if (directionProbe != null && directionProbe.IsLoaded && directionProbe.ActionCount >= 5)
            {
                directionProbe.SetAction(4, true);
                report.directionActionPassed = directionProbe.ActionIndex == 4 && directionProbe.CurrentActionFrame == 0;
                Vector3 scale = directionProbe.transform.localScale;
                directionProbe.transform.localScale = new Vector3(-Mathf.Abs(scale.x), scale.y, scale.z);
                report.horizontalFlipPassed = directionProbe.IsFlippedX;
            }

            foreach (TransformExpectation expectation in transforms)
            {
                report.transformChecks++;
                RectTransform rect = expectation.player.transform as RectTransform;
                Vector2 actualScale = new Vector2(Mathf.Abs(rect.localScale.x), Mathf.Abs(rect.localScale.y));
                if (Vector2.Distance(rect.anchoredPosition, expectation.anchoredPosition) < 0.01f &&
                    Vector2.Distance(actualScale, expectation.localScale) < 0.01f)
                    report.transformPassed++;
            }

            foreach (CocosAniPlayer player in players)
            {
                report.loopChecks++;
                player.PlayLoop(0);
                int startFrame = player.CurrentActionFrame;
                yield return new WaitForSecondsRealtime(Mathf.Max(0.25f, player.CurrentFrameDuration * 3f));
                if (player.IsPlaying && (player.CurrentActionFrame != startFrame || player.CurrentActionFrameCount == 1))
                    report.loopPassed++;
            }

            bool onceCallback = false;
            onceProbe.PlayOnce(0, ignored => onceCallback = true);
            float deadline = Time.unscaledTime + 8f;
            while (onceProbe.IsPlaying && Time.unscaledTime < deadline) yield return null;
            report.onceCompleted = onceCallback;
            report.onceStoppedAtLastFrame = !onceProbe.IsPlaying &&
                onceProbe.CurrentActionFrame == onceProbe.CurrentActionFrameCount - 1;

            Validate(report);
            SetStatus(report.errors.Count == 0 ? "PASS" : "FAIL");
            yield return new WaitForEndOfFrame();
            Capture(report);
            WriteReport(report);
            if (report.errors.Count == 0)
                Debug.Log("Character animation coverage acceptance passed: loaded=" + report.loadedPlayers + "/" + report.configuredPlayers, this);
            else
                Debug.LogError("Character animation coverage acceptance failed: " + string.Join(" | ", report.errors), this);
        }

        private static void Validate(RuntimeReport report)
        {
            if (report.loadedPlayers != report.configuredPlayers) report.errors.Add("Resource loading coverage failed.");
            if (report.frameSequencePassed != report.frameSequenceChecks) report.errors.Add("Frame sequence coverage failed.");
            if (!report.directionActionPassed) report.errors.Add("Five-direction action mapping failed.");
            if (!report.horizontalFlipPassed) report.errors.Add("Horizontal direction flip failed.");
            if (report.transformPassed != report.transformChecks) report.errors.Add("Position/scale preservation failed.");
            if (report.loopPassed != report.loopChecks) report.errors.Add("Loop playback failed.");
            if (!report.onceCompleted) report.errors.Add("Completion callback did not fire.");
            if (!report.onceStoppedAtLastFrame) report.errors.Add("One-shot playback did not stop at the last frame.");
        }

        private static void Capture(RuntimeReport report)
        {
            Camera camera = Camera.main;
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "ProjectX/Migration/Evidence/CharacterAnimationCoverage/CharacterAnimationCoverage_PlayMode_1920x1080.png"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            RenderTexture target = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            RenderTexture previous = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            Texture2D texture = new Texture2D(1920, 1080, TextureFormat.RGBA32, false);
            try
            {
                camera.targetTexture = target;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                report.screenshotPath = path.Replace('\\', '/');
                using (System.Security.Cryptography.SHA256 sha = System.Security.Cryptography.SHA256.Create())
                    report.screenshotSha256 = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previous;
                target.Release();
                Destroy(target);
                Destroy(texture);
            }
        }

        private static void WriteReport(RuntimeReport report)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../Generated/CocosAni/CharacterCoverage/character_animation_runtime_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
        }

        private void SetStatus(string value)
        {
            if (status != null) status.text = "CHARACTER ANI COVERAGE  |  " + value;
        }
    }
}
