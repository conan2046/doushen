using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable] internal sealed class ProjectXBotRegistry
    {
        public string schema_version;
        public string default_mode;
        public string execution;
        public int step_timeout_seconds;
        public ProjectXBotModule[] modules;
    }

    [Serializable] internal sealed class ProjectXBotModule
    {
        public string id;
        public string scenario_resource;
        public string[] phases;
        public bool safe;
        public bool destructive;
        public string[] phase_a_actions;
        public string[] phase_b_actions;
        public string[] required_actions;
        public string state_scope;
        public string actual_ui_claim;
    }

    public sealed class ProjectXStandaloneAcceptanceBot : MonoBehaviour
    {
        public CocosUiCompatibilityRuntime compatibility;
        public ProjectXLuaRuntime luaRuntime;
        public Transform actionRoot;
        public Text status;
        public Text details;

        private IEnumerator Start()
        {
            string moduleId = ArgumentValue("--projectx-bot-module=");
            string phase = ArgumentValue("--projectx-bot-phase=");
            string mode = ArgumentValue("--projectx-bot-mode=") ?? "safe";
            string directory = ArgumentValue("--projectx-bot-dir=");
            if (string.IsNullOrWhiteSpace(moduleId) && string.IsNullOrWhiteSpace(phase) && string.IsNullOrWhiteSpace(directory))
                yield break;
            ProjectXStandaloneAcceptanceBotBridge bridge = null;
            bool passed = false;
            try
            {
                if (string.IsNullOrWhiteSpace(moduleId) || (phase != "A" && phase != "B") ||
                    mode != "safe" || string.IsNullOrWhiteSpace(directory))
                    throw new ArgumentException("Bot requires module, phase A|B, safe mode and absolute output directory.");
                string registryPath = Path.Combine(Application.streamingAssetsPath, "ProjectX", "AcceptanceBot", "registry.json");
                if (!File.Exists(registryPath)) throw new FileNotFoundException("Bot registry missing.", registryPath);
                ProjectXBotRegistry registry = JsonUtility.FromJson<ProjectXBotRegistry>(File.ReadAllText(registryPath, Encoding.UTF8));
                if (registry == null || registry.schema_version != "projectx-standalone-acceptance-bot-registry-v1" ||
                    registry.default_mode != "safe" || registry.execution != "serial")
                    throw new InvalidDataException("Bot registry identity is invalid.");
                ProjectXBotModule[] matches = (registry.modules ?? Array.Empty<ProjectXBotModule>()).Where(value => value.id == moduleId).ToArray();
                if (matches.Length != 1) throw new InvalidDataException("Bot module must resolve exactly once: " + moduleId);
                ProjectXBotModule module = matches[0];
                if (!module.safe || module.destructive ||
                    (module.actual_ui_claim != "harness_only_login_ui_not_opened" && module.actual_ui_claim != "acceptance_harness_pet_equipment_panel_opened") ||
                    !(module.phases ?? Array.Empty<string>()).Contains(phase))
                    throw new InvalidDataException("Bot module is not eligible for requested safe phase.");
                string[] expected = phase == "A" ? module.phase_a_actions : module.phase_b_actions;
                bridge = new ProjectXStandaloneAcceptanceBotBridge(directory, actionRoot, status, details, moduleId, phase,
                    mode, ProjectXStandaloneDataService.Sha256(registryPath), expected);
                status.text = "RUNNING BOT " + moduleId + " PHASE " + phase;
                luaRuntime.Initialize(compatibility);
                passed = luaRuntime.RunStandaloneAcceptanceBot(moduleId, phase, bridge);
            }
            catch (Exception exception)
            {
                Debug.LogError(exception);
                bridge?.AddHostError(exception);
            }
            finally
            {
                luaRuntime?.Shutdown();
                bridge?.Complete(passed);
            }

            passed = bridge != null && bridge.Report.success;
            status.text = passed ? "PASS STANDALONE ACCEPTANCE BOT" : "FAIL STANDALONE ACCEPTANCE BOT";
            status.color = passed ? new Color(.25f, 1f, .55f) : Color.red;
            if (phase == "B" && bridge != null)
            {
                details.text = passed
                    ? "real EventSystem actions " + bridge.Report.eventSystemActionCount + "/" + bridge.Report.expectedActionCount +
                      " | restart SHA exact | fixture restored | residual 0\n" + bridge.Report.actualUiClaim
                    : "Bot phase B failed; inspect phase report and Player log";
                yield return null;
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(bridge.ScreenshotPath);
                yield return null;
                yield return null;
            }
            Debug.Log("Standalone Acceptance Bot phase " + phase + ": " + (passed ? "PASS" : "FAIL"));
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
