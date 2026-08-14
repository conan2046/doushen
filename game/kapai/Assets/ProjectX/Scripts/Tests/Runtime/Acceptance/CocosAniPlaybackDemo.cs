using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosAniPlaybackDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class PlaybackAcceptanceReport
        {
            public string generatedAtUtc;
            public string[] sampleResources;
            public int loadedSamples;
            public int completionCallbacks;
            public int frameCallbacks;
            public int onceStoppedAtLastFrame;
            public bool stopHeldFrame;
            public bool replayCompleted;
            public bool loopAdvanced;
            public bool actionSwitchPassed;
            public int layeredLoaded;
            public int layeredSynchronizedTicks;
            public bool layeredCompleted;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [SerializeField] private List<CocosAniPlayer> samplePlayers = new List<CocosAniPlayer>();
        [SerializeField] private CocosAniPlayer actionSwitchPlayer;
        [SerializeField] private CocosLayeredAniEffect layeredEffect;
        [SerializeField] private Text statusLabel;

        private PlaybackAcceptanceReport report;
        private int completionCount;
        private int frameCallbackCount;

        public PlaybackAcceptanceReport Report => report;

        public void Configure(List<CocosAniPlayer> samples, CocosAniPlayer actionSwitch,
            CocosLayeredAniEffect layered, Text status)
        {
            samplePlayers = samples;
            actionSwitchPlayer = actionSwitch;
            layeredEffect = layered;
            statusLabel = status;
        }

        private IEnumerator Start()
        {
            report = new PlaybackAcceptanceReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                sampleResources = samplePlayers.ConvertAll(player => player.ResourcePath).ToArray()
            };
            RefreshStatus("RUNNING: once + callbacks");

            for (int i = 0; i < samplePlayers.Count; i++)
            {
                CocosAniPlayer player = samplePlayers[i];
                if (player != null && player.IsLoaded) report.loadedSamples++;
                int callbackFrame = Mathf.Max(1, player.CurrentActionFrameCount / 2);
                player.SetFrameCallback(callbackFrame, OnFrameReached);
                player.PlayOnce(0, OnSampleCompleted);
            }

            yield return WaitUntilStopped(samplePlayers, 10f);
            report.completionCallbacks = completionCount;
            report.frameCallbacks = frameCallbackCount;
            foreach (CocosAniPlayer player in samplePlayers)
            {
                if (!player.IsPlaying && player.CurrentActionFrame == player.CurrentActionFrameCount - 1)
                    report.onceStoppedAtLastFrame++;
                player.SetFrameCallback(-1, null);
            }

            CocosAniPlayer modePlayer = samplePlayers[0];
            int loopStart = modePlayer.CurrentActionFrame;
            modePlayer.PlayLoop(0);
            yield return new WaitForSecondsRealtime(Mathf.Max(0.5f, modePlayer.CurrentFrameDuration * 3f));
            report.loopAdvanced = modePlayer.IsPlaying && modePlayer.CurrentActionFrame != loopStart;
            modePlayer.StopPlayback();
            int stoppedFrame = modePlayer.CurrentActionFrame;
            yield return new WaitForSecondsRealtime(modePlayer.CurrentFrameDuration * 2f);
            report.stopHeldFrame = !modePlayer.IsPlaying && modePlayer.CurrentActionFrame == stoppedFrame;
            modePlayer.PlayOnce(0, ignored => report.replayCompleted = true);
            yield return WaitUntilStopped(new List<CocosAniPlayer> { modePlayer }, 5f);

            if (actionSwitchPlayer != null && actionSwitchPlayer.IsLoaded && actionSwitchPlayer.ActionCount > 1)
            {
                actionSwitchPlayer.SetAction(1, true);
                report.actionSwitchPassed = actionSwitchPlayer.ActionIndex == 1 && actionSwitchPlayer.CurrentActionFrame == 0;
            }

            RefreshStatus("RUNNING: synchronized layers");
            report.layeredLoaded = layeredEffect != null && layeredEffect.IsLoaded ? layeredEffect.LayerCount : 0;
            bool layeredCallback = false;
            if (layeredEffect != null)
                layeredEffect.PlayOnce(ignored => layeredCallback = true);
            float deadline = Time.unscaledTime + 8f;
            while (layeredEffect != null && layeredEffect.IsPlaying && Time.unscaledTime < deadline)
                yield return null;
            report.layeredSynchronizedTicks = layeredEffect == null ? 0 : layeredEffect.SynchronizedTickCount;
            report.layeredCompleted = layeredCallback && layeredEffect != null && !layeredEffect.IsPlaying;

            ValidateReport();
            WriteReport();
            RefreshStatus(report.errors.Count == 0 ? "PASS" : "FAIL");
            if (report.errors.Count == 0)
                Debug.Log("Cocos ANI playback Play Mode acceptance passed: callbacks=6/6, frameCallbacks=6/6, layers=" + report.layeredLoaded, this);
            else
                Debug.LogError("Cocos ANI playback Play Mode acceptance failed: " + string.Join(" | ", report.errors), this);
        }

        private static IEnumerator WaitUntilStopped(IReadOnlyList<CocosAniPlayer> players, float timeout)
        {
            float deadline = Time.unscaledTime + timeout;
            while (Time.unscaledTime < deadline)
            {
                bool playing = false;
                for (int i = 0; i < players.Count; i++) playing |= players[i] != null && players[i].IsPlaying;
                if (!playing) yield break;
                yield return null;
            }
        }

        private void OnFrameReached(CocosAniPlayer player) => frameCallbackCount++;
        private void OnSampleCompleted(CocosAniPlayer player) => completionCount++;

        private void ValidateReport()
        {
            if (samplePlayers.Count != 6) report.errors.Add("Expected six real Skill/UI samples.");
            if (report.loadedSamples != 6) report.errors.Add("Loaded samples were " + report.loadedSamples + "/6.");
            if (report.completionCallbacks != 6) report.errors.Add("Completion callbacks were " + report.completionCallbacks + "/6.");
            if (report.frameCallbacks != 6) report.errors.Add("Frame callbacks were " + report.frameCallbacks + "/6.");
            if (report.onceStoppedAtLastFrame != 6) report.errors.Add("Once-stop checks were " + report.onceStoppedAtLastFrame + "/6.");
            if (!report.loopAdvanced) report.errors.Add("Loop playback did not advance.");
            if (!report.stopHeldFrame) report.errors.Add("Stop did not hold the current frame.");
            if (!report.replayCompleted) report.errors.Add("Replay did not complete.");
            if (!report.actionSwitchPassed) report.errors.Add("Multi-action switch did not select action 1.");
            if (report.layeredLoaded != 2) report.errors.Add("Layered effect loaded " + report.layeredLoaded + "/2 layers.");
            if (report.layeredSynchronizedTicks < 9) report.errors.Add("Layered effect advanced only " + report.layeredSynchronizedTicks + " synchronized ticks.");
            if (!report.layeredCompleted) report.errors.Add("Layered completion callback did not fire.");
        }

        private void WriteReport()
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../../../Generated/CocosAni/Playback/cocos_ani_playback_acceptance_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
        }

        private void RefreshStatus(string state)
        {
            if (statusLabel != null)
                statusLabel.text = "SKILL / UI ANI PLAYBACK  |  " + state +
                    "\nCompletion " + completionCount + "/6   Frame " + frameCallbackCount + "/6";
        }
    }
}
