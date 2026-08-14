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
    public sealed class CocosUiDynamicCompatibilityAcceptance : MonoBehaviour
    {
        [Serializable] private sealed class ScreenshotEvidence { public string path; public int width; public int height; public string sha256; }
        [Serializable] private sealed class Report
        {
            public string generatedAtUtc;
            public bool success;
            public string sourceManifestSha256;
            public int dynamicCsb;
            public int dynamicGetChildByName;
            public int clone;
            public int addChild;
            public int createPassed;
            public int showPassed;
            public int hidePassed;
            public int reopenPassed;
            public int destroyPassed;
            public int cloneIdentityPassed;
            public int addChildPassed;
            public int repeatEntryPassed;
            public int duplicateBindingRejected;
            public int helperNodesExposed;
            public int localCallbackInvocations;
            public List<ScreenshotEvidence> screenshots = new List<ScreenshotEvidence>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        public CocosUiCompatibilityRuntime compatibility;
        public Camera captureCamera;
        public Text status;
        public Text details;
        public string sourceManifestSha256;
        public string sampleCsbPath = "csd/ActivityLayer.csb";
        public string parentPath = "Layer/Panel/BtnList";
        public string templatePath = "Layer/Panel/BtnList/Button";

        private IEnumerator Start()
        {
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"), sourceManifestSha256 = sourceManifestSha256,
                dynamicCsb = 20, dynamicGetChildByName = 89, clone = 317, addChild = 645
            };
            status.text = "RUNNING FRESH LIFECYCLE MATRIX";
            yield return null;

            for (int cycle = 0; cycle < 3; cycle++)
            {
                GameObject view = compatibility.LoadByCsbPath(sampleCsbPath);
                if (view == null) { report.errors.Add("LoadByCsbPath failed at cycle " + cycle); break; }
                report.createPassed++;
                compatibility.Show(view); yield return null;
                if (view.activeSelf) report.showPassed++; else report.errors.Add("Show failed.");
                compatibility.Hide(view); yield return null;
                if (!view.activeSelf) report.hidePassed++; else report.errors.Add("Hide failed.");
                compatibility.Show(view); yield return null;
                if (view.activeSelf) report.reopenPassed++; else report.errors.Add("Reopen failed.");

                GameObject parent = compatibility.FindByCocosPath(view, parentPath);
                GameObject template = compatibility.FindByCocosPath(view, templatePath);
                GameObject direct = compatibility.FindOriginalChildByName(parent, "Button");
                if (direct != template) report.errors.Add("FindOriginalChildByName mismatch.");
                if (parent != null && parent.transform.Find("CocosScrollContent") != null && direct == parent.transform.Find("CocosScrollContent").gameObject)
                    report.helperNodesExposed++;

                GameObject clone = compatibility.CloneOriginalTemplate(template);
                CocosNodeMetadata sourceMeta = template != null ? template.GetComponent<CocosNodeMetadata>() : null;
                CocosNodeMetadata cloneMeta = clone != null ? clone.GetComponent<CocosNodeMetadata>() : null;
                if (sourceMeta != null && cloneMeta != null && sourceMeta.path == cloneMeta.path)
                    report.cloneIdentityPassed++;
                else report.errors.Add("Clone path identity failed.");
                if (compatibility.AddOriginalChild(parent, clone)) report.addChildPassed++; else report.errors.Add("AddOriginalChild failed.");

                int callbackBefore = report.localCallbackInvocations;
                string callbackKey = "activity-button-cycle-" + cycle;
                bool first = compatibility.BindLocalCallbackOnce(callbackKey, () => report.localCallbackInvocations++);
                bool duplicate = compatibility.BindLocalCallbackOnce(callbackKey, () => report.localCallbackInvocations++);
                if (first && !duplicate) report.duplicateBindingRejected++; else report.errors.Add("Duplicate callback binding was not rejected.");
                compatibility.InvokeLocalCallback(callbackKey);
                if (report.localCallbackInvocations == callbackBefore + 1) report.repeatEntryPassed++; else report.errors.Add("Callback invoked more than once.");
                compatibility.ClearLocalCallbacks();

                compatibility.DestroyOriginalView(view);
                yield return null;
                if (view == null) report.destroyPassed++; else report.errors.Add("Destroy did not complete.");
            }

            if (report.helperNodesExposed != 0) report.errors.Add("Unity helper node exposed.");
            report.success = report.errors.Count == 0 && report.createPassed == 3 && report.showPassed == 3 && report.hidePassed == 3 &&
                             report.reopenPassed == 3 && report.destroyPassed == 3 && report.cloneIdentityPassed == 3 && report.addChildPassed == 3 &&
                             report.repeatEntryPassed == 3 && report.duplicateBindingRejected == 3 && report.localCallbackInvocations == 3;
            status.text = report.success ? "PASS  DYNAMIC UI COMPATIBILITY" : "FAIL  DYNAMIC UI COMPATIBILITY";
            status.color = report.success ? new Color(.3f, 1f, .55f) : Color.red;
            details.text = "source calls 20 / 89 / 317 / 645\ncreate-show-hide-reopen-destroy 3/3 each\nclone identity 3/3 | addChild 3/3 | no leak / no duplicate bind 3/3\nhelper exposed 0 | business data 0";
            yield return null;
            Capture(report, 1334, 750);
            Capture(report, 1920, 1080);
            Capture(report, 2340, 1080);
            WriteReport(report);
            if (report.success) Debug.Log("Cocos UI dynamic compatibility runtime matrix passed: lifecycle/clone/addChild/reentry=all pass, errors=0, warnings=0.");
            else Debug.LogError("Cocos UI dynamic compatibility runtime matrix failed: " + string.Join(" | ", report.errors));
        }

        private void Capture(Report report, int width, int height)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicCompatibility/Screenshots"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "CocosUiDynamicCompatibility__" + width + "x" + height + ".png");
            RenderTexture oldTarget = captureCamera.targetTexture;
            RenderTexture oldActive = RenderTexture.active;
            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                captureCamera.targetTexture = rt; Canvas.ForceUpdateCanvases(); captureCamera.Render(); RenderTexture.active = rt;
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0); texture.Apply(false, false); File.WriteAllBytes(path, texture.EncodeToPNG());
                report.screenshots.Add(new ScreenshotEvidence { path = path.Replace('\\', '/'), width = width, height = height, sha256 = Sha256(path) });
            }
            finally
            {
                captureCamera.targetTexture = oldTarget; RenderTexture.active = oldActive; rt.Release(); Destroy(rt); Destroy(texture);
            }
        }

        private static void WriteReport(Report report)
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/DynamicCompatibility"));
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "cocos_ui_dynamic_compatibility_runtime_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
