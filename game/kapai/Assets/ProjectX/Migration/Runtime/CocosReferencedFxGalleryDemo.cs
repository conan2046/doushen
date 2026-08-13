using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosReferencedFxGalleryDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class AcceptanceReport
        {
            public string generatedAtUtc;
            public int configuredPlayers;
            public int loadedPlayers;
            public int advancedPlayers;
            public int loopingPlayers;
            public int onceCallbacks;
            public bool onceStoppedAtLastFrame;
            public string onceResource;
            public string screenshotPath;
            public string screenshotSha256;
            public long screenshotBytes;
            public List<string> resources = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [SerializeField] private List<CocosAniPlayer> players = new List<CocosAniPlayer>();
        [SerializeField] private Text statusLabel;

        public void Configure(List<CocosAniPlayer> value, Text status)
        {
            players = value;
            statusLabel = status;
        }

        private IEnumerator Start()
        {
            AcceptanceReport report = new AcceptanceReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                configuredPlayers = players.Count
            };
            bool[] advanced = new bool[players.Count];
            for (int i = 0; i < players.Count; i++)
            {
                CocosAniPlayer player = players[i];
                report.resources.Add(player.ResourcePath);
                if (player.IsLoaded) report.loadedPlayers++;
                int playerIndex = i;
                player.SetFrameCallback(1, ignored => advanced[playerIndex] = true);
                player.PlayLoop(0);
            }
            RefreshStatus("RUNNING", report);
            float observationDeadline = Time.unscaledTime + 2f;
            while (Time.unscaledTime < observationDeadline) yield return null;
            for (int i = 0; i < advanced.Length; i++)
                if (advanced[i]) report.advancedPlayers++;

            CocosAniPlayer oncePlayer = players.Find(player => player.ResourcePath == "res2/fx/wancheng");
            if (oncePlayer != null)
            {
                report.onceResource = oncePlayer.ResourcePath;
                oncePlayer.PlayOnce(0, ignored => report.onceCallbacks++);
                float deadline = Time.unscaledTime + 5f;
                while (oncePlayer.IsPlaying && Time.unscaledTime < deadline) yield return null;
                report.onceStoppedAtLastFrame = !oncePlayer.IsPlaying &&
                    oncePlayer.CurrentActionFrame == oncePlayer.CurrentActionFrameCount - 1;
            }
            for (int i = 0; i < players.Count; i++)
                if (players[i] != oncePlayer && players[i].IsLooping && players[i].IsPlaying) report.loopingPlayers++;

            Validate(report);
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL", report);
            yield return null;
            CapturePlayModeEvidence(report);
            if (report.screenshotBytes <= 0) report.errors.Add("The 1920x1080 evidence screenshot was not written.");
            WriteReport(report);
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL", report);
            if (report.errors.Count == 0)
                Debug.Log("Referenced FX Play Mode acceptance passed: loaded=16/16, advanced=16/16, once=1/1", this);
            else
                Debug.LogError("Referenced FX acceptance failed: " + string.Join(" | ", report.errors), this);
        }

        private static void Validate(AcceptanceReport report)
        {
            if (report.configuredPlayers != 16) report.errors.Add("Configured players were " + report.configuredPlayers + "/16.");
            if (report.loadedPlayers != 16) report.errors.Add("Loaded players were " + report.loadedPlayers + "/16.");
            if (report.advancedPlayers != 16) report.errors.Add("Advanced players were " + report.advancedPlayers + "/16.");
            if (report.loopingPlayers != 15) report.errors.Add("Looping players were " + report.loopingPlayers + "/15.");
            if (report.onceCallbacks != 1) report.errors.Add("Once callbacks were " + report.onceCallbacks + "/1.");
            if (!report.onceStoppedAtLastFrame) report.errors.Add("The once-play resource did not stop at its final frame.");
        }

        private static void CapturePlayModeEvidence(AcceptanceReport report)
        {
            Camera camera = Camera.main;
            if (camera == null) { report.errors.Add("Main Camera was not found."); return; }
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "ProjectX/Migration/Evidence/ReferencedFx/ReferencedFx_PlayMode_1920x1080.png"));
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

        private static void WriteReport(AcceptanceReport report)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../Generated/CocosAni/ReferencedFx/referenced_fx_playmode_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
        }

        private void RefreshStatus(string state, AcceptanceReport report)
        {
            if (statusLabel != null)
                statusLabel.text = "REFERENCED UI FX MIGRATION  |  " + state +
                    "\nLoaded " + report.loadedPlayers + "/16   Advanced " + report.advancedPlayers + "/16";
        }
    }
}
