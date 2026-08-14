using System;
using System.Collections.Generic;
using System.IO;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiImportVerifier
    {
        private const string PrefabDir = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
        private static string ReportPath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/unity_prefab_verify_report.json"));

        private static string DefaultDumpDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Dumps"));

        public static void VerifyFirstBatchPrefabs()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            CocosUiSpriteResourceIndex resourceIndex = CocosUiSpriteResourceIndex.LoadDefault();
            VerifyReport report = new VerifyReport();

            string[] files = Directory.GetFiles(DefaultDumpDir, "ui_dump_*.json", SearchOption.TopDirectoryOnly);
            foreach (string dumpPath in files)
            {
                CocosUiDump dump = CocosUiDumpLoader.Load(dumpPath);
                if (dump == null || dump.root == null)
                    continue;

                string prefabPath = PrefabDir + "/" + SanitizePrefabName(dump.source) + ".prefab";
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                PrefabVerifyReport prefabReport = VerifyPrefab(dump, prefabPath, prefab, resourceIndex);
                report.prefabs.Add(prefabReport);
                report.prefabCount++;
                report.expectedImageSprites += prefabReport.expectedImageSprites;
                report.matchedImageSprites += prefabReport.matchedImageSprites;
                report.expectedButtonNormalSprites += prefabReport.expectedButtonNormalSprites;
                report.matchedButtonNormalSprites += prefabReport.matchedButtonNormalSprites;
                report.expectedButtonPressedSprites += prefabReport.expectedButtonPressedSprites;
                report.matchedButtonPressedSprites += prefabReport.matchedButtonPressedSprites;
                report.expectedButtonDisabledSprites += prefabReport.expectedButtonDisabledSprites;
                report.matchedButtonDisabledSprites += prefabReport.matchedButtonDisabledSprites;
                report.expectedScale9 += prefabReport.expectedScale9;
                report.matchedScale9 += prefabReport.matchedScale9;
                report.failures += prefabReport.failures.Count;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));

            string summary =
                "Cocos UI Import Verifier: prefabs=" + report.prefabCount +
                ", imageSprites=" + report.matchedImageSprites + "/" + report.expectedImageSprites +
                ", buttonNormal=" + report.matchedButtonNormalSprites + "/" + report.expectedButtonNormalSprites +
                ", buttonPressed=" + report.matchedButtonPressedSprites + "/" + report.expectedButtonPressedSprites +
                ", buttonDisabled=" + report.matchedButtonDisabledSprites + "/" + report.expectedButtonDisabledSprites +
                ", scale9=" + report.matchedScale9 + "/" + report.expectedScale9 +
                ", failures=" + report.failures;
            if (report.failures > 0)
                Debug.LogError(summary + ". Report: " + ReportPath);
            else
                Debug.Log(summary + ". Report: " + ReportPath);
        }

        private static PrefabVerifyReport VerifyPrefab(
            CocosUiDump dump,
            string prefabPath,
            GameObject prefab,
            CocosUiSpriteResourceIndex resourceIndex)
        {
            PrefabVerifyReport report = new PrefabVerifyReport
            {
                source = dump.source,
                prefabPath = prefabPath
            };

            if (prefab == null)
            {
                AddFailure(report, "Prefab not found: " + prefabPath);
                return report;
            }

            Dictionary<string, GameObject> nodesByPath = new Dictionary<string, GameObject>();
            foreach (CocosNodeMetadata metadata in prefab.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                if (!string.IsNullOrEmpty(metadata.path) && !nodesByPath.ContainsKey(metadata.path))
                    nodesByPath.Add(metadata.path, metadata.gameObject);
            }

            VerifyNode(dump.root, dump.source, nodesByPath, resourceIndex, report);
            return report;
        }

        private static void VerifyNode(
            CocosUiNode node,
            string source,
            Dictionary<string, GameObject> nodesByPath,
            CocosUiSpriteResourceIndex resourceIndex,
            PrefabVerifyReport report)
        {
            GameObject go;
            nodesByPath.TryGetValue(node.path ?? string.Empty, out go);

            if (node.className == "ccui.ImageView" || node.className == "ccui.LoadingBar")
                VerifyImageNode(node, source, go, resourceIndex, report);
            else if (node.className == "ccui.Button")
                VerifyButtonNode(node, go, resourceIndex, report);

            if (node.children != null)
            {
                foreach (CocosUiNode child in node.children)
                    VerifyNode(child, source, nodesByPath, resourceIndex, report);
            }
        }

        private static void VerifyImageNode(
            CocosUiNode node,
            string source,
            GameObject go,
            CocosUiSpriteResourceIndex resourceIndex,
            PrefabVerifyReport report)
        {
            CocosRendererResource renderer = node.resources != null ? node.resources.renderer : null;
            bool declaredScale9 = node.resources != null && node.resources.scale9Enabled && HasCapInsets(node.resources.capInsets);
            CocosUiStretchRule stretchRule = CocosUiStretchPolicy.LoadDefault().Find(source, node.path);
            bool policyScale9 = stretchRule != null && stretchRule.mode == "sliced" && HasCapInsets(stretchRule.capInsets);
            bool scale9 = declaredScale9 || policyScale9;
            CocosRect capInsets = policyScale9
                ? stretchRule.capInsets
                : node.resources != null ? node.resources.capInsets : default(CocosRect);
            string expectedAsset = scale9
                ? resourceIndex.FindAssetPath(renderer, capInsets)
                : resourceIndex.FindAssetPath(renderer);
            if (string.IsNullOrEmpty(expectedAsset))
                return;

            report.expectedImageSprites++;
            if (go == null)
            {
                AddFailure(report, "Missing prefab node: " + node.path);
                return;
            }

            Image image = go.GetComponent<Image>();
            if (image == null)
            {
                AddFailure(report, "Missing Image component: " + node.path);
                return;
            }

            string actualAsset = SpriteAssetPath(image.sprite);
            if (actualAsset == expectedAsset)
                report.matchedImageSprites++;
            else
                AddFailure(report, "Image sprite mismatch: " + node.path + " expected=" + expectedAsset + " actual=" + actualAsset);

            if (scale9)
                VerifyScale9(node.path, image, image != null ? image.sprite : null, resourceIndex.ExpectedBorder(renderer, capInsets), report);
            else if (stretchRule != null && stretchRule.mode == "tiled" && image.type != Image.Type.Tiled)
                AddFailure(report, "Tiled image mismatch: " + node.path + " actual=" + image.type);
        }

        private static void VerifyButtonNode(
            CocosUiNode node,
            GameObject go,
            CocosUiSpriteResourceIndex resourceIndex,
            PrefabVerifyReport report)
        {
            if (node.resources == null)
                return;

            CocosRendererResource normalRenderer = node.resources.normal ?? node.resources.renderer;
            bool normalScale9 = node.resources.scale9Enabled && HasCapInsets(node.resources.normalCapInsets);
            bool pressedScale9 = node.resources.scale9Enabled && HasCapInsets(node.resources.pressedCapInsets);
            bool disabledScale9 = node.resources.scale9Enabled && HasCapInsets(node.resources.disabledCapInsets);
            string normalAsset = normalScale9
                ? resourceIndex.FindAssetPath(normalRenderer, node.resources.normalCapInsets)
                : resourceIndex.FindAssetPath(normalRenderer);
            string pressedAsset = pressedScale9
                ? resourceIndex.FindAssetPath(node.resources.pressed, node.resources.pressedCapInsets)
                : resourceIndex.FindAssetPath(node.resources.pressed);
            string disabledAsset = disabledScale9
                ? resourceIndex.FindAssetPath(node.resources.disabled, node.resources.disabledCapInsets)
                : resourceIndex.FindAssetPath(node.resources.disabled);

            if (go == null)
            {
                AddFailure(report, "Missing button node: " + node.path);
                return;
            }

            Button button = go.GetComponent<Button>();
            Image image = go.GetComponent<Image>();
            if (button == null)
                AddFailure(report, "Missing Button component: " + node.path);
            if (image == null)
                AddFailure(report, "Missing Button Image component: " + node.path);

            if (!string.IsNullOrEmpty(normalAsset))
            {
                report.expectedButtonNormalSprites++;
                string actualNormal = image != null ? SpriteAssetPath(image.sprite) : string.Empty;
                if (actualNormal == normalAsset)
                    report.matchedButtonNormalSprites++;
                else
                    AddFailure(report, "Button normal sprite mismatch: " + node.path + " expected=" + normalAsset + " actual=" + actualNormal);
            }

            if (!string.IsNullOrEmpty(pressedAsset))
            {
                report.expectedButtonPressedSprites++;
                string actualPressed = button != null ? SpriteAssetPath(button.spriteState.pressedSprite) : string.Empty;
                if (actualPressed == pressedAsset)
                    report.matchedButtonPressedSprites++;
                else
                    AddFailure(report, "Button pressed sprite mismatch: " + node.path + " expected=" + pressedAsset + " actual=" + actualPressed);
            }

            if (!string.IsNullOrEmpty(disabledAsset))
            {
                report.expectedButtonDisabledSprites++;
                string actualDisabled = button != null ? SpriteAssetPath(button.spriteState.disabledSprite) : string.Empty;
                if (actualDisabled == disabledAsset)
                    report.matchedButtonDisabledSprites++;
                else
                    AddFailure(report, "Button disabled sprite mismatch: " + node.path + " expected=" + disabledAsset + " actual=" + actualDisabled);
            }

            if (normalScale9)
                VerifyScale9(node.path + " normal", image, image != null ? image.sprite : null, resourceIndex.ExpectedBorder(normalRenderer, node.resources.normalCapInsets), report);
            if (pressedScale9)
                VerifyScale9(node.path + " pressed", image, button != null ? button.spriteState.pressedSprite : null, resourceIndex.ExpectedBorder(node.resources.pressed, node.resources.pressedCapInsets), report);
            if (disabledScale9)
                VerifyScale9(node.path + " disabled", image, button != null ? button.spriteState.disabledSprite : null, resourceIndex.ExpectedBorder(node.resources.disabled, node.resources.disabledCapInsets), report);
        }

        private static void VerifyScale9(string label, Image image, Sprite sprite, Vector4 expectedBorder, PrefabVerifyReport report)
        {
            report.expectedScale9++;
            if (image != null &&
                image.type == Image.Type.Sliced &&
                sprite != null &&
                Approximately(sprite.border, expectedBorder) &&
                Mathf.Approximately(sprite.pixelsPerUnit, 100f))
                report.matchedScale9++;
            else
                AddFailure(report, "Scale9 mismatch: " + label +
                    " expectedBorder=" + FormatVector(expectedBorder) +
                    " actualBorder=" + FormatVector(sprite != null ? sprite.border : Vector4.zero) +
                    " expectedPPU=100 actualPPU=" + (sprite != null ? sprite.pixelsPerUnit.ToString() : "0"));
        }

        private static string SpriteAssetPath(Sprite sprite)
        {
            return sprite == null ? string.Empty : AssetDatabase.GetAssetPath(sprite).Replace("\\", "/");
        }

        private static bool HasCapInsets(CocosRect rect)
        {
            return rect.w > 0f && rect.h > 0f;
        }

        private static bool Approximately(Vector4 a, Vector4 b)
        {
            return Mathf.Approximately(a.x, b.x) &&
                   Mathf.Approximately(a.y, b.y) &&
                   Mathf.Approximately(a.z, b.z) &&
                   Mathf.Approximately(a.w, b.w);
        }

        private static string FormatVector(Vector4 value)
        {
            return "(" + value.x + "," + value.y + "," + value.z + "," + value.w + ")";
        }

        private static void AddFailure(PrefabVerifyReport report, string message)
        {
            if (report.failures.Count < 100)
                report.failures.Add(message);
        }

        private static string SanitizePrefabName(string source)
        {
            string value = string.IsNullOrEmpty(source) ? "CocosUi" : source;
            value = value.Replace(".csb", "");
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value.Replace("/", "_").Replace("\\", "_");
        }

        [Serializable]
        private sealed class VerifyReport
        {
            public int prefabCount;
            public int expectedImageSprites;
            public int matchedImageSprites;
            public int expectedButtonNormalSprites;
            public int matchedButtonNormalSprites;
            public int expectedButtonPressedSprites;
            public int matchedButtonPressedSprites;
            public int expectedButtonDisabledSprites;
            public int matchedButtonDisabledSprites;
            public int expectedScale9;
            public int matchedScale9;
            public int failures;
            public List<PrefabVerifyReport> prefabs = new List<PrefabVerifyReport>();
        }

        [Serializable]
        private sealed class PrefabVerifyReport
        {
            public string source;
            public string prefabPath;
            public int expectedImageSprites;
            public int matchedImageSprites;
            public int expectedButtonNormalSprites;
            public int matchedButtonNormalSprites;
            public int expectedButtonPressedSprites;
            public int matchedButtonPressedSprites;
            public int expectedButtonDisabledSprites;
            public int matchedButtonDisabledSprites;
            public int expectedScale9;
            public int matchedScale9;
            public List<string> failures = new List<string>();
        }
    }
}
