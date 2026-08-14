using System;
using System.Collections.Generic;
using System.IO;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiAcceptanceRunner
    {
        private const string PrefabDir = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
        private const float Tolerance = 0.01f;
        private const int ReferenceWidth = 1334;
        private const int ReferenceHeight = 750;
        private static readonly HashSet<string> SourceAuthoredUpscalePaths = new HashSet<string>(StringComparer.Ordinal);

        private static readonly CaptureSize[] CaptureSizes =
        {
            new CaptureSize("reference", 1334, 750),
            new CaptureSize("hd", 1920, 1080),
            new CaptureSize("wide", 2340, 1080)
        };

        private static string DefaultDumpDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Dumps"));

        private static string OutputDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Acceptance"));

        [MenuItem("ProjectX/Cocos UI Importer V2/Run Automated Acceptance")]
        public static void RunFirstBatch()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            CocosUiImportVerifier.VerifyFirstBatchPrefabs();
            AcceptanceReport report = Run(DefaultDumpDir, PrefabDir, OutputDir);
            CaptureCommonPrefabs();
            string summary =
                "Cocos UI Acceptance: prefabs=" + report.prefabCount +
                ", nodes=" + report.matchedNodes + "/" + report.expectedNodes +
                ", assets=" + report.validAssets + "/" + report.checkedAssets +
                ", screenshots=" + report.screenshotCount +
                ", errors=" + report.errors +
                ", warnings=" + report.warnings +
                ", info=" + report.infos +
                ". Report: " + report.reportPath;

            if (report.errors > 0)
                Debug.LogError(summary);
            else if (report.warnings > 0)
                Debug.LogWarning(summary);
            else
                Debug.Log(summary);
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Build And Run Automated Acceptance")]
        public static void BuildAndRunFirstBatch()
        {
            CocosUiImportWindow.BuildFirstBatchPrefabs();
            CocosUiCommonPrefabBuilder.BuildCommonPrefabs();
            RunFirstBatch();
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Capture Common Prefabs")]
        public static void CaptureCommonPrefabs()
        {
            string outputDir = Path.Combine(OutputDir, "Screenshots", "Common");
            Directory.CreateDirectory(outputDir);
            string[] prefabPaths =
            {
                CocosUiCommonPrefabBuilder.FirstClassFramePath,
                CocosUiCommonPrefabBuilder.TopCurrencyBarPath
            };

            int count = 0;
            foreach (string prefabPath in prefabPaths)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                    continue;

                PrefabAcceptanceReport report = new PrefabAcceptanceReport
                {
                    source = prefabPath,
                    prefabPath = prefabPath
                };
                foreach (CaptureSize size in CaptureSizes)
                {
                    CaptureResult result = CapturePrefab(prefab, report, outputDir, size);
                    if (!string.IsNullOrEmpty(result.path))
                        count++;
                }
            }
            AssetDatabase.Refresh();
            Debug.Log("Cocos UI Acceptance: captured " + count + " common prefab screenshots into " + outputDir);
        }

        internal static AcceptanceReport Run(string dumpDir, string prefabDir, string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            string screenshotDir = Path.Combine(outputDir, "Screenshots");
            Directory.CreateDirectory(screenshotDir);

            AcceptanceReport report = new AcceptanceReport
            {
                generatedAt = DateTime.Now.ToString("s"),
                referenceResolution = ReferenceWidth + "x" + ReferenceHeight
            };

            string[] dumpPaths = Directory.GetFiles(dumpDir, "ui_dump_*.json", SearchOption.TopDirectoryOnly);
            Array.Sort(dumpPaths, StringComparer.OrdinalIgnoreCase);
            foreach (string dumpPath in dumpPaths)
            {
                CocosUiDump dump = CocosUiDumpLoader.Load(dumpPath);
                if (dump == null || dump.root == null)
                {
                    PrefabAcceptanceReport invalid = new PrefabAcceptanceReport
                    {
                        source = Path.GetFileName(dumpPath)
                    };
                    AddIssue(invalid, "error", "DUMP_INVALID", string.Empty, "Dump JSON could not be parsed.");
                    AddPrefabReport(report, invalid);
                    continue;
                }

                string prefabPath = prefabDir + "/" + SanitizeName(dump.source) + ".prefab";
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                PrefabAcceptanceReport prefabReport = ValidatePrefab(dump, prefabPath, prefab);

                if (prefab != null)
                {
                    foreach (CaptureSize size in CaptureSizes)
                    {
                        CaptureResult capture = CapturePrefab(prefab, prefabReport, screenshotDir, size);
                        if (!string.IsNullOrEmpty(capture.path))
                        {
                            prefabReport.screenshots.Add(capture.path);
                            report.screenshotCount++;
                        }
                        if (!string.IsNullOrEmpty(capture.issuePath))
                        {
                            prefabReport.issueScreenshots.Add(capture.issuePath);
                            report.issueScreenshotCount++;
                        }
                        if (capture.blank)
                        {
                            string severity = capture.hadVisibleRenderableContent ? "error" : "info";
                            string code = capture.hadVisibleRenderableContent ? "RENDER_BLANK" : "RENDER_BLANK_EXPECTED";
                            string reason = capture.hadVisibleRenderableContent
                                ? " despite having visible renderable content."
                                : " because the CSB only contains dynamic, hidden, transparent, or offscreen template content.";
                            AddIssue(prefabReport, severity, code, string.Empty,
                                "Rendered screenshot is blank at " + size.width + "x" + size.height + reason);
                        }
                    }
                }

                FinalizePrefabCounts(prefabReport);
                AddPrefabReport(report, prefabReport);
            }

            string reportPath = Path.Combine(outputDir, "cocos_ui_acceptance_report.json");
            report.reportPath = NormalizePath(reportPath);
            File.WriteAllText(reportPath, JsonUtility.ToJson(report, true));
            AssetDatabase.Refresh();
            return report;
        }

        private static PrefabAcceptanceReport ValidatePrefab(CocosUiDump dump, string prefabPath, GameObject prefab)
        {
            PrefabAcceptanceReport report = new PrefabAcceptanceReport
            {
                source = dump.source,
                prefabPath = prefabPath
            };
            SourceAuthoredUpscalePaths.Clear();

            if (prefab == null)
            {
                AddIssue(report, "error", "PREFAB_MISSING", string.Empty, "Prefab not found: " + prefabPath);
                return report;
            }

            Dictionary<string, GameObject> nodesByPath = new Dictionary<string, GameObject>();
            foreach (CocosNodeMetadata metadata in prefab.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                if (string.IsNullOrEmpty(metadata.path))
                {
                    AddIssue(report, "error", "NODE_PATH_EMPTY", string.Empty, "Metadata has an empty path on " + metadata.name + ".");
                    continue;
                }

                if (nodesByPath.ContainsKey(metadata.path))
                    AddIssue(report, "error", "NODE_PATH_DUPLICATE", metadata.path, "Duplicate metadata path.");
                else
                    nodesByPath.Add(metadata.path, metadata.gameObject);
            }

            HashSet<string> expectedPaths = new HashSet<string>();
            ValidateNode(dump.root, nodesByPath, expectedPaths, report);
            foreach (KeyValuePair<string, GameObject> actual in nodesByPath)
            {
                if (!expectedPaths.Contains(actual.Key))
                    AddIssue(report, "error", "NODE_UNEXPECTED", actual.Key, "Prefab contains a node that is absent from the dump.");
            }

            ValidateSiblingOrder(prefab.transform, report);
            ValidateAssets(prefab, report);
            ValidateVisualBounds(prefab, report);
            return report;
        }

        private static void ValidateNode(
            CocosUiNode node,
            Dictionary<string, GameObject> nodesByPath,
            HashSet<string> expectedPaths,
            PrefabAcceptanceReport report)
        {
            report.expectedNodes++;
            expectedPaths.Add(node.path ?? string.Empty);
            GameObject go;
            if (!nodesByPath.TryGetValue(node.path ?? string.Empty, out go))
            {
                AddIssue(report, "error", "NODE_MISSING", node.path, "Node is missing from the prefab.");
            }
            else
            {
                int errorsBefore = CountIssues(report, "error");
                RectTransform rect = go.GetComponent<RectTransform>();
                CocosNodeMetadata metadata = go.GetComponent<CocosNodeMetadata>();
                if (rect == null)
                    AddIssue(report, "error", "RECT_TRANSFORM_MISSING", node.path, "RectTransform component is missing.");
                else
                {
                    CompareVector2(report, node.path, "POSITION", rect.anchoredPosition, new Vector2(node.position.x, node.position.y));
                    CompareVector2(report, node.path, "SIZE", rect.sizeDelta, new Vector2(node.contentSize.w, node.contentSize.h));
                    CompareVector2(report, node.path, "PIVOT", rect.pivot, new Vector2(node.anchor.x, node.anchor.y));
                    CompareVector2(report, node.path, "SCALE", new Vector2(rect.localScale.x, rect.localScale.y), new Vector2(node.scaleX, node.scaleY));
                    if (Mathf.Abs(Mathf.DeltaAngle(rect.localEulerAngles.z, -node.rotation)) > Tolerance)
                        AddIssue(report, "error", "ROTATION_MISMATCH", node.path, "Expected " + (-node.rotation) + ", actual " + rect.localEulerAngles.z + ".");
                }

                if (go.activeSelf != node.visible)
                    AddIssue(report, "error", "VISIBILITY_MISMATCH", node.path, "Expected active=" + node.visible + ", actual=" + go.activeSelf + ".");

                if (metadata == null || metadata.className != node.className || metadata.tag != node.tag || metadata.localZOrder != node.localZOrder)
                    AddIssue(report, "error", "METADATA_MISMATCH", node.path, "Class, tag, or local Z order differs from the dump.");

                ValidateComponents(node, go, report);
                ValidateSourceSpriteFrames(node, go, report);
                if (CountIssues(report, "error") == errorsBefore)
                    report.matchedNodes++;
            }

            if (node.children == null)
                return;
            foreach (CocosUiNode child in node.children)
                ValidateNode(child, nodesByPath, expectedPaths, report);
        }

        private static void ValidateComponents(CocosUiNode node, GameObject go, PrefabAcceptanceReport report)
        {
            Image image = go.GetComponent<Image>();
            Text text = go.GetComponent<Text>();
            switch (node.className)
            {
                case "ccui.Button":
                    Button button = go.GetComponent<Button>();
                    if (image == null || button == null)
                        AddIssue(report, "error", "BUTTON_COMPONENT_MISSING", node.path, "Button or target Image is missing.");
                    else
                    {
                        if (button.targetGraphic != image)
                            AddIssue(report, "error", "BUTTON_TARGET_INVALID", node.path, "Button targetGraphic does not reference its Image.");
                        if (button.interactable != node.bright)
                            AddIssue(report, "error", "BUTTON_BRIGHT_MISMATCH", node.path, "Button interactable does not match Cocos bright state.");
                        if (image.raycastTarget != node.touchEnabled)
                            AddIssue(report, "error", "BUTTON_TOUCH_MISMATCH", node.path, "Image raycastTarget does not match touchEnabled.");
                        SpriteState state = button.spriteState;
                        if ((state.pressedSprite != null || state.disabledSprite != null) && button.transition != Selectable.Transition.SpriteSwap)
                            AddIssue(report, "error", "BUTTON_TRANSITION_INVALID", node.path, "Button state sprites exist but transition is not SpriteSwap.");
                    }
                    if (image != null && image.sprite != null)
                        ValidateGraphicColor(node, image, report);
                    break;
                case "ccui.CheckBox":
                    Toggle toggle = go.GetComponent<Toggle>();
                    if (image == null || toggle == null)
                        AddIssue(report, "error", "CHECKBOX_COMPONENT_MISSING", node.path, "Toggle or target Image is missing.");
                    else
                    {
                        if (toggle.targetGraphic != image)
                            AddIssue(report, "error", "CHECKBOX_TARGET_INVALID", node.path, "Toggle targetGraphic does not reference its Image.");
                        if (toggle.interactable != node.bright)
                            AddIssue(report, "error", "CHECKBOX_BRIGHT_MISMATCH", node.path, "Toggle interactable does not match Cocos bright state.");
                        if (image.raycastTarget != node.touchEnabled)
                            AddIssue(report, "error", "CHECKBOX_TOUCH_MISMATCH", node.path, "Image raycastTarget does not match touchEnabled.");
                    }
                    break;
                case "ccui.ImageView":
                case "ccui.LoadingBar":
                    if (image == null)
                        AddIssue(report, "error", "IMAGE_COMPONENT_MISSING", node.path, "Image component is missing.");
                    ValidateGraphicColor(node, image, report);
                    break;
                case "ccui.ListView":
                case "ccui.ScrollView":
                    if (go.GetComponent<RectMask2D>() == null)
                        AddIssue(report, "error", "SCROLL_MASK_MISSING", node.path, "RectMask2D component is missing.");
                    break;
                case "ccui.Text":
                case "ccui.TextAtlas":
                case "ccui.TextBMFont":
                case "cc.Label":
                    if (text == null)
                    {
                        AddIssue(report, "error", "TEXT_COMPONENT_MISSING", node.path, "Text component is missing.");
                    }
                    else
                    {
                        string expected = !string.IsNullOrEmpty(node.stringValue) ? node.stringValue : (node.titleText ?? string.Empty);
                        string actual = text.text ?? string.Empty;
                        if (actual != expected)
                            AddIssue(report, "error", "TEXT_VALUE_MISMATCH", node.path, "Expected text '" + expected + "', actual '" + text.text + "'.");
                        if (text.font == null)
                            AddIssue(report, "error", "TEXT_FONT_MISSING", node.path, "Text font is missing.");
                        ValidateGraphicColor(node, text, report);
                    }
                    break;
            }
        }

        private static void ValidateSourceSpriteFrames(CocosUiNode node, GameObject go, PrefabAcceptanceReport report)
        {
            CocosNodeResources resources = node.resources;
            if (resources == null)
                return;

            Image image = go.GetComponent<Image>();
            CocosRendererResource mainRenderer = node.className == "ccui.Button"
                ? (resources.normal ?? resources.renderer)
                : resources.renderer;
            if (image != null)
                ValidateSourceSpriteFrame(node.path, mainRenderer, image.sprite, report, node.contentSize);

            if (node.className != "ccui.Button")
                return;
            Button button = go.GetComponent<Button>();
            if (button == null)
                return;
            SpriteState state = button.spriteState;
            ValidateSourceSpriteFrame(node.path + "#pressed", resources.pressed, state.pressedSprite, report, node.contentSize);
            ValidateSourceSpriteFrame(node.path + "#disabled", resources.disabled, state.disabledSprite, report, node.contentSize);
        }

        private static void ValidateSourceSpriteFrame(string nodePath, CocosRendererResource renderer,
            Sprite sprite, PrefabAcceptanceReport report, CocosSize nodeSize)
        {
            if (renderer == null || renderer.spriteFrame == null ||
                renderer.spriteFrame.rect.w <= 0f || renderer.spriteFrame.rect.h <= 0f)
                return;
            if (sprite == null)
            {
                AddIssue(report, "error", "SOURCE_SPRITE_FRAME_MISSING", nodePath,
                    "Cocos source has a SpriteFrame rect but the Unity Sprite is missing.");
                return;
            }

            string assetPath = AssetDatabase.GetAssetPath(sprite).Replace('\\', '/');
            if (assetPath.Contains("/D_/"))
            {
                AddIssue(report, "error", "ABSOLUTE_PATH_ASSET_LEAK", nodePath,
                    "Sprite still uses an obsolete absolute-path import: " + assetPath + ".");
            }

            float expectedWidth = renderer.spriteFrame.originalSize.w;
            float expectedHeight = renderer.spriteFrame.originalSize.h;
            if (expectedWidth > 0f && expectedHeight > 0f)
            {
                float authoredRatio = Mathf.Max(
                    nodeSize.w / Mathf.Max(1f, expectedWidth),
                    nodeSize.h / Mathf.Max(1f, expectedHeight));
                if (authoredRatio > 2f)
                    SourceAuthoredUpscalePaths.Add(nodePath.Replace("#pressed", string.Empty).Replace("#disabled", string.Empty));
            }
            if (expectedWidth > 0f && expectedHeight > 0f &&
                (!Mathf.Approximately(sprite.rect.width, expectedWidth) ||
                 !Mathf.Approximately(sprite.rect.height, expectedHeight)))
            {
                AddIssue(report, "error", "SOURCE_SPRITE_FRAME_SIZE_MISMATCH", nodePath,
                    "Expected extracted SpriteFrame " + expectedWidth + "x" + expectedHeight +
                    ", actual " + sprite.rect.width + "x" + sprite.rect.height +
                    " at " + assetPath + ".");
            }
        }

        private static void ValidateGraphicColor(CocosUiNode node, Graphic graphic, PrefabAcceptanceReport report)
        {
            if (graphic == null)
                return;
            Color expected = new Color(node.color.r / 255f, node.color.g / 255f, node.color.b / 255f, node.opacity / 255f);
            if (!Approximately(graphic.color, expected))
                AddIssue(report, "error", "COLOR_MISMATCH", node.path, "Expected " + expected + ", actual " + graphic.color + ".");
        }

        private static void ValidateSiblingOrder(Transform parent, PrefabAcceptanceReport report)
        {
            int previousZ = int.MinValue;
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                CocosNodeMetadata metadata = child.GetComponent<CocosNodeMetadata>();
                if (metadata != null && metadata.localZOrder < previousZ)
                    AddIssue(report, "error", "SIBLING_ORDER_INVALID", metadata.path, "Sibling order is not sorted by local Z order.");
                if (metadata != null)
                    previousZ = metadata.localZOrder;
                ValidateSiblingOrder(child, report);
            }
        }

        private static void ValidateAssets(GameObject prefab, PrefabAcceptanceReport report)
        {
            HashSet<string> checkedPaths = new HashSet<string>();
            foreach (Image image in prefab.GetComponentsInChildren<Image>(true))
            {
                ValidateSprite(image.sprite, image, checkedPaths, report);
                Button button = image.GetComponent<Button>();
                if (button == null)
                    continue;
                SpriteState state = button.spriteState;
                ValidateSprite(state.highlightedSprite, null, checkedPaths, report);
                ValidateSprite(state.pressedSprite, null, checkedPaths, report);
                ValidateSprite(state.disabledSprite, null, checkedPaths, report);
            }
        }

        private static void ValidateSprite(Sprite sprite, Image image, HashSet<string> checkedPaths, PrefabAcceptanceReport report)
        {
            if (sprite == null)
                return;
            string assetPath = AssetDatabase.GetAssetPath(sprite);
            if (string.IsNullOrEmpty(assetPath))
                return;

            bool firstAssetCheck = checkedPaths.Add(assetPath);
            int errorsBefore = CountIssues(report, "error");
            if (firstAssetCheck)
            {
                report.checkedAssets++;
                TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null)
                {
                    AddIssue(report, "error", "SPRITE_IMPORTER_MISSING", image != null ? NodePath(image.gameObject) : string.Empty, "TextureImporter missing for " + assetPath + ".");
                    return;
                }

                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (importer.textureType != TextureImporterType.Sprite ||
                    importer.spriteImportMode != SpriteImportMode.Single ||
                    importer.mipmapEnabled ||
                    importer.textureCompression != TextureImporterCompression.Uncompressed ||
                    !Mathf.Approximately(importer.spritePixelsPerUnit, 100f) ||
                    settings.spriteMeshType != SpriteMeshType.FullRect)
                {
                    AddIssue(report, "error", "SPRITE_IMPORT_SETTINGS", image != null ? NodePath(image.gameObject) : string.Empty,
                        "Invalid importer settings for " + assetPath + ". Expected Single/FullRect/PPU100/no mipmaps/uncompressed.");
                }

                if (sprite.rect.width <= 0f || sprite.rect.height <= 0f || sprite.texture == null)
                    AddIssue(report, "error", "SPRITE_DIMENSIONS_INVALID", image != null ? NodePath(image.gameObject) : string.Empty, "Invalid sprite dimensions: " + assetPath + ".");
            }

            if (image != null && image.type == Image.Type.Sliced)
            {
                Rect rect = image.rectTransform.rect;
                string nodePath = NodePath(image.gameObject);
                if (IsDefaultPlaceholderAsset(assetPath, "ImageFile") &&
                    (rect.width <= Tolerance || rect.height <= Tolerance))
                {
                    AddIssue(report, "info", "RUNTIME_IMAGE_PLACEHOLDER_ZERO_SIZE", nodePath,
                        "Runtime image placeholder has no authored size and will be replaced by bound content.");
                }
                else if (rect.width + Tolerance < sprite.border.x + sprite.border.z ||
                    rect.height + Tolerance < sprite.border.y + sprite.border.w)
                {
                    if (CocosUiNativeScale9Evidence.LoadDefault().Matches(report.source, nodePath, rect))
                    {
                        AddIssue(report, "info", "SOURCE_AUTHORED_SCALE9_COMPRESSION", nodePath,
                            "Native Cocos evidence confirms the same Scale9 node and target size " + rect.size +
                            "; keep the source-derived border for " + assetPath + ".");
                    }
                    else
                    {
                        AddIssue(report, "warning", "SCALE9_BORDER_COMPRESSED", nodePath,
                            "Target " + rect.size + " compresses border totals for " + assetPath + ". Check the screenshot for blur or distortion.");
                    }
                }
            }
            else if (image != null && image.type == Image.Type.Simple)
            {
                Rect rect = image.rectTransform.rect;
                float naturalWidth = sprite.rect.width * 100f / sprite.pixelsPerUnit;
                float naturalHeight = sprite.rect.height * 100f / sprite.pixelsPerUnit;
                float ratio = Mathf.Max(rect.width / Mathf.Max(1f, naturalWidth), rect.height / Mathf.Max(1f, naturalHeight));
                if (ratio > 2f)
                {
                    string nodePath = NodePath(image.gameObject);
                    CocosUiStretchRule rule = CocosUiStretchPolicy.LoadDefault().Find(report.source, nodePath);
                    if (IsDefaultPlaceholderAsset(assetPath, "ImageFile"))
                        AddIssue(report, "info", "RUNTIME_IMAGE_PLACEHOLDER", nodePath, "Runtime image placeholder is enlarged " + ratio.ToString("F2") + "x and will be replaced by bound content.");
                    else if (IsDefaultPlaceholderAsset(assetPath, "Button_Normal") ||
                             IsDefaultPlaceholderAsset(assetPath, "LoadingBarFile"))
                        AddIssue(report, "info", "COCOS_DEFAULT_PLACEHOLDER_UPSCALE", nodePath,
                            "Cocos default editor placeholder is enlarged " + ratio.ToString("F2") + "x; no production artwork is implied.");
                    else if (SourceAuthoredUpscalePaths.Contains(nodePath))
                        AddIssue(report, "info", "SOURCE_AUTHORED_SPRITE_UPSCALE", nodePath,
                            "Native Cocos contentSize enlarges the extracted SpriteFrame " + ratio.ToString("F2") + "x.");
                    else if (rule != null && rule.mode == "intentional_simple")
                        AddIssue(report, "info", "INTENTIONAL_SIMPLE_UPSCALE", nodePath, rule.note);
                    else
                        AddIssue(report, "warning", "SPRITE_UPSCALED", nodePath, "Sprite is enlarged " + ratio.ToString("F2") + "x: " + assetPath + ".");
                }
            }

            if (firstAssetCheck && CountIssues(report, "error") == errorsBefore)
                report.validAssets++;
        }

        private static void ValidateVisualBounds(GameObject prefab, PrefabAcceptanceReport report)
        {
            RectTransform root = prefab.transform as RectTransform;
            if (root == null || root.rect.width <= 0f || root.rect.height <= 0f)
                return;

            foreach (Graphic graphic in prefab.GetComponentsInChildren<Graphic>(true))
            {
                if (!IsActiveSelfHierarchy(graphic.transform, prefab.transform) || graphic.color.a <= 0.01f)
                    continue;
                RectTransform rect = graphic.rectTransform;
                if (rect.rect.width <= 0f || rect.rect.height <= 0f)
                {
                    string nodePath = NodePath(graphic.gameObject);
                    Text text = graphic as Text;
                    ContentSizeFitter fitter = graphic.GetComponent<ContentSizeFitter>();
                    bool widthManaged = rect.rect.width > Tolerance ||
                        (fitter != null && fitter.horizontalFit == ContentSizeFitter.FitMode.PreferredSize);
                    bool heightManaged = rect.rect.height > Tolerance ||
                        (fitter != null && fitter.verticalFit == ContentSizeFitter.FitMode.PreferredSize);
                    Image image = graphic as Image;
                    string assetPath = image != null && image.sprite != null
                        ? AssetDatabase.GetAssetPath(image.sprite)
                        : string.Empty;

                    if (text != null && widthManaged && heightManaged)
                        AddIssue(report, "info", "RUNTIME_TEXT_AUTOSIZE", nodePath,
                            "Runtime-bound text uses preferred-size fitting for its unauthored dimension.");
                    else if (image != null && IsDefaultPlaceholderAsset(assetPath, "ImageFile"))
                        AddIssue(report, "info", "RUNTIME_IMAGE_PLACEHOLDER_ZERO_SIZE", nodePath,
                            "Runtime image placeholder has no authored size and will be replaced by bound content.");
                    else
                        AddIssue(report, "warning", "VISIBLE_GRAPHIC_ZERO_SIZE", nodePath, "Visible Graphic has a zero-sized RectTransform.");
                    continue;
                }

                Vector3[] corners = new Vector3[4];
                rect.GetWorldCorners(corners);
                float minX = float.MaxValue;
                float minY = float.MaxValue;
                float maxX = float.MinValue;
                float maxY = float.MinValue;
                foreach (Vector3 corner in corners)
                {
                    Vector3 local = root.InverseTransformPoint(corner);
                    minX = Mathf.Min(minX, local.x);
                    minY = Mathf.Min(minY, local.y);
                    maxX = Mathf.Max(maxX, local.x);
                    maxY = Mathf.Max(maxY, local.y);
                }

                Rect bounds = Rect.MinMaxRect(minX, minY, maxX, maxY);
                if (!bounds.Overlaps(root.rect, true))
                    AddIssue(report, "info", "VISIBLE_GRAPHIC_OUTSIDE_ROOT", NodePath(graphic.gameObject), "Visible Graphic is completely outside the root canvas bounds.");
            }
        }

        private static bool IsDefaultPlaceholderAsset(string assetPath, string assetName)
        {
            if (string.IsNullOrEmpty(assetPath) || string.IsNullOrEmpty(assetName))
                return false;
            string normalized = assetPath.Replace('\\', '/');
            if (normalized.IndexOf("/Default/" + assetName, StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
            string fileName = Path.GetFileNameWithoutExtension(normalized);
            return normalized.IndexOf("/Direct/", StringComparison.OrdinalIgnoreCase) >= 0 &&
                   fileName.StartsWith(assetName + "__", StringComparison.OrdinalIgnoreCase);
        }

        private static CaptureResult CapturePrefab(
            GameObject prefab,
            PrefabAcceptanceReport report,
            string outputDir,
            CaptureSize size)
        {
            GameObject cameraObject = null;
            GameObject canvasObject = null;
            GameObject wrapperObject = null;
            GameObject instance = null;
            Font isolatedFont = null;
            RenderTexture renderTexture = null;
            Texture2D texture = null;
            RenderTexture previous = RenderTexture.active;
            try
            {
                cameraObject = new GameObject("CocosUiAcceptanceCamera", typeof(Camera));
                Camera camera = cameraObject.GetComponent<Camera>();
                camera.enabled = false;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                camera.orthographic = true;
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 1000f;

                renderTexture = new RenderTexture(size.width, size.height, 24, RenderTextureFormat.ARGB32);
                renderTexture.name = "CocosUiAcceptanceRT";
                renderTexture.Create();
                camera.targetTexture = renderTexture;

                canvasObject = new GameObject("CocosUiAcceptanceCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                Canvas canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 100f;
                canvas.referencePixelsPerUnit = 100f;
                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                scaler.scaleFactor = 1f;
                scaler.referencePixelsPerUnit = 100f;

                wrapperObject = new GameObject("ReferenceFrame", typeof(RectTransform));
                RectTransform wrapper = wrapperObject.GetComponent<RectTransform>();
                wrapper.SetParent(canvasObject.transform, false);
                wrapper.anchorMin = Vector2.zero;
                wrapper.anchorMax = Vector2.zero;
                wrapper.pivot = Vector2.zero;
                wrapper.sizeDelta = new Vector2(ReferenceWidth, ReferenceHeight);
                float fitScale = Mathf.Min(size.width / (float)ReferenceWidth, size.height / (float)ReferenceHeight);
                wrapper.localScale = new Vector3(fitScale, fitScale, 1f);
                wrapper.anchoredPosition = new Vector2(
                    (size.width - ReferenceWidth * fitScale) * 0.5f,
                    (size.height - ReferenceHeight * fitScale) * 0.5f);

                instance = UnityEngine.Object.Instantiate(prefab);
                instance.name = prefab.name;
                instance.transform.SetParent(wrapper, false);

                isolatedFont = IsolateDynamicFont(instance);

                Canvas.ForceUpdateCanvases();
                bool hadVisibleRenderableContent = HasVisibleRenderableContent(instance, wrapper);
                camera.Render();
                RenderTexture.active = renderTexture;
                texture = new Texture2D(size.width, size.height, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, size.width, size.height), 0, 0);
                texture.Apply(false, false);

                string baseName = SanitizeName(prefab.name) + "__" + size.width + "x" + size.height;
                string path = Path.Combine(outputDir, baseName + ".png");
                File.WriteAllBytes(path, texture.EncodeToPNG());

                CaptureResult result = new CaptureResult
                {
                    path = NormalizePath(path),
                    blank = IsBlank(texture),
                    hadVisibleRenderableContent = hadVisibleRenderableContent
                };
                string issuePath = Path.Combine(outputDir, baseName + "__issues.png");
                if (HasActionableIssues(report))
                {
                    DrawIssueBounds(texture, camera, instance, report.issues, size.width, size.height);
                    File.WriteAllBytes(issuePath, texture.EncodeToPNG());
                    result.issuePath = NormalizePath(issuePath);
                }
                else if (File.Exists(issuePath))
                {
                    File.Delete(issuePath);
                }
                return result;
            }
            catch (Exception exception)
            {
                AddIssue(report, "error", "SCREENSHOT_FAILED", string.Empty, size.width + "x" + size.height + ": " + exception.Message);
                return new CaptureResult();
            }
            finally
            {
                RenderTexture.active = previous;
                if (texture != null)
                    UnityEngine.Object.DestroyImmediate(texture);
                if (renderTexture != null)
                {
                    renderTexture.Release();
                    UnityEngine.Object.DestroyImmediate(renderTexture);
                }
                if (instance != null)
                    UnityEngine.Object.DestroyImmediate(instance);
                if (isolatedFont != null)
                    UnityEngine.Object.DestroyImmediate(isolatedFont);
                if (wrapperObject != null)
                    UnityEngine.Object.DestroyImmediate(wrapperObject);
                if (canvasObject != null)
                    UnityEngine.Object.DestroyImmediate(canvasObject);
                if (cameraObject != null)
                    UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }

        private static Font IsolateDynamicFont(GameObject instance)
        {
            Text[] texts = instance.GetComponentsInChildren<Text>(true);
            Font source = null;
            foreach (Text text in texts)
            {
                if (text.font != null)
                {
                    source = text.font;
                    break;
                }
            }
            if (source == null)
                return null;

            Font isolated = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Arial" }, 32);
            if (isolated == null)
                return null;
            isolated.name = source.name + "__AcceptanceIsolated";
            foreach (Text text in texts)
                text.font = isolated;
            return isolated;
        }

        private static bool HasVisibleRenderableContent(GameObject instance, RectTransform wrapper)
        {
            Vector3[] corners = new Vector3[4];
            foreach (Graphic graphic in instance.GetComponentsInChildren<Graphic>(true))
            {
                if (!graphic.gameObject.activeInHierarchy || !graphic.enabled || graphic.color.a <= 1f / 255f)
                    continue;
                if (graphic is Image image && image.sprite == null)
                    continue;
                if (graphic is RawImage rawImage && rawImage.texture == null)
                    continue;
                if (graphic is Text text && (text.font == null || string.IsNullOrEmpty(text.text)))
                    continue;

                RectTransform rect = graphic.rectTransform;
                if (rect.rect.width <= Tolerance || rect.rect.height <= Tolerance)
                    continue;

                rect.GetWorldCorners(corners);
                float minX = float.MaxValue;
                float minY = float.MaxValue;
                float maxX = float.MinValue;
                float maxY = float.MinValue;
                foreach (Vector3 corner in corners)
                {
                    Vector3 local = wrapper.InverseTransformPoint(corner);
                    minX = Mathf.Min(minX, local.x);
                    minY = Mathf.Min(minY, local.y);
                    maxX = Mathf.Max(maxX, local.x);
                    maxY = Mathf.Max(maxY, local.y);
                }
                if (Rect.MinMaxRect(minX, minY, maxX, maxY).Overlaps(wrapper.rect, true))
                    return true;
            }
            return false;
        }

        private static void DrawIssueBounds(Texture2D texture, Camera camera, GameObject instance, List<AcceptanceIssue> issues, int width, int height)
        {
            Dictionary<string, RectTransform> nodes = new Dictionary<string, RectTransform>();
            foreach (CocosNodeMetadata metadata in instance.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                RectTransform rect = metadata.transform as RectTransform;
                if (rect != null && !string.IsNullOrEmpty(metadata.path) && !nodes.ContainsKey(metadata.path))
                    nodes.Add(metadata.path, rect);
            }

            foreach (AcceptanceIssue issue in issues)
            {
                if (issue.severity != "error" && issue.severity != "warning")
                    continue;
                RectTransform rect;
                if (string.IsNullOrEmpty(issue.nodePath) || !nodes.TryGetValue(issue.nodePath, out rect))
                    continue;
                Vector3[] corners = new Vector3[4];
                rect.GetWorldCorners(corners);
                Vector3 min = camera.WorldToViewportPoint(corners[0]);
                Vector3 max = min;
                for (int i = 1; i < corners.Length; i++)
                {
                    Vector3 point = camera.WorldToViewportPoint(corners[i]);
                    min = Vector3.Min(min, point);
                    max = Vector3.Max(max, point);
                }

                int x0 = Mathf.Clamp(Mathf.RoundToInt(min.x * width), 0, width - 1);
                int y0 = Mathf.Clamp(Mathf.RoundToInt(min.y * height), 0, height - 1);
                int x1 = Mathf.Clamp(Mathf.RoundToInt(max.x * width), 0, width - 1);
                int y1 = Mathf.Clamp(Mathf.RoundToInt(max.y * height), 0, height - 1);
                Color color = issue.severity == "error" ? Color.red : Color.yellow;
                DrawRectangle(texture, x0, y0, x1, y1, color);
            }
            texture.Apply(false, false);
        }

        private static void DrawRectangle(Texture2D texture, int x0, int y0, int x1, int y1, Color color)
        {
            for (int thickness = 0; thickness < 3; thickness++)
            {
                int left = Mathf.Clamp(x0 + thickness, 0, texture.width - 1);
                int right = Mathf.Clamp(x1 - thickness, 0, texture.width - 1);
                int bottom = Mathf.Clamp(y0 + thickness, 0, texture.height - 1);
                int top = Mathf.Clamp(y1 - thickness, 0, texture.height - 1);
                for (int x = left; x <= right; x++)
                {
                    texture.SetPixel(x, bottom, color);
                    texture.SetPixel(x, top, color);
                }
                for (int y = bottom; y <= top; y++)
                {
                    texture.SetPixel(left, y, color);
                    texture.SetPixel(right, y, color);
                }
            }
        }

        private static bool IsBlank(Texture2D texture)
        {
            int step = Mathf.Max(1, Mathf.Max(texture.width, texture.height) / 256);
            int visible = 0;
            for (int y = 0; y < texture.height; y += step)
            {
                for (int x = 0; x < texture.width; x += step)
                {
                    if (texture.GetPixel(x, y).a > 0.02f && ++visible >= 16)
                        return false;
                }
            }
            return true;
        }

        private static bool IsActiveSelfHierarchy(Transform current, Transform root)
        {
            while (current != null)
            {
                if (!current.gameObject.activeSelf)
                    return false;
                if (current == root)
                    return true;
                current = current.parent;
            }
            return false;
        }

        private static string NodePath(GameObject go)
        {
            CocosNodeMetadata metadata = go.GetComponent<CocosNodeMetadata>();
            return metadata != null ? metadata.path : string.Empty;
        }

        private static void CompareVector2(PrefabAcceptanceReport report, string path, string code, Vector2 actual, Vector2 expected)
        {
            if (Mathf.Abs(actual.x - expected.x) > Tolerance || Mathf.Abs(actual.y - expected.y) > Tolerance)
                AddIssue(report, "error", code + "_MISMATCH", path, "Expected " + expected + ", actual " + actual + ".");
        }

        private static bool Approximately(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) <= 1f / 255f &&
                   Mathf.Abs(a.g - b.g) <= 1f / 255f &&
                   Mathf.Abs(a.b - b.b) <= 1f / 255f &&
                   Mathf.Abs(a.a - b.a) <= 1f / 255f;
        }

        private static int CountIssues(PrefabAcceptanceReport report, string severity)
        {
            int count = 0;
            foreach (AcceptanceIssue issue in report.issues)
            {
                if (issue.severity == severity)
                    count++;
            }
            return count;
        }

        private static bool HasActionableIssues(PrefabAcceptanceReport report)
        {
            foreach (AcceptanceIssue issue in report.issues)
            {
                if (issue.severity == "error" || issue.severity == "warning")
                    return true;
            }
            return false;
        }

        private static void AddIssue(PrefabAcceptanceReport report, string severity, string code, string nodePath, string message)
        {
            report.issues.Add(new AcceptanceIssue
            {
                severity = severity,
                code = code,
                nodePath = nodePath ?? string.Empty,
                message = message
            });
        }

        private static void FinalizePrefabCounts(PrefabAcceptanceReport report)
        {
            report.errors = CountIssues(report, "error");
            report.warnings = CountIssues(report, "warning");
            report.infos = CountIssues(report, "info");
        }

        private static void AddPrefabReport(AcceptanceReport report, PrefabAcceptanceReport prefab)
        {
            FinalizePrefabCounts(prefab);
            report.prefabs.Add(prefab);
            report.prefabCount++;
            report.expectedNodes += prefab.expectedNodes;
            report.matchedNodes += prefab.matchedNodes;
            report.checkedAssets += prefab.checkedAssets;
            report.validAssets += prefab.validAssets;
            report.errors += prefab.errors;
            report.warnings += prefab.warnings;
            report.infos += prefab.infos;
        }

        private static string SanitizeName(string source)
        {
            string value = string.IsNullOrEmpty(source) ? "CocosUi" : source;
            value = value.Replace(".csb", string.Empty);
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value.Replace("/", "_").Replace("\\", "_");
        }

        private static string NormalizePath(string path)
        {
            return path.Replace("\\", "/");
        }

        private struct CaptureSize
        {
            public readonly string name;
            public readonly int width;
            public readonly int height;

            public CaptureSize(string name, int width, int height)
            {
                this.name = name;
                this.width = width;
                this.height = height;
            }
        }

        private struct CaptureResult
        {
            public string path;
            public string issuePath;
            public bool blank;
            public bool hadVisibleRenderableContent;
        }

        [Serializable]
        internal sealed class AcceptanceReport
        {
            public string generatedAt;
            public string referenceResolution;
            public string reportPath;
            public int prefabCount;
            public int expectedNodes;
            public int matchedNodes;
            public int checkedAssets;
            public int validAssets;
            public int screenshotCount;
            public int issueScreenshotCount;
            public int errors;
            public int warnings;
            public int infos;
            public List<PrefabAcceptanceReport> prefabs = new List<PrefabAcceptanceReport>();
        }

        [Serializable]
        internal sealed class PrefabAcceptanceReport
        {
            public string source;
            public string prefabPath;
            public int expectedNodes;
            public int matchedNodes;
            public int checkedAssets;
            public int validAssets;
            public int errors;
            public int warnings;
            public int infos;
            public List<string> screenshots = new List<string>();
            public List<string> issueScreenshots = new List<string>();
            public List<AcceptanceIssue> issues = new List<AcceptanceIssue>();
        }

        [Serializable]
        internal sealed class AcceptanceIssue
        {
            public string severity;
            public string code;
            public string nodePath;
            public string message;
        }
    }
}
