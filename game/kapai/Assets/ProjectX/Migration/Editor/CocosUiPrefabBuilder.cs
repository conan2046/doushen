using System;
using System.Collections.Generic;
using ProjectX.Migration;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiPrefabBuilder
    {
        public static GameObject Build(CocosUiDump dump, CocosUiSpriteResourceIndex resourceIndex = null)
        {
            if (resourceIndex == null)
                resourceIndex = CocosUiSpriteResourceIndex.LoadDefault();

            CocosUiFontBindingIndex fontIndex = CocosUiFontBindingIndex.LoadDefault();
            GameObject root = BuildNode(dump.root, null, resourceIndex, dump.source, fontIndex);
            CocosUiScrollPagingApplyResult scrollPaging = CocosUiScrollPagingBindingIndex.LoadDefault().Apply(root, dump.source);
            if (scrollPaging.errors.Count > 0)
                throw new System.InvalidOperationException(string.Join(" | ", scrollPaging.errors));
            CocosUiBinding binding = root.AddComponent<CocosUiBinding>();
            var refs = new List<CocosNodeReference>();
            CollectReferences(root.transform, refs);
            binding.Initialize(dump.source, refs);
            return root;
        }

        public static int RebindSprites(GameObject prefabRoot, CocosUiDump dump,
            CocosUiSpriteResourceIndex resourceIndex = null)
        {
            if (prefabRoot == null || dump == null || dump.root == null)
                return 0;
            if (resourceIndex == null)
                resourceIndex = CocosUiSpriteResourceIndex.LoadDefault();

            var nodesByPath = new Dictionary<string, GameObject>(StringComparer.Ordinal);
            foreach (CocosNodeMetadata metadata in prefabRoot.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                if (metadata != null && !string.IsNullOrEmpty(metadata.path))
                    nodesByPath[metadata.path] = metadata.gameObject;
            }

            return RebindSpritesRecursive(dump.root, dump.source, nodesByPath, resourceIndex);
        }

        private static int RebindSpritesRecursive(CocosUiNode node, string source,
            Dictionary<string, GameObject> nodesByPath, CocosUiSpriteResourceIndex resourceIndex)
        {
            int rebound = 0;
            GameObject go;
            if (node != null && nodesByPath.TryGetValue(node.path, out go))
            {
                Image image = go.GetComponent<Image>();
                if (image != null)
                {
                    switch (node.className)
                    {
                        case "ccui.Button":
                            ApplySprite(image, node, GetButtonNormal(node), true,
                                GetButtonNormalCapInsets(node), resourceIndex, null);
                            Button button = go.GetComponent<Button>();
                            if (button != null)
                                ApplyButtonSpriteState(button, node, resourceIndex);
                            rebound++;
                            break;
                        case "ccui.CheckBox":
                            ApplySprite(image, node, GetRenderer(node), false, default(CocosRect),
                                resourceIndex, null);
                            rebound++;
                            break;
                        case "ccui.ImageView":
                        case "ccui.LoadingBar":
                            CocosUiStretchRule stretchRule = CocosUiStretchPolicy.LoadDefault().Find(source, node.path);
                            ApplySprite(image, node, GetRenderer(node), IsScale9(node), GetCapInsets(node),
                                resourceIndex, stretchRule);
                            rebound++;
                            break;
                    }
                }
            }

            if (node != null && node.children != null)
            {
                foreach (CocosUiNode child in node.children)
                    rebound += RebindSpritesRecursive(child, source, nodesByPath, resourceIndex);
            }
            return rebound;
        }

        private static GameObject BuildNode(CocosUiNode node, Transform parent, CocosUiSpriteResourceIndex resourceIndex,
            string source, CocosUiFontBindingIndex fontIndex)
        {
            GameObject go = new GameObject(string.IsNullOrEmpty(node.name) ? "Node" : node.name);
            if (parent != null)
                go.transform.SetParent(parent, false);

            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.sizeDelta = new Vector2(node.contentSize.w, node.contentSize.h);
            rt.pivot = new Vector2(node.anchor.x, node.anchor.y);
            rt.anchoredPosition = new Vector2(node.position.x, node.position.y);
            rt.localScale = new Vector3(node.scaleX, node.scaleY, 1f);
            rt.localRotation = Quaternion.Euler(0f, 0f, -node.rotation);
            go.SetActive(node.visible);

            CocosNodeMetadata metadata = go.AddComponent<CocosNodeMetadata>();
            metadata.path = node.path;
            metadata.className = node.className;
            metadata.tag = node.tag;
            metadata.localZOrder = node.localZOrder;

            AddComponentForCocosClass(go, node, resourceIndex, source, fontIndex.ResolveFont(source, node.path));

            if (node.children != null)
            {
                node.children.Sort((a, b) => a.localZOrder.CompareTo(b.localZOrder));
                foreach (CocosUiNode child in node.children)
                    BuildNode(child, go.transform, resourceIndex, source, fontIndex);
            }

            return go;
        }

        private static void AddComponentForCocosClass(GameObject go, CocosUiNode node,
            CocosUiSpriteResourceIndex resourceIndex, string source, Font sourceFont)
        {
            switch (node.className)
            {
                case "ccui.Button":
                    Image buttonImage = AddGraphic(go, node, new Color(1f, 1f, 1f, 0.001f), node.touchEnabled);
                    ApplySprite(buttonImage, node, GetButtonNormal(node), true, GetButtonNormalCapInsets(node), resourceIndex, null);
                    if (HasAnyButtonCapInsets(node))
                        buttonImage.type = Image.Type.Sliced;
                    Button button = go.AddComponent<Button>();
                    button.targetGraphic = buttonImage;
                    button.interactable = node.bright;
                    ApplyButtonSpriteState(button, node, resourceIndex);
                    break;
                case "ccui.CheckBox":
                    Image toggleImage = AddGraphic(go, node, new Color(1f, 1f, 1f, 0.001f), node.touchEnabled);
                    ApplySprite(toggleImage, node, GetRenderer(node), false, default(CocosRect), resourceIndex, null);
                    Toggle toggle = go.AddComponent<Toggle>();
                    toggle.targetGraphic = toggleImage;
                    toggle.interactable = node.bright;
                    break;
                case "ccui.ImageView":
                case "ccui.LoadingBar":
                    Image image = AddGraphic(go, node, ToUnityColor(node), false);
                    CocosUiStretchRule stretchRule = CocosUiStretchPolicy.LoadDefault().Find(source, node.path);
                    ApplySprite(image, node, GetRenderer(node), IsScale9(node), GetCapInsets(node), resourceIndex, stretchRule);
                    break;
                case "ccui.ListView":
                case "ccui.ScrollView":
                case "ccui.PageView":
                    AddGraphic(go, node, new Color(1f, 1f, 1f, 0.001f), node.touchEnabled);
                    go.AddComponent<RectMask2D>();
                    break;
                case "ccui.Layout":
                    if (node.touchEnabled)
                        AddGraphic(go, node, new Color(1f, 1f, 1f, 0.001f), true);
                    break;
                case "ccui.Text":
                case "ccui.TextAtlas":
                case "ccui.TextBMFont":
                case "cc.Label":
                    AddText(go, node, sourceFont);
                    break;
                default:
                    if (!string.IsNullOrEmpty(node.stringValue))
                        AddText(go, node, sourceFont);
                    break;
            }
        }

        private static Image AddGraphic(GameObject go, CocosUiNode node, Color color, bool raycastTarget)
        {
            Image image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycastTarget;
            return image;
        }

        private static void ApplySprite(
            Image image,
            CocosUiNode node,
            CocosRendererResource renderer,
            bool scale9Enabled,
            CocosRect capInsets,
            CocosUiSpriteResourceIndex resourceIndex,
            CocosUiStretchRule stretchRule)
        {
            bool policySliced = stretchRule != null && stretchRule.mode == "sliced" && HasCapInsets(stretchRule.capInsets);
            CocosRect effectiveInsets = policySliced ? stretchRule.capInsets : capInsets;
            bool sliced = (scale9Enabled && HasCapInsets(capInsets)) || policySliced;
            Sprite sprite = sliced
                ? resourceIndex.ResolveSprite(renderer, effectiveInsets)
                : resourceIndex.ResolveSprite(renderer);
            if (sprite == null)
                return;

            image.sprite = sprite;
            image.color = ToUnityColor(node);
            if (sliced)
                image.type = Image.Type.Sliced;
            else if (stretchRule != null && stretchRule.mode == "tiled")
                image.type = Image.Type.Tiled;
            else
                image.type = Image.Type.Simple;
            image.fillCenter = true;
        }

        private static void ApplyButtonSpriteState(Button button, CocosUiNode node, CocosUiSpriteResourceIndex resourceIndex)
        {
            CocosNodeResources resources = node.resources;
            if (resources == null)
                return;

            Sprite pressed = HasCapInsets(resources.pressedCapInsets)
                ? resourceIndex.ResolveSprite(resources.pressed, resources.pressedCapInsets)
                : resourceIndex.ResolveSprite(resources.pressed);
            Sprite disabled = HasCapInsets(resources.disabledCapInsets)
                ? resourceIndex.ResolveSprite(resources.disabled, resources.disabledCapInsets)
                : resourceIndex.ResolveSprite(resources.disabled);
            if (pressed == null && disabled == null)
                return;

            SpriteState state = button.spriteState;
            if (pressed != null)
            {
                state.highlightedSprite = pressed;
                state.pressedSprite = pressed;
            }
            if (disabled != null)
                state.disabledSprite = disabled;

            button.spriteState = state;
            button.transition = Selectable.Transition.SpriteSwap;
        }

        private static void AddText(GameObject go, CocosUiNode node, Font sourceFont)
        {
            Text text = go.AddComponent<Text>();
            if (sourceFont != null) text.font = sourceFont;
            text.text = !string.IsNullOrEmpty(node.stringValue) ? node.stringValue : node.titleText;
            text.raycastTarget = false;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = ToUnityColor(node);
            text.fontSize = Mathf.Max(12, Mathf.RoundToInt(node.contentSize.h));
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 8;
            text.resizeTextMaxSize = Mathf.Max(12, text.fontSize);

            bool fitWidth = node.contentSize.w <= 0.01f;
            bool fitHeight = node.contentSize.h <= 0.01f;
            if (fitWidth || fitHeight)
            {
                ContentSizeFitter fitter = go.AddComponent<ContentSizeFitter>();
                fitter.horizontalFit = fitWidth
                    ? ContentSizeFitter.FitMode.PreferredSize
                    : ContentSizeFitter.FitMode.Unconstrained;
                fitter.verticalFit = fitHeight
                    ? ContentSizeFitter.FitMode.PreferredSize
                    : ContentSizeFitter.FitMode.Unconstrained;
            }
        }

        private static Color ToUnityColor(CocosUiNode node)
        {
            return new Color(
                node.color.r / 255f,
                node.color.g / 255f,
                node.color.b / 255f,
                node.opacity / 255f);
        }

        private static CocosRendererResource GetRenderer(CocosUiNode node)
        {
            return node.resources != null ? node.resources.renderer : null;
        }

        private static CocosRendererResource GetButtonNormal(CocosUiNode node)
        {
            if (node.resources == null)
                return null;
            return node.resources.normal ?? node.resources.renderer;
        }

        private static CocosRect GetCapInsets(CocosUiNode node)
        {
            return node.resources != null ? node.resources.capInsets : default(CocosRect);
        }

        private static CocosRect GetButtonNormalCapInsets(CocosUiNode node)
        {
            return node.resources != null ? node.resources.normalCapInsets : default(CocosRect);
        }

        private static bool IsScale9(CocosUiNode node)
        {
            return node.resources != null && node.resources.scale9Enabled;
        }

        private static bool HasCapInsets(CocosRect rect)
        {
            return rect.w > 0f && rect.h > 0f;
        }

        private static bool HasAnyButtonCapInsets(CocosUiNode node)
        {
            if (node.resources == null || !node.resources.scale9Enabled)
                return false;
            return HasCapInsets(node.resources.normalCapInsets) ||
                   HasCapInsets(node.resources.pressedCapInsets) ||
                   HasCapInsets(node.resources.disabledCapInsets);
        }

        private static void CollectReferences(Transform t, List<CocosNodeReference> refs)
        {
            CocosNodeMetadata metadata = t.GetComponent<CocosNodeMetadata>();
            if (metadata != null)
            {
                refs.Add(new CocosNodeReference
                {
                    path = metadata.path,
                    className = metadata.className,
                    tag = metadata.tag,
                    actionTag = metadata.actionTag,
                    target = t.gameObject
                });
            }

            for (int i = 0; i < t.childCount; i++)
                CollectReferences(t.GetChild(i), refs);
        }
    }
}
