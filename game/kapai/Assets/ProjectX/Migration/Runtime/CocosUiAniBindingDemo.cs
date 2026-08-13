using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUiAniBindingDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class AcceptanceReport
        {
            public string generatedAtUtc;
            public int prefabBindingSets;
            public int configuredBindings;
            public int createdPlayers;
            public int loadedPlayers;
            public int loopingPlayers;
            public int onceCallbacks;
            public string screenshotPath;
            public string screenshotSha256;
            public long screenshotBytes;
            public List<string> resources = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [SerializeField] private List<CocosUiAniBindingSet> bindingSets = new List<CocosUiAniBindingSet>();
        [SerializeField] private Text statusLabel;

        public void Configure(List<CocosUiAniBindingSet> sets, Text status)
        {
            bindingSets = sets;
            statusLabel = status;
        }

        private IEnumerator Start()
        {
            AcceptanceReport report = new AcceptanceReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                prefabBindingSets = bindingSets.Count
            };
            for (int i = 0; i < bindingSets.Count; i++)
            {
                CocosUiAniBindingSet set = bindingSets[i];
                report.configuredBindings += set.EntryCount;
                foreach (CocosUiAniBindingEntry entry in set.Entries)
                    report.resources.Add(entry.resourcePath);
            }

            List<CocosAniPlayer> players = new List<CocosAniPlayer>();
            Add(players, bindingSets[0].PlayAt("world_map_role", new Vector2(0f, 0f)));
            Add(players, bindingSets[1].PlayAt("cur_map_role", new Vector2(250f, 250f)));
            Add(players, bindingSets[1].PlayAt("quest_available", new Vector2(330f, 210f)));
            Add(players, bindingSets[1].PlayAt("quest_incomplete", new Vector2(390f, 260f)));
            Add(players, bindingSets[1].PlayAt("quest_complete", new Vector2(460f, 220f)));
            Add(players, bindingSets[2].Play("monopoly_dice", ignored => report.onceCallbacks++));
            Add(players, bindingSets[3].PlayAt("main_exp_fly", new Vector2(500f, 180f),
                ignored => report.onceCallbacks++));
            report.createdPlayers = players.Count;
            RefreshStatus("RUNNING", report);

            yield return new WaitForSecondsRealtime(2.5f);
            for (int i = 0; i < players.Count; i++)
            {
                CocosAniPlayer player = players[i];
                if (player != null && player.IsLoaded) report.loadedPlayers++;
                if (player != null && player.IsLooping && player.IsPlaying) report.loopingPlayers++;
            }
            Validate(report);
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL", report);
            yield return null;
            CapturePlayModeEvidence(report);
            if (report.screenshotBytes <= 0)
                report.errors.Add("The 1920x1080 Play Mode evidence screenshot was not written.");
            WriteReport(report);
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL", report);
            if (report.errors.Count == 0)
                Debug.Log("CSB ANI binding Play Mode acceptance passed: bindings=7/7, prefabs=4/4, callbacks=2/2", this);
            else
                Debug.LogError("CSB ANI binding acceptance failed: " + string.Join(" | ", report.errors), this);
        }

        private static void Add(List<CocosAniPlayer> players, CocosAniPlayer player)
        {
            if (player != null) players.Add(player);
        }

        private static void Validate(AcceptanceReport report)
        {
            if (report.prefabBindingSets != 4) report.errors.Add("Prefab binding sets were " + report.prefabBindingSets + "/4.");
            if (report.configuredBindings != 7) report.errors.Add("Configured bindings were " + report.configuredBindings + "/7.");
            if (report.createdPlayers != 7) report.errors.Add("Created players were " + report.createdPlayers + "/7.");
            if (report.loadedPlayers != 7) report.errors.Add("Loaded players were " + report.loadedPlayers + "/7.");
            if (report.loopingPlayers != 5) report.errors.Add("Looping players were " + report.loopingPlayers + "/5.");
            if (report.onceCallbacks != 2) report.errors.Add("Once callbacks were " + report.onceCallbacks + "/2.");
        }

        private static void CapturePlayModeEvidence(AcceptanceReport report)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                report.errors.Add("Main Camera was not found for Play Mode capture.");
                return;
            }

            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "ProjectX/Migration/Evidence/CsbAniBindings/CsbAniBindings_PlayMode_1920x1080.png"));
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
                "../../../Generated/CocosAni/CsbBindings/csb_ani_binding_playmode_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
        }

        private void RefreshStatus(string state, AcceptanceReport report)
        {
            if (statusLabel != null)
                statusLabel.text = "CSB DYNAMIC ANI BINDINGS  |  " + state +
                    "\nPrefabs " + report.prefabBindingSets + "/4   Bindings " + report.configuredBindings + "/7";
        }
    }
}
