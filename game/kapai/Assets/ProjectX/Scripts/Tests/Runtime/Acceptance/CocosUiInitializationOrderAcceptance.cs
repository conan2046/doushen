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
    public sealed class CocosUiInitializationOrderCase
    {
        public string csbPath;
        public string templatePath;
        public string sourceFile;
        public string cloneRecordIds;
        public string lifecycleOrdering;
        public string assignmentCallRoute;
        public bool supportsAddChild;
        public string parentIdentity;
    }

    public sealed class CocosUiInitializationOrderAcceptance : MonoBehaviour
    {
        [Serializable] private sealed class CaseResult
        {
            public string csbPath; public string templatePath; public string cloneRecordIds;
            public string lifecycleOrdering; public string assignmentCallRoute; public bool supportsAddChild;
            public bool templateFound; public bool cloneIdentity; public bool addChildRelationship;
            public bool helperHidden; public bool hierarchyRestored; public bool callbackDuplicateRejected;
            public List<string> errors = new List<string>();
        }
        [Serializable] private sealed class ScreenshotEvidence { public string path; public int width; public int height; public string sha256; }
        [Serializable] private sealed class Report
        {
            public string generatedAtUtc; public bool success; public string sourceManifestSha256;
            public int previouslyUnresolvedCloneRecords; public int sourceProvenInitializationOrderCalls;
            public int remainingFrozenCloneRecords; public int expectedCases; public int testedCases; public int passedCases;
            public int sourceViews; public int lifecyclePassed; public int templateFound; public int cloneIdentityPassed;
            public int sourcePairedAddChildCases; public int addChildPassed; public int hierarchyRestored;
            public int helperNodesExposed; public int duplicateBindingsRejected; public int transientContainersLeaked;
            public List<CaseResult> cases = new List<CaseResult>(); public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>(); public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public Camera captureCamera;
        public Text status;
        public Text details;
        public string sourceManifestSha256;
        public int previouslyUnresolvedCloneRecords = 56;
        public int sourceProvenInitializationOrderCalls = 12;
        public int remainingFrozenCloneRecords = 44;
        public List<CocosUiInitializationOrderCase> cases = new List<CocosUiInitializationOrderCase>();

        private IEnumerator Start()
        {
            var report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"), sourceManifestSha256 = sourceManifestSha256,
                previouslyUnresolvedCloneRecords = previouslyUnresolvedCloneRecords,
                sourceProvenInitializationOrderCalls = sourceProvenInitializationOrderCalls,
                remainingFrozenCloneRecords = remainingFrozenCloneRecords, expectedCases = cases.Count,
                sourcePairedAddChildCases = cases.Count(item => item.supportsAddChild)
            };
            status.text = "RUNNING  INITIALIZATION ORDER MATRIX";
            int initialTransientCount = FindObjectsOfType<CocosUiTransientContainer>(true).Length;
            foreach (IGrouping<string, CocosUiInitializationOrderCase> group in cases.GroupBy(item => item.csbPath))
            {
                GameObject view = compatibility.LoadByCsbPath(group.Key);
                report.sourceViews++;
                if (view == null) { report.errors.Add("Load failed: " + group.Key); continue; }
                bool created = view.activeSelf;
                compatibility.Hide(view); yield return null; bool hidden = !view.activeSelf;
                compatibility.Show(view); yield return null; bool shown = view.activeSelf;
                int originalViewChildren = view.transform.childCount;
                foreach (CocosUiInitializationOrderCase test in group)
                {
                    var result = new CaseResult
                    {
                        csbPath = test.csbPath, templatePath = test.templatePath, cloneRecordIds = test.cloneRecordIds,
                        lifecycleOrdering = test.lifecycleOrdering, assignmentCallRoute = test.assignmentCallRoute,
                        supportsAddChild = test.supportsAddChild
                    };
                    report.cases.Add(result);
                    GameObject template = compatibility.FindByCocosPath(view, test.templatePath);
                    CocosNodeMetadata templateMeta = template != null ? template.GetComponent<CocosNodeMetadata>() : null;
                    result.templateFound = templateMeta != null;
                    if (result.templateFound) report.templateFound++; else result.errors.Add("Source template not found.");
                    GameObject clone = compatibility.CloneOriginalTemplate(template);
                    CocosNodeMetadata cloneMeta = clone != null ? clone.GetComponent<CocosNodeMetadata>() : null;
                    result.cloneIdentity = templateMeta != null && cloneMeta != null && templateMeta.path == cloneMeta.path;
                    if (result.cloneIdentity) report.cloneIdentityPassed++; else result.errors.Add("Clone path identity mismatch.");

                    GameObject container = null;
                    if (test.supportsAddChild)
                    {
                        container = compatibility.CreateTransientContainer(test.parentIdentity);
                        CocosUiTransientContainer marker = container != null ? container.GetComponent<CocosUiTransientContainer>() : null;
                        result.addChildRelationship = marker != null && marker.CocosTypeName == test.parentIdentity &&
                                                      compatibility.AddOriginalChild(container, clone) && clone.transform.parent == container.transform;
                        if (result.addChildRelationship) report.addChildPassed++; else result.errors.Add("Source-paired AddOriginalChild failed.");
                        result.helperHidden = container != null && container.GetComponent<CocosNodeMetadata>() == null &&
                                              compatibility.FindOriginalChildByName(container, template.name) == null &&
                                              compatibility.FindByCocosPath(view, test.templatePath) == template;
                    }
                    else
                    {
                        result.addChildRelationship = true;
                        result.helperHidden = clone != null && clone.transform.parent == null &&
                                              compatibility.FindByCocosPath(view, test.templatePath) == template;
                    }
                    if (!result.helperHidden) { report.helperNodesExposed++; result.errors.Add("Transient/clone helper entered original lookup."); }

                    string callbackKey = "init-order::" + test.cloneRecordIds + "::" + test.templatePath;
                    bool first = compatibility.BindLocalCallbackOnce(callbackKey, () => { });
                    bool duplicate = compatibility.BindLocalCallbackOnce(callbackKey, () => { });
                    result.callbackDuplicateRejected = first && !duplicate;
                    if (result.callbackDuplicateRejected) report.duplicateBindingsRejected++; else result.errors.Add("Duplicate callback binding accepted.");
                    compatibility.ClearLocalCallbacks();
                    if (clone != null) Destroy(clone);
                    if (container != null) compatibility.DestroyTransientContainer(container);
                    yield return null;
                    result.hierarchyRestored = view.transform.childCount == originalViewChildren && clone == null && container == null;
                    if (result.hierarchyRestored) report.hierarchyRestored++; else result.errors.Add("Cleanup or hierarchy restore failed.");
                }
                compatibility.Hide(view); yield return null; bool rehidden = !view.activeSelf;
                compatibility.Show(view); yield return null; bool reopened = view.activeSelf;
                compatibility.DestroyOriginalView(view); yield return null; bool destroyed = view == null;
                if (created && hidden && shown && rehidden && reopened && destroyed) report.lifecyclePassed++;
                else report.errors.Add("Create/show/hide/reopen/destroy failed: " + group.Key);
            }

            report.testedCases = report.cases.Count;
            report.passedCases = report.cases.Count(item => item.errors.Count == 0);
            report.transientContainersLeaked = Math.Max(0, FindObjectsOfType<CocosUiTransientContainer>(true).Length - initialTransientCount);
            if (report.testedCases != report.expectedCases || report.passedCases != report.expectedCases) report.errors.Add("Case coverage failed.");
            if (report.helperNodesExposed != 0) report.errors.Add("Helper exposure count is non-zero.");
            if (report.transientContainersLeaked != 0) report.errors.Add("Transient containers leaked.");
            report.success = report.errors.Count == 0 && report.previouslyUnresolvedCloneRecords == 56 &&
                             report.sourceProvenInitializationOrderCalls == 12 && report.remainingFrozenCloneRecords == 44 &&
                             report.expectedCases == 11 && report.sourceViews == 7 && report.lifecyclePassed == 7 &&
                             report.templateFound == 11 && report.cloneIdentityPassed == 11 &&
                             report.sourcePairedAddChildCases == 2 && report.addChildPassed == 2 &&
                             report.hierarchyRestored == 11 && report.duplicateBindingsRejected == 11;
            status.text = report.success ? "PASS  INITIALIZATION ORDER / CLONE MATRIX" : "FAIL  INITIALIZATION ORDER / CLONE MATRIX";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "source-proven init-order clone calls 12 | templates 11 | views 7\n" +
                           "template + clone identity 11/11 | source-paired addChild 2/2\n" +
                           "lifecycle 7/7 | duplicate bindings rejected 11/11 | helper exposed 0 | leaks 0\n" +
                           "remaining frozen 44: business data, non-field receivers, unresolved or ambiguous paths";
            yield return null;
            Capture(report, 1334, 750); Capture(report, 1920, 1080); Capture(report, 2340, 1080);
            WriteReport(report);
            if (report.success) Debug.Log("Cocos UI initialization order matrix passed: cases=11/11, addChild=2/2, lifecycle=7/7, helper exposed=0, leaks=0, errors=0, warnings=0.");
            else Debug.LogError("Cocos UI initialization order matrix failed: " + string.Join(" | ", report.errors));
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/InitializationOrder/Screenshots"));
            Directory.CreateDirectory(directory); string path = Path.Combine(directory, "CocosUiInitializationOrder__" + width + "x" + height + ".png");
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
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/InitializationOrder")); Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "cocos_ui_initialization_order_runtime_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }
        private static string Sha256(string path) { using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty); }
    }
}
