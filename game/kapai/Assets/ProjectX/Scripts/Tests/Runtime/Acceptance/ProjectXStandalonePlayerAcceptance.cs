using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXStandalonePlayerAcceptance : MonoBehaviour
    {
        public CocosUiCompatibilityRuntime compatibility;
        public ProjectXLuaRuntime luaRuntime;
        public Text status;
        public Text details;

        private IEnumerator Start()
        {
            string phase = ArgumentValue("--projectx-acceptance-phase=");
            string directory = ArgumentValue("--projectx-acceptance-dir=");
            if (phase != "A" && phase != "B")
            {
                status.text = "PLAYER ACCEPTANCE ARGUMENT ERROR";
                Debug.LogError("Missing or invalid --projectx-acceptance-phase=A|B");
                yield break;
            }
            if (string.IsNullOrWhiteSpace(directory))
            {
                status.text = "PLAYER ACCEPTANCE DIRECTORY ERROR";
                Debug.LogError("Missing --projectx-acceptance-dir=<absolute path>");
                yield break;
            }

            bool passed = false;
            ProjectXStandalonePlayerAcceptanceBridge bridge = null;
            status.text = "RUNNING PLAYER PHASE " + phase;
            details.text = phase == "A"
                ? "snapshot original profile → real save → process exit"
                : "new process reload → identity assert → restore → residual zero";
            try
            {
                bridge = new ProjectXStandalonePlayerAcceptanceBridge(directory);
                luaRuntime.Initialize(compatibility);
                passed = luaRuntime.RunStandalonePlayerPhase(phase, bridge);
            }
            catch (Exception exception) { Debug.LogError(exception); }
            finally { luaRuntime.Shutdown(); }

            status.text = passed ? "PASS PLAYER PHASE " + phase : "FAIL PLAYER PHASE " + phase;
            status.color = passed ? new Color(.3f, 1f, .55f) : Color.red;
            if (phase == "B")
            {
                details.text = passed
                    ? "cross-process save exact match 1/1 | target identity Login.LoginUI 1/1\nfixture restore 1/1 | residual 0 | actual Login UI migration not claimed"
                    : "phase B failed; see runtime report and Player log";
                yield return null;
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(bridge.ScreenshotPath);
                yield return null;
                yield return null;
            }
            Debug.Log("Standalone Player acceptance phase " + phase + " completed: " + (passed ? "PASS" : "FAIL"));
            Application.Quit(passed ? 0 : 2);
        }

        private static string ArgumentValue(string prefix)
        {
            foreach (string argument in Environment.GetCommandLineArgs())
                if (argument.StartsWith(prefix, StringComparison.Ordinal)) return argument.Substring(prefix.Length);
            return null;
        }
    }
}
