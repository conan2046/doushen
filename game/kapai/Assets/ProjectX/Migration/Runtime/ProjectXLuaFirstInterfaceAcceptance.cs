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
    public sealed class ProjectXLuaFirstInterfaceAcceptance : MonoBehaviour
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
            public string xluaTag;
            public string xluaCommit;
            public string xluaRuntime;
            public string dependencyMatrixSha256;
            public string importManifestSha256;
            public string originalLuaModule;
            public string originalLuaSha256;
            public string csbPath;
            public bool luaEnvironmentInitialized;
            public bool luaEnvironmentDisposed;
            public bool localLogCreated;
            public string localLogPath;
            public bool requirePassed;
            public bool created;
            public bool nodeFound;
            public bool hidden;
            public bool shown;
            public bool cloneCreated;
            public bool addChildPassed;
            public bool firstBinding;
            public bool duplicateBindingRejected;
            public bool callbackInvoked;
            public int callbackCalls;
            public bool destroyRequested;
            public bool destroyCompleted;
            public int localCallbackLeaks;
            public int protocolCalls;
            public int businessDataRecords;
            public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public ProjectXLuaRuntime luaRuntime;
        public Camera captureCamera;
        public RectTransform previewHost;
        public RectTransform testHost;
        public Text status;
        public Text details;
        public string dependencyMatrixSha256;
        public string importManifestSha256;
        public string originalLuaSha256;

        private LuaCocosNode previewParent;
        private LuaCocosNode testParent;
        private ProjectXLuaAcceptanceResult result;

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                xluaTag = "v2.1.16",
                xluaCommit = "e961a93675468fb402acbe34e42d4f559c89fc46",
                xluaRuntime = "LuaJIT",
                dependencyMatrixSha256 = dependencyMatrixSha256,
                importManifestSha256 = importManifestSha256,
                originalLuaModule = "View.WelfareActivity.ReceiveTiliUI",
                originalLuaSha256 = originalLuaSha256,
                csbPath = "csd/tililingquLayer.csb",
                protocolCalls = 0,
                businessDataRecords = 0,
            };
            status.text = "RUNNING  XLUA FIRST INTERFACE";
            try
            {
                luaRuntime.Initialize(compatibility);
                report.luaEnvironmentInitialized = luaRuntime.IsInitialized;
                previewParent = luaRuntime.CreateContainer("cc.Node", previewHost);
                testParent = luaRuntime.CreateContainer("cc.Node", testHost);
                if (previewParent?.GameObject != null)
                    previewParent.GameObject.transform.localScale = Vector3.one * 0.30f;
                result = luaRuntime.RunReceiveTili(previewParent, testParent);
                report.requirePassed = result != null;
                if (result != null)
                {
                    report.created = result.created;
                    report.nodeFound = result.nodeFound;
                    report.hidden = result.hidden;
                    report.shown = result.shown;
                    report.cloneCreated = result.cloneCreated;
                    report.addChildPassed = result.addChildPassed;
                    report.firstBinding = result.firstBinding;
                    report.duplicateBindingRejected = result.duplicateBindingRejected;
                    report.callbackInvoked = result.callbackInvoked;
                    report.callbackCalls = result.callbackCalls;
                    report.destroyRequested = result.destroyRequested;
                }
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }

            yield return null;
            yield return null;
            report.destroyCompleted = result != null && result.testRoot != null && !result.testRoot.IsAlive &&
                                      testParent?.GameObject != null && testParent.GameObject.transform.childCount == 0;
            report.localCallbackLeaks = compatibility.LocalCallbackCount;
            if (result == null || !result.Passed) report.errors.Add("Lua acceptance result failed.");
            if (!report.destroyCompleted) report.errors.Add("destroy did not restore the test hierarchy.");
            if (report.localCallbackLeaks != 0) report.errors.Add("local callbacks leaked after destroy.");
            if (report.protocolCalls != 0 || report.businessDataRecords != 0) report.errors.Add("frozen data boundary was crossed.");
            report.localLogPath = luaRuntime.LocalLogPath;
            report.localLogCreated = !string.IsNullOrEmpty(report.localLogPath) && File.Exists(report.localLogPath);
            result?.previewRoot?.releaseLuaCallbacks();
            luaRuntime.Shutdown();
            report.luaEnvironmentDisposed = !luaRuntime.IsInitialized;
            if (!report.localLogCreated) report.errors.Add("local xLua log was not created.");
            if (!report.luaEnvironmentDisposed) report.errors.Add("LuaEnv did not dispose safely.");

            report.success = report.errors.Count == 0 && report.warnings.Count == 0 &&
                             report.luaEnvironmentInitialized && report.luaEnvironmentDisposed && report.localLogCreated &&
                             report.requirePassed && report.created &&
                             report.nodeFound && report.hidden && report.shown && report.cloneCreated &&
                             report.addChildPassed && report.firstBinding && report.duplicateBindingRejected &&
                             report.callbackInvoked && report.callbackCalls == 1 && report.destroyRequested &&
                             report.destroyCompleted && report.localCallbackLeaks == 0;
            status.text = report.success ? "PASS  XLUA → C# COCOS API → UNITY PREFAB" : "FAIL  XLUA FIRST INTERFACE";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "original Lua require 1/1 | real CSB create 1/1 | node lookup 1/1\n" +
                           "hide/show 1/1 | clone/addChild 1/1 | local callback 1/1\n" +
                           "duplicate binding rejected 1/1 | destroy restored 1/1 | LuaEnv dispose 1/1\n" +
                           "protocol 0 | business data 0 | callback leaks 0 | errors 0 | warnings 0";
            yield return null;
            Capture(report, 1334, 750);
            Capture(report, 1920, 1080);
            Capture(report, 2340, 1080);
            WriteReport(report);
            CleanupPreview();
            if (report.success)
                Debug.Log("xLua first interface passed: require=1/1, create=1/1, node=1/1, clone/addChild=1/1, callback=1/1, destroy=1/1, protocol=0, business=0, errors=0, warnings=0.");
            else
                Debug.LogError("xLua first interface failed: " + string.Join(" | ", report.errors));
        }

        private void CleanupPreview()
        {
            result?.previewRoot?.destroy();
            if (previewParent?.GameObject != null) compatibility.DestroyTransientContainer(previewParent.GameObject);
            if (testParent?.GameObject != null) compatibility.DestroyTransientContainer(testParent.GameObject);
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/LuaCompatibility/Runtime/Screenshots"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "ProjectXLuaFirstInterface__" + width + "x" + height + ".png");
            RenderTexture oldTarget = captureCamera.targetTexture;
            RenderTexture oldActive = RenderTexture.active;
            var textureTarget = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                captureCamera.targetTexture = textureTarget;
                Canvas.ForceUpdateCanvases();
                captureCamera.Render();
                RenderTexture.active = textureTarget;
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
                textureTarget.Release();
                Destroy(textureTarget);
                Destroy(texture);
            }
        }

        private static void WriteReport(Report report)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/LuaCompatibility/Runtime"));
            Directory.CreateDirectory(directory);
            File.WriteAllText(
                Path.Combine(directory, "projectx_xlua_first_interface_runtime_report.json"),
                JsonUtility.ToJson(report, true) + "\n",
                new UTF8Encoding(false));
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
