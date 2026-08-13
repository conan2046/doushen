using System.Collections.Generic;
using System.IO;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiCommonPrefabBuilder
    {
        public const string CommonPrefabDir = "Assets/ProjectX/GeneratedPrefabs/Common";
        public const string FirstClassFramePath = CommonPrefabDir + "/FirstClassFrame.prefab";
        public const string TopCurrencyBarPath = CommonPrefabDir + "/TopCurrencyBar.prefab";
        private const string SourcePrefabPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_OneLevelLayer.prefab";
        private const string SourceCsb = "csd/OneLevelLayer.csb";
        private const string CurrencyNodePath = "Layer/GoldCheck";

        [MenuItem("ProjectX/Cocos UI Importer V2/Build Common First-Class Prefabs")]
        public static void BuildCommonPrefabs()
        {
            GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePrefabPath);
            if (source == null)
            {
                Debug.LogError("Cocos UI Importer: source prefab missing: " + SourcePrefabPath);
                return;
            }

            Directory.CreateDirectory(CommonPrefabDir);
            CocosNodeMetadata currencySource = FindByPath(source, CurrencyNodePath);
            if (currencySource == null)
            {
                Debug.LogError("Cocos UI Importer: GoldCheck node missing from " + SourcePrefabPath);
                return;
            }

            GameObject currency = Object.Instantiate(currencySource.gameObject);
            currency.name = "TopCurrencyBar";
            RectTransform currencyRect = currency.transform as RectTransform;
            currencyRect.SetParent(null, false);
            currencyRect.anchorMin = Vector2.one;
            currencyRect.anchorMax = Vector2.one;
            currencyRect.pivot = Vector2.one;
            currencyRect.anchoredPosition = Vector2.zero;
            RebuildBinding(currency, SourceCsb + "#GoldCheck");
            PrefabUtility.SaveAsPrefabAsset(currency, TopCurrencyBarPath);
            Object.DestroyImmediate(currency);

            GameObject frame = Object.Instantiate(source);
            frame.name = "FirstClassFrame";
            CocosNodeMetadata frameCurrency = FindByPath(frame, CurrencyNodePath);
            if (frameCurrency != null)
                Object.DestroyImmediate(frameCurrency.gameObject);
            RebuildBinding(frame, SourceCsb + "#Frame");
            PrefabUtility.SaveAsPrefabAsset(frame, FirstClassFramePath);
            Object.DestroyImmediate(frame);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Cocos UI Importer: built common prefabs: " + FirstClassFramePath + ", " + TopCurrencyBarPath);
        }

        private static CocosNodeMetadata FindByPath(GameObject root, string path)
        {
            foreach (CocosNodeMetadata metadata in root.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                if (metadata.path == path)
                    return metadata;
            }
            return null;
        }

        private static void RebuildBinding(GameObject root, string source)
        {
            CocosUiBinding binding = root.GetComponent<CocosUiBinding>();
            if (binding == null)
                binding = root.AddComponent<CocosUiBinding>();

            List<CocosNodeReference> references = new List<CocosNodeReference>();
            foreach (CocosNodeMetadata metadata in root.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                references.Add(new CocosNodeReference
                {
                    path = metadata.path,
                    className = metadata.className,
                    tag = metadata.tag,
                    actionTag = metadata.actionTag,
                    target = metadata.gameObject
                });
            }
            binding.Initialize(source, references);
        }
    }
}
