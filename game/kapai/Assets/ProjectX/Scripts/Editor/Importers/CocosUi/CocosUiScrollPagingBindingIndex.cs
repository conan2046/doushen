using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using ProjectX.Migration;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    [Serializable]
    public sealed class CocosUiScrollPagingManifest
    {
        public string generatedAtUtc;
        public string nativeRunId;
        public int expectedContainers;
        public int provenContainers;
        public int excludedContainers;
        public int listViews;
        public int scrollViews;
        public int pageViews;
        public int luaCsbReferenceEntries;
        public int luaNodeReferenceEntries;
        public int completeSameFileLuaChains;
        public List<CocosUiScrollPagingEntry> entries = new List<CocosUiScrollPagingEntry>();
        public List<CocosUiScrollPagingFailure> failures = new List<CocosUiScrollPagingFailure>();
        public List<CocosUiSourceFileHash> sourceFiles = new List<CocosUiSourceFileHash>();
    }

    [Serializable]
    public sealed class CocosUiScrollPagingEntry
    {
        public string source;
        public string sourceSha256;
        public string prefabPath;
        public string nodePath;
        public string className;
        public int direction;
        public float viewportWidth;
        public float viewportHeight;
        public float innerWidth;
        public float innerHeight;
        public float initialX;
        public float initialY;
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;
        public bool touchEnabled;
        public bool bounceEnabled;
        public bool inertiaEnabled;
        public bool clippingEnabled;
        public bool scrollBarEnabled;
        public int layoutType;
        public float itemsMargin;
        public int gravity;
        public int itemCount;
        public int currentPageIndex;
        public float customScrollThreshold;
        public bool usingCustomScrollThreshold;
        public string nativeDumpPath;
        public string nativeDumpSha256;
        public List<CocosUiSourceReference> csbLuaReferences = new List<CocosUiSourceReference>();
        public List<CocosUiSourceReference> nodeLuaReferences = new List<CocosUiSourceReference>();
        public List<CocosUiSourceReference> completeLuaChainReferences = new List<CocosUiSourceReference>();
    }

    [Serializable]
    public sealed class CocosUiScrollPagingFailure
    {
        public string prefabPath;
        public string nodePath;
        public string source;
        public string reason;
    }

    [Serializable]
    public sealed class CocosUiSourceReference
    {
        public string file;
        public int line;
        public string text;
    }

    [Serializable]
    public sealed class CocosUiSourceFileHash
    {
        public string file;
        public string sha256;
    }

    public sealed class CocosUiScrollPagingApplyResult
    {
        public int applied;
        public int scrollRects;
        public int pageControllers;
        public readonly List<string> errors = new List<string>();
    }

    public sealed class CocosUiScrollPagingBindingIndex
    {
        public const string AssetPath = "Assets/ProjectX/CocosAssets/Ui/cocos_ui_scroll_paging_native_manifest.json";
        public const string DriverName = "__CocosScrollContentDriver";

        private readonly Dictionary<string, CocosUiScrollPagingEntry> byKey;

        private CocosUiScrollPagingBindingIndex(CocosUiScrollPagingManifest manifest)
        {
            Manifest = manifest ?? new CocosUiScrollPagingManifest();
            byKey = new Dictionary<string, CocosUiScrollPagingEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (CocosUiScrollPagingEntry entry in Manifest.entries)
                byKey[Key(entry.source, entry.nodePath)] = entry;
        }

        public CocosUiScrollPagingManifest Manifest { get; }

        public static CocosUiScrollPagingBindingIndex LoadDefault()
        {
            string fullPath = Path.Combine(Application.dataPath, AssetPath.Substring("Assets/".Length));
            if (!File.Exists(fullPath))
                return new CocosUiScrollPagingBindingIndex(new CocosUiScrollPagingManifest());
            return new CocosUiScrollPagingBindingIndex(
                JsonConvert.DeserializeObject<CocosUiScrollPagingManifest>(File.ReadAllText(fullPath)));
        }

        public CocosUiScrollPagingApplyResult Apply(GameObject root, string source)
        {
            CocosUiScrollPagingApplyResult result = new CocosUiScrollPagingApplyResult();
            if (root == null)
            {
                result.errors.Add("Prefab root is null for " + source + ".");
                return result;
            }

            foreach (CocosNodeMetadata metadata in root.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                CocosUiScrollPagingEntry entry;
                if (!byKey.TryGetValue(Key(source, metadata.path), out entry))
                    continue;
                try
                {
                    ApplyEntry(metadata.gameObject, entry);
                    result.applied++;
                    result.scrollRects++;
                    if (entry.className == "ccui.PageView")
                        result.pageControllers++;
                }
                catch (Exception exception)
                {
                    result.errors.Add(entry.prefabPath + "::" + entry.nodePath + " | " + exception.Message);
                }
            }
            return result;
        }

        private static void ApplyEntry(GameObject target, CocosUiScrollPagingEntry entry)
        {
            RectTransform viewport = target.GetComponent<RectTransform>();
            if (viewport == null)
                throw new InvalidOperationException("RectTransform missing.");

            Image image = target.GetComponent<Image>();
            if (image == null)
            {
                image = target.AddComponent<Image>();
                image.color = new Color(1f, 1f, 1f, 0.001f);
            }
            image.raycastTarget = entry.touchEnabled;
            RectMask2D mask = target.GetComponent<RectMask2D>();
            if (mask == null)
                mask = target.AddComponent<RectMask2D>();
            mask.enabled = entry.clippingEnabled;

            RectTransform driver = viewport.Find(DriverName) as RectTransform;
            if (driver == null)
            {
                GameObject driverObject = new GameObject(DriverName, typeof(RectTransform));
                driverObject.transform.SetParent(viewport, false);
                driver = driverObject.GetComponent<RectTransform>();
            }
            driver.anchorMin = Vector2.zero;
            driver.anchorMax = Vector2.zero;
            driver.pivot = Vector2.zero;
            driver.sizeDelta = new Vector2(entry.innerWidth, entry.innerHeight);
            driver.anchoredPosition = new Vector2(entry.initialX, entry.initialY);
            driver.localScale = Vector3.one;
            driver.localRotation = Quaternion.identity;
            driver.SetAsLastSibling();

            ScrollRect scrollRect = target.GetComponent<ScrollRect>();
            if (scrollRect == null)
                scrollRect = target.AddComponent<ScrollRect>();
            scrollRect.viewport = viewport;
            scrollRect.content = driver;
            scrollRect.horizontal = entry.direction == 2 || entry.direction == 3;
            scrollRect.vertical = entry.direction == 1 || entry.direction == 3;
            scrollRect.movementType = entry.bounceEnabled ? ScrollRect.MovementType.Elastic : ScrollRect.MovementType.Clamped;
            scrollRect.inertia = entry.inertiaEnabled;
            scrollRect.horizontalScrollbar = null;
            scrollRect.verticalScrollbar = null;

            CocosUiScrollProxy proxy = target.GetComponent<CocosUiScrollProxy>();
            if (proxy == null)
                proxy = target.AddComponent<CocosUiScrollProxy>();
            proxy.Configure(
                scrollRect,
                driver,
                entry.source,
                entry.nodePath,
                entry.className,
                entry.direction,
                new Vector2(entry.viewportWidth, entry.viewportHeight),
                new Vector2(entry.innerWidth, entry.innerHeight),
                new Vector2(entry.initialX, entry.initialY),
                new Vector2(entry.minX, entry.minY),
                new Vector2(entry.maxX, entry.maxY),
                entry.bounceEnabled,
                entry.inertiaEnabled);

            CocosUiPageController pageController = target.GetComponent<CocosUiPageController>();
            if (entry.className == "ccui.PageView")
            {
                if (pageController == null)
                    pageController = target.AddComponent<CocosUiPageController>();
                pageController.Configure(proxy, entry.currentPageIndex, entry.itemCount, entry.direction);
            }
            else if (pageController != null)
            {
                UnityEngine.Object.DestroyImmediate(pageController, true);
            }
        }

        private static string Key(string source, string path)
        {
            return (source ?? string.Empty).Replace('\\', '/') + "::" + (path ?? string.Empty);
        }
    }
}
