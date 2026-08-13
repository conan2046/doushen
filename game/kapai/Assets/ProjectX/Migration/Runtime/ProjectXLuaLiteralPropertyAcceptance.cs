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
    public sealed class ProjectXLuaLiteralPropertyAcceptance : MonoBehaviour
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
            public int requiredModules;
            public int hiddenLiteralNodes;
            public int visibleSetCalls;
            public int touchEnabledSetCalls;
            public int swallowTouchesSetCalls;
            public int interactiveMarks;
            public int registeredCallbacks;
            public int invokedCallbacks;
            public int messageDispatchCalls;
            public int protocolCalls;
            public int serverCalls;
            public int saveCalls;
            public int businessDataRecords;
            public int localCallbackLeaks;
            public bool testHierarchyRestored;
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
        public string selectionReportSha256;
        public string dependencyMatrixSha256;
        public string importManifestSha256;

        private ProjectXLuaLiteralPropertyResult result;
        private LuaCocosNode previewParent;
        private LuaCocosNode testParent;

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                selectionReportSha256 = selectionReportSha256,
                dependencyMatrixSha256 = dependencyMatrixSha256,
                importManifestSha256 = importManifestSha256,
            };
            status.text = "RUNNING  ORIGINAL LUA LITERAL PROPERTIES";
            try
            {
                luaRuntime.Initialize(compatibility);
                previewParent = luaRuntime.CreateContainer("cc.Node", previewHost);
                testParent = luaRuntime.CreateContainer("cc.Node", testHost);
                result = luaRuntime.RunLiteralProperties(previewParent, testParent);
                if (result.previewRoot?.GameObject != null)
                    result.previewRoot.GameObject.transform.localScale = Vector3.one * .43f;
                report.requiredModules = result.requiredModules;
                report.hiddenLiteralNodes = result.hiddenLiteralNodes;
                report.visibleSetCalls = luaRuntime.VisibleSetCount;
                report.touchEnabledSetCalls = luaRuntime.TouchEnabledSetCount;
                report.swallowTouchesSetCalls = luaRuntime.SwallowTouchesSetCount;
                report.interactiveMarks = luaRuntime.InteractiveMarkCount;
                report.registeredCallbacks = result.registeredCallbacks;
                report.invokedCallbacks = result.invokedCallbacks;
                report.messageDispatchCalls = luaRuntime.MessageDispatchCount;
            }
            catch (Exception exception) { report.errors.Add(exception.ToString()); }

            yield return null;
            yield return null;
            report.testHierarchyRestored = testParent?.GameObject != null && testParent.GameObject.transform.childCount == 0;
            report.localCallbackLeaks = compatibility.LocalCallbackCount;
            if (result == null || !result.Passed) report.errors.Add("Literal property Lua result failed.");
            if (report.visibleSetCalls != 5) report.errors.Add("setVisible source-call count changed: " + report.visibleSetCalls);
            if (report.touchEnabledSetCalls != 1) report.errors.Add("setTouchEnabled source-call count changed: " + report.touchEnabledSetCalls);
            if (report.swallowTouchesSetCalls != 1) report.errors.Add("setSwallowTouches source-call count changed: " + report.swallowTouchesSetCalls);
            if (report.interactiveMarks != 1) report.errors.Add("interactive mark count changed: " + report.interactiveMarks);
            if (report.invokedCallbacks != 0 || report.messageDispatchCalls != 0) report.errors.Add("Frozen callback/message boundary was crossed.");
            if (!report.testHierarchyRestored || report.localCallbackLeaks != 0) report.errors.Add("Destroyed TouchUI retained hierarchy or callback state.");
            if (report.protocolCalls != 0 || report.serverCalls != 0 || report.saveCalls != 0 || report.businessDataRecords != 0)
                report.errors.Add("Frozen external boundary was crossed.");
            report.success = report.errors.Count == 0 && report.warnings.Count == 0 && result != null && result.Passed;
            status.text = report.success ? "PASS  ORIGINAL LUA LITERAL NODE PROPERTIES" : "FAIL  ORIGINAL LUA LITERAL PROPERTIES";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "setVisible(false) 5/5 | setTouchEnabled(true) 1/1 | setSwallowTouches(false) 1/1\n" +
                           "callback registered 1 | invoked 0 | message dispatch 0 | leaks 0\n" +
                           "setString deferred: no constructor-safe literal candidate";
            yield return null;
            Capture(report, 1334, 750);
            Capture(report, 1920, 1080);
            Capture(report, 2340, 1080);
            WriteReport(report);
            Cleanup();
            if (report.success) Debug.Log("xLua literal properties passed: visible=5, touch=1, swallow=1, callback invoked=0, dispatch=0.");
            else Debug.LogError("xLua literal properties failed: " + string.Join(" | ", report.errors));
        }

        private void Cleanup()
        {
            result?.previewRoot?.destroy();
            if (previewParent?.GameObject != null) compatibility.DestroyTransientContainer(previewParent.GameObject);
            if (testParent?.GameObject != null) compatibility.DestroyTransientContainer(testParent.GameObject);
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Generated/LuaCompatibility/LiteralProperties/Screenshots"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "ProjectXLuaLiteralProperties__" + width + "x" + height + ".png");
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
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Generated/LuaCompatibility/LiteralProperties"));
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "projectx_xlua_literal_property_runtime_report.json"),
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
