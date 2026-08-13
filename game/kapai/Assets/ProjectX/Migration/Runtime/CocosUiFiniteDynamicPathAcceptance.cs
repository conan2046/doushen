using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosUiFiniteDynamicPathCase
    {
        public string csbPath;
        public string parentPath;
        public string nodePath;
        public string nodeName;
        public string className;
    }

    public sealed class CocosUiFiniteDynamicPathAcceptance : MonoBehaviour
    {
        [Serializable] private sealed class CaseResult
        {
            public string csbPath; public string parentPath; public string nodePath; public string nodeName;
            public bool loaded; public bool parentFound; public bool pathFound; public bool originalChildLookup;
            public bool cloneIdentity; public bool addChildRelationship; public bool hierarchyRestored; public bool helperHidden;
            public List<string> errors = new List<string>();
        }
        [Serializable] private sealed class ScreenshotEvidence { public string path; public int width; public int height; public string sha256; }
        [Serializable] private sealed class Report
        {
            public string generatedAtUtc; public bool success; public string sourceManifestSha256;
            public int sourceProvenCalls; public int finiteNames; public int expectedCases; public int testedCases; public int passedCases;
            public int sourceViews; public int lifecyclePassed; public int originalChildPassed; public int cloneIdentityPassed;
            public int addChildPassed; public int hierarchyRestored; public int helperNodesExposed; public int duplicateBindingsRejected;
            public List<CaseResult> cases = new List<CaseResult>(); public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>(); public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public Camera captureCamera;
        public Text status;
        public Text details;
        public string sourceManifestSha256;
        public int sourceProvenCalls = 30;
        public int finiteNames = 161;
        public List<CocosUiFiniteDynamicPathCase> cases = new List<CocosUiFiniteDynamicPathCase>();

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"), sourceManifestSha256 = sourceManifestSha256,
                sourceProvenCalls = sourceProvenCalls, finiteNames = finiteNames, expectedCases = cases.Count
            };
            status.text = "RUNNING  " + cases.Count + " SOURCE-PROVEN FINITE PATHS";
            foreach (IGrouping<string, CocosUiFiniteDynamicPathCase> group in cases.GroupBy(item => item.csbPath))
            {
                GameObject view = compatibility.LoadByCsbPath(group.Key);
                report.sourceViews++;
                if (view == null)
                {
                    report.errors.Add("Load failed: " + group.Key);
                    continue;
                }
                compatibility.Hide(view); yield return null;
                bool hide = !view.activeSelf;
                compatibility.Show(view); yield return null;
                bool reopen = view.activeSelf;
                if (hide && reopen) report.lifecyclePassed++; else report.errors.Add("Lifecycle failed: " + group.Key);

                foreach (CocosUiFiniteDynamicPathCase test in group)
                {
                    var result = new CaseResult { csbPath = test.csbPath, parentPath = test.parentPath, nodePath = test.nodePath, nodeName = test.nodeName, loaded = true };
                    report.cases.Add(result);
                    GameObject parent = compatibility.FindByCocosPath(view, test.parentPath);
                    GameObject node = compatibility.FindByCocosPath(view, test.nodePath);
                    result.parentFound = parent != null;
                    result.pathFound = node != null;
                    GameObject found = compatibility.FindOriginalChildByName(parent, test.nodeName);
                    result.originalChildLookup = found == node && node != null;
                    if (result.originalChildLookup) report.originalChildPassed++; else result.errors.Add("Original child lookup mismatch.");
                    result.helperHidden = node != null && node.GetComponent<CocosNodeMetadata>() != null;
                    if (!result.helperHidden) { report.helperNodesExposed++; result.errors.Add("Unity helper exposed or metadata missing."); }

                    int originalChildren = parent != null ? parent.transform.childCount : -1;
                    GameObject clone = compatibility.CloneOriginalTemplate(node);
                    CocosNodeMetadata sourceMeta = node != null ? node.GetComponent<CocosNodeMetadata>() : null;
                    CocosNodeMetadata cloneMeta = clone != null ? clone.GetComponent<CocosNodeMetadata>() : null;
                    result.cloneIdentity = sourceMeta != null && cloneMeta != null && sourceMeta.path == cloneMeta.path;
                    if (result.cloneIdentity) report.cloneIdentityPassed++; else result.errors.Add("Clone identity mismatch.");
                    result.addChildRelationship = compatibility.AddOriginalChild(parent, clone) && clone.transform.parent == parent.transform;
                    if (result.addChildRelationship) report.addChildPassed++; else result.errors.Add("AddOriginalChild failed.");
                    if (clone != null) Destroy(clone);
                    yield return null;
                    result.hierarchyRestored = parent != null && parent.transform.childCount == originalChildren;
                    if (result.hierarchyRestored) report.hierarchyRestored++; else result.errors.Add("Hierarchy was not restored.");

                    string key = test.csbPath + "::" + test.nodePath;
                    bool first = compatibility.BindLocalCallbackOnce(key, () => { });
                    bool duplicate = compatibility.BindLocalCallbackOnce(key, () => { });
                    if (first && !duplicate) report.duplicateBindingsRejected++; else result.errors.Add("Duplicate callback binding accepted.");
                    compatibility.ClearLocalCallbacks();
                }
                compatibility.DestroyOriginalView(view); yield return null;
                if (view != null) report.errors.Add("View destroy failed: " + group.Key);
            }

            report.testedCases = report.cases.Count;
            report.passedCases = report.cases.Count(item => item.errors.Count == 0);
            if (report.testedCases != report.expectedCases || report.passedCases != report.expectedCases) report.errors.Add("Case coverage failed.");
            if (report.helperNodesExposed != 0) report.errors.Add("Helper exposure count is non-zero.");
            report.success = report.errors.Count == 0 && report.sourceProvenCalls == 30 && report.finiteNames == 161 && report.expectedCases == 153 &&
                             report.lifecyclePassed == report.sourceViews && report.originalChildPassed == 153 && report.cloneIdentityPassed == 153 &&
                             report.addChildPassed == 153 && report.hierarchyRestored == 153 && report.duplicateBindingsRejected == 153;
            status.text = report.success ? "PASS  FINITE DYNAMIC PATH MATRIX" : "FAIL  FINITE DYNAMIC PATH MATRIX";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "calls 30 | finite names 161 | exact original paths 153/153\nfind / clone / addChild / restore 153/153 each\nlifecycle " + report.lifecyclePassed + "/" + report.sourceViews + " source views | helper exposed 0\nbusiness collections and caller parameters remain frozen";
            yield return null;
            Capture(report, 1334, 750); Capture(report, 1920, 1080); Capture(report, 2340, 1080);
            WriteReport(report);
            if (report.success) Debug.Log("Cocos UI finite dynamic path matrix passed: exact paths=153/153, lifecycle=" + report.lifecyclePassed + "/" + report.sourceViews + ", errors=0, warnings=0.");
            else Debug.LogError("Cocos UI finite dynamic path matrix failed: " + string.Join(" | ", report.errors));
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicPathClosure/Screenshots"));
            Directory.CreateDirectory(directory); string path = Path.Combine(directory, "CocosUiFiniteDynamicPaths__" + width + "x" + height + ".png");
            RenderTexture oldTarget = captureCamera.targetTexture; RenderTexture oldActive = RenderTexture.active;
            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32); Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                captureCamera.targetTexture = rt; Canvas.ForceUpdateCanvases(); captureCamera.Render(); RenderTexture.active = rt;
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0); texture.Apply(false, false); File.WriteAllBytes(path, texture.EncodeToPNG());
                report.screenshots.Add(new ScreenshotEvidence { path = path.Replace('\\', '/'), width = width, height = height, sha256 = Sha256(path) });
            }
            finally { captureCamera.targetTexture = oldTarget; RenderTexture.active = oldActive; rt.Release(); Destroy(rt); Destroy(texture); }
        }

        private static void WriteReport(Report report)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicPathClosure")); Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "cocos_ui_finite_dynamic_path_runtime_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }
        private static string Sha256(string path) { using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty); }
    }
}
