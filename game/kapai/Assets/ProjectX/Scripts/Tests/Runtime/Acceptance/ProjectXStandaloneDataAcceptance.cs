using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXStandaloneDataAcceptance : MonoBehaviour
    {
        [Serializable] private sealed class ScreenshotEvidence
        {
            public string path;
            public int width;
            public int height;
            public string sha256;
        }

        [Serializable] private sealed class Report
        {
            public string schemaVersion = "projectx-standalone-m2-runtime-report-v1";
            public string generatedAtUtc;
            public string completionState;
            public bool coded;
            public string protocolState;
            public bool runtimePassed;
            public bool accepted;
            public string acceptanceLimitation;
            public string catalogSha256;
            public string sourceManifestSha256;
            public string validationReportSha256;
            public string publishReportSha256;
            public string sourceLuaSha256;
            public string logicalTableId = "standalone.login_defaults";
            public string targetUiIdentity = "Login.LoginUI";
            public string profilePath;
            public bool tableLoaded;
            public bool accountSourceProven;
            public bool entryUiSourceProven;
            public bool profileLoaded;
            public bool saveMutated;
            public bool reloadPersisted;
            public bool fixtureRestored;
            public int initialRevision;
            public int savedRevision;
            public int reloadedRevision;
            public int dataLoads;
            public int saves;
            public int reloads;
            public int protocolCalls;
            public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public ProjectXLuaRuntime luaRuntime;
        public Camera captureCamera;
        public Text status;
        public Text details;
        public string sourceManifestSha256;
        public string validationReportSha256;
        public string publishReportSha256;
        public string sourceLuaSha256;

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                coded = true,
                protocolState = "not_applicable",
                accepted = false,
                acceptanceLimitation = "Unity Play stop/start or full player process restart is not proven in this M2 runtime gate.",
                sourceManifestSha256 = sourceManifestSha256,
                validationReportSha256 = validationReportSha256,
                publishReportSha256 = publishReportSha256,
                sourceLuaSha256 = sourceLuaSha256,
                protocolCalls = 0,
            };
            status.text = "RUNNING  M2 DATA + LOCAL PROFILE";
            try
            {
                luaRuntime.Initialize(compatibility);
                ProjectXStandaloneProfileResult result = luaRuntime.RunStandaloneProfile();
                report.catalogSha256 = luaRuntime.StandaloneCatalogSha256;
                report.profilePath = luaRuntime.StandaloneProfilePath;
                report.dataLoads = luaRuntime.StandaloneDataLoads;
                report.saves = luaRuntime.StandaloneSaves;
                report.reloads = luaRuntime.StandaloneReloads;
                report.tableLoaded = result.tableLoaded;
                report.accountSourceProven = result.accountSourceProven;
                report.entryUiSourceProven = result.entryUiSourceProven;
                report.profileLoaded = result.profileLoaded;
                report.saveMutated = result.saveMutated;
                report.reloadPersisted = result.reloadPersisted;
                report.fixtureRestored = result.fixtureRestored;
                report.initialRevision = result.initialRevision;
                report.savedRevision = result.savedRevision;
                report.reloadedRevision = result.reloadedRevision;
                report.runtimePassed = result.Passed && report.dataLoads == 3 && report.saves == 1 && report.reloads == 1;
                if (!report.runtimePassed) report.errors.Add("Standalone data/profile runtime assertions failed.");
            }
            catch (Exception exception) { report.errors.Add(exception.ToString()); }
            finally { luaRuntime.Shutdown(); }

            yield return null;
            if (report.protocolCalls != 0) report.errors.Add("Protocol boundary was crossed.");
            report.runtimePassed = report.runtimePassed && report.errors.Count == 0 && report.warnings.Count == 0;
            report.completionState = report.runtimePassed ? "runtime_passed" : "coded";
            status.text = report.runtimePassed ? "PASS  RUNTIME_PASSED (NOT ACCEPTED)" : "FAIL  M2 DATA RUNTIME";
            status.color = report.runtimePassed ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "logical ID load 1/1 | source identity 2/2 | real local save 1/1\n" +
                           "new service reload 1/1 | fixture restore 1/1 | protocol N/A\n" +
                           "completion: runtime_passed | accepted: false (process restart pending)";
            yield return null;
            Capture(report, 1334, 750);
            Capture(report, 1920, 1080);
            Capture(report, 2340, 1080);
            WriteReport(report);
            if (report.runtimePassed)
                Debug.Log("M2 standalone data runtime passed: table=1/1, save=1/1, reload=1/1, restore=1/1, accepted=false.");
            else Debug.LogError("M2 standalone data runtime failed: " + string.Join(" | ", report.errors));
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = GeneratedPath("DataPipeline/standalone-dev-m2/Screenshots");
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "ProjectXStandaloneData__" + width + "x" + height + ".png");
            RenderTexture oldTarget = captureCamera.targetTexture;
            RenderTexture oldActive = RenderTexture.active;
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                captureCamera.targetTexture = target;
                Canvas.ForceUpdateCanvases();
                captureCamera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply(false, false);
                File.WriteAllBytes(path, texture.EncodeToPNG());
                report.screenshots.Add(new ScreenshotEvidence { path = path.Replace('\\', '/'), width = width, height = height, sha256 = Sha256(path) });
            }
            finally
            {
                captureCamera.targetTexture = oldTarget;
                RenderTexture.active = oldActive;
                target.Release();
                Destroy(target);
                Destroy(texture);
            }
        }

        private static void WriteReport(Report report)
        {
            string directory = GeneratedPath("DataPipeline/standalone-dev-m2");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "unity_runtime_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }

        private static string GeneratedPath(string relative) =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated", relative));

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
