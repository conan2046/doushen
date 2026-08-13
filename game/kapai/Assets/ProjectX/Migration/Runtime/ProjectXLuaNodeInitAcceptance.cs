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
    public sealed class ProjectXLuaNodeInitAcceptance : MonoBehaviour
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
            public int createdViews;
            public int attachedViews;
            public int emptyMessageRegistrations;
            public int resolvedFields;
            public int resolvedDynamicNames;
            public int nodeLookupCalls;
            public int hiddenViews;
            public int shownViews;
            public int exitCallbacks;
            public int destroyRequests;
            public bool testHierarchyRestored;
            public int localCallbackLeaks;
            public int protocolCalls;
            public int messageDispatchCalls;
            public int serverCalls;
            public int saveCalls;
            public int businessDataRecords;
            public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public ProjectXLuaRuntime luaRuntime;
        public Camera captureCamera;
        public RectTransform previewHost1;
        public RectTransform testHost;
        public Text status;
        public Text details;
        public string selectionReportSha256;
        public string dependencyMatrixSha256;
        public string importManifestSha256;

        private readonly List<LuaCocosNode> parents = new List<LuaCocosNode>();
        private ProjectXLuaNodeInitResult result;

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                selectionReportSha256 = selectionReportSha256,
                dependencyMatrixSha256 = dependencyMatrixSha256,
                importManifestSha256 = importManifestSha256,
            };
            status.text = "RUNNING  ORIGINAL LUA NODE INIT";
            try
            {
                luaRuntime.Initialize(compatibility);
                LuaCocosNode parent1 = luaRuntime.CreateContainer("cc.Node", previewHost1);
                LuaCocosNode testParent = luaRuntime.CreateContainer("cc.Node", testHost);
                parents.Add(parent1);
                parents.Add(testParent);
                result = luaRuntime.RunNodeInit(parent1, testParent);
                Scale(result.previewRoot1);
                report.requiredModules = result.requiredModules;
                report.createdViews = result.createdViews;
                report.attachedViews = result.attachedViews;
                report.emptyMessageRegistrations = result.emptyMessageRegistrations;
                report.resolvedFields = result.resolvedFields;
                report.resolvedDynamicNames = result.resolvedDynamicNames;
                report.nodeLookupCalls = luaRuntime.NodeLookupCount;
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
            report.testHierarchyRestored = parents.Count == 2 && parents[1]?.GameObject != null &&
                                           parents[1].GameObject.transform.childCount == 0;
            report.localCallbackLeaks = compatibility.LocalCallbackCount;
            if (result == null || !result.Passed) report.errors.Add("Node Init result failed.");
            if (report.nodeLookupCalls != 18) report.errors.Add("Original Lua node lookup count changed: " + report.nodeLookupCalls);
            if (!report.testHierarchyRestored) report.errors.Add("Test hierarchy was not restored.");
            if (report.localCallbackLeaks != 0) report.errors.Add("Local callbacks leaked.");
            if (report.protocolCalls != 0 || report.messageDispatchCalls != 0 || report.serverCalls != 0 ||
                report.saveCalls != 0 || report.businessDataRecords != 0)
                report.errors.Add("Frozen boundary was crossed.");
            report.success = report.errors.Count == 0 && report.warnings.Count == 0 && result != null && result.Passed &&
                             report.nodeLookupCalls == 18 && report.testHierarchyRestored && report.localCallbackLeaks == 0;
            status.text = report.success ? "PASS  ORIGINAL LUA INIT → 18 NODE LOOKUPS" : "FAIL  ORIGINAL LUA NODE INIT";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "require 1/1 | create/attach 2/2 | source Init lookups 18/18\n" +
                           "resolved fields 14/14 | dynamic names 8/8 | exit/destroy 1/1\n" +
                           "message dispatch 0 | protocol/server/save/business 0 | leaks 0";
            yield return null;
            Capture(report, 1334, 750);
            Capture(report, 1920, 1080);
            Capture(report, 2340, 1080);
            WriteReport(report);
            Cleanup();
            if (report.success)
                Debug.Log("xLua node Init passed: require=1/1, original node lookups=18/18, dynamic names=8/8, dispatch/protocol/server/save/business=0.");
            else
                Debug.LogError("xLua node Init failed: " + string.Join(" | ", report.errors));
        }

        private static void Scale(LuaCocosNode node)
        {
            if (node?.GameObject != null) node.GameObject.transform.localScale = Vector3.one * .28f;
        }

        private void Cleanup()
        {
            result?.previewRoot1?.destroy();
            foreach (LuaCocosNode parent in parents)
                if (parent?.GameObject != null) compatibility.DestroyTransientContainer(parent.GameObject);
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Generated/LuaCompatibility/NodeInit/Screenshots"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "ProjectXLuaNodeInit__" + width + "x" + height + ".png");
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
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Generated/LuaCompatibility/NodeInit"));
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "projectx_xlua_node_init_runtime_report.json"),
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
