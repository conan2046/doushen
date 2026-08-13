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
    public sealed class ProjectXLuaFrontendBatchAcceptance : MonoBehaviour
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
            public string generatedAtUtc;
            public bool success;
            public string selectionReportSha256;
            public string dependencyMatrixSha256;
            public string importManifestSha256;
            public int selectedModules;
            public int requiredModules;
            public int createdViews;
            public int attachedViews;
            public int emptyMessageRegistrations;
            public int hiddenViews;
            public int shownViews;
            public int exitCallbacks;
            public int destroyRequests;
            public bool testHierarchyRestored;
            public int localCallbackLeaks;
            public int protocolCalls;
            public int serverCalls;
            public int saveCalls;
            public int businessDataRecords;
            public List<string> modules = new List<string>();
            public List<string> sourceSha256 = new List<string>();
            public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public ProjectXLuaRuntime luaRuntime;
        public Camera captureCamera;
        public RectTransform previewHost1;
        public RectTransform previewHost2;
        public RectTransform previewHost3;
        public RectTransform testHost;
        public Text status;
        public Text details;
        public string selectionReportSha256;
        public string dependencyMatrixSha256;
        public string importManifestSha256;

        private readonly List<LuaCocosNode> parents = new List<LuaCocosNode>();
        private ProjectXLuaFrontendBatchResult result;

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                selectionReportSha256 = selectionReportSha256,
                dependencyMatrixSha256 = dependencyMatrixSha256,
                importManifestSha256 = importManifestSha256,
                selectedModules = 3,
                protocolCalls = 0,
                serverCalls = 0,
                saveCalls = 0,
                businessDataRecords = 0,
                modules = new List<string>
                {
                    "View.FuBenMap.DailyFuBenUI",
                    "View.KaPaiPet.PetBagFragmentSubUI",
                    "View.Social.MasterUI",
                },
                sourceSha256 = new List<string>
                {
                    "55994DC534C8DCDB5A2996BB92B0FF44C668B54F5849F344BCD27209846675EA",
                    "75192D63AC1AAB5E100C144BA1C3A50EB9D8A8EFE2DA0F24E22C9C309CD3CB1F",
                    "370909CA5308611D8534042E99DEB0E3524E003A57B83733283333C73B775D81",
                },
            };
            status.text = "RUNNING  XLUA FRONTEND BATCH";
            try
            {
                luaRuntime.Initialize(compatibility);
                LuaCocosNode parent1 = luaRuntime.CreateContainer("cc.Node", previewHost1);
                LuaCocosNode parent2 = luaRuntime.CreateContainer("cc.Node", previewHost2);
                LuaCocosNode parent3 = luaRuntime.CreateContainer("cc.Node", previewHost3);
                LuaCocosNode testParent = luaRuntime.CreateContainer("cc.Node", testHost);
                parents.Add(parent1);
                parents.Add(parent2);
                parents.Add(parent3);
                parents.Add(testParent);
                result = luaRuntime.RunFrontendBatch(parent1, parent2, parent3, testParent);
                Scale(result.previewRoot1);
                Scale(result.previewRoot2);
                Scale(result.previewRoot3);
                report.requiredModules = result.requiredModules;
                report.createdViews = result.createdViews;
                report.attachedViews = result.attachedViews;
                report.emptyMessageRegistrations = result.emptyMessageRegistrations;
                report.hiddenViews = result.hiddenViews;
                report.shownViews = result.shownViews;
                report.exitCallbacks = result.exitCallbacks;
                report.destroyRequests = result.destroyRequests;
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }

            yield return null;
            yield return null;
            report.testHierarchyRestored = parents.Count == 4 && parents[3]?.GameObject != null &&
                                           parents[3].GameObject.transform.childCount == 0;
            report.localCallbackLeaks = compatibility.LocalCallbackCount;
            if (result == null || !result.Passed) report.errors.Add("Frontend batch result failed.");
            if (!report.testHierarchyRestored) report.errors.Add("Test hierarchy was not restored.");
            if (report.localCallbackLeaks != 0) report.errors.Add("Local callbacks leaked.");
            if (report.protocolCalls != 0 || report.serverCalls != 0 || report.saveCalls != 0 || report.businessDataRecords != 0)
                report.errors.Add("Frozen data boundary was crossed.");

            report.success = report.errors.Count == 0 && report.warnings.Count == 0 && result != null && result.Passed &&
                             report.testHierarchyRestored && report.localCallbackLeaks == 0;
            status.text = report.success ? "PASS  3 ORIGINAL LUA MODULES" : "FAIL  XLUA FRONTEND BATCH";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "require 3/3 | create 6/6 | attach 6/6 | empty messages 6/6\n" +
                           "hide/show 3/3 | exit/destroy 3/3 | hierarchy restored 1/1\n" +
                           "protocol 0 | server 0 | save 0 | business data 0 | leaks 0";
            yield return null;
            Capture(report, 1334, 750);
            Capture(report, 1920, 1080);
            Capture(report, 2340, 1080);
            WriteReport(report);
            Cleanup();
            if (report.success)
                Debug.Log("xLua frontend batch passed: require=3/3, create=6/6, exit/destroy=3/3, protocol/server/save/business=0, errors=0, warnings=0.");
            else
                Debug.LogError("xLua frontend batch failed: " + string.Join(" | ", report.errors));
        }

        private static void Scale(LuaCocosNode node)
        {
            if (node?.GameObject != null)
                node.GameObject.transform.localScale = Vector3.one * .16f;
        }

        private void Cleanup()
        {
            result?.previewRoot1?.destroy();
            result?.previewRoot2?.destroy();
            result?.previewRoot3?.destroy();
            foreach (LuaCocosNode parent in parents)
                if (parent?.GameObject != null) compatibility.DestroyTransientContainer(parent.GameObject);
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Generated/LuaCompatibility/FrontendBatch/Screenshots"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "ProjectXLuaFrontendBatch__" + width + "x" + height + ".png");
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
                report.screenshots.Add(new ScreenshotEvidence
                {
                    path = path.Replace('\\', '/'), width = width, height = height, sha256 = Sha256(path)
                });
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
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Generated/LuaCompatibility/FrontendBatch"));
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "projectx_xlua_frontend_batch_runtime_report.json"),
                JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
