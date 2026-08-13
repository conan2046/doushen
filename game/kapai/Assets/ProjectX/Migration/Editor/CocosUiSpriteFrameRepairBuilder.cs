using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiSpriteFrameRepairBuilder
    {
        private const string PrefabDir = "Assets/ProjectX/GeneratedPrefabs/CocosUi";

        private static string DumpDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Dumps"));

        private static string OutputDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/SpriteFrameRepair"));

        [MenuItem("ProjectX/Cocos UI Importer V2/Repair Atlas SpriteFrame Bindings")]
        public static void Repair()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            CocosUiSpriteResourceIndex index = CocosUiSpriteResourceIndex.LoadDefault();
            CocosUiSpriteImportSettings.ConfigureGeneratedSprites(index, null);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var report = new RepairReport
            {
                generatedAt = DateTimeOffset.Now.ToString("o"),
                dumpDirectory = DumpDir,
                prefabDirectory = PrefabDir
            };
            var assetPaths = new HashSet<string>(StringComparer.Ordinal);

            foreach (string dumpPath in Directory.GetFiles(DumpDir, "ui_dump_*.json", SearchOption.TopDirectoryOnly))
            {
                CocosUiDump dump = CocosUiDumpLoader.Load(dumpPath);
                if (dump == null || dump.root == null)
                    continue;

                report.dumpCount++;
                string prefabPath = PrefabDir + "/" + SanitizePrefabName(dump.source) + ".prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
                {
                    report.errors.Add("Prefab missing: " + prefabPath);
                    continue;
                }

                GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
                try
                {
                    report.reboundImageNodes += CocosUiPrefabBuilder.RebindSprites(root, dump, index);
                    ValidateNode(dump.root, index, report, assetPaths);
                    PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                    report.prefabCount++;
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            report.uniqueSpriteAssets = assetPaths.Count;
            report.success = report.errors.Count == 0 &&
                             report.framedReferences > 0 &&
                             report.resolvedFramedReferences == report.framedReferences;
            Directory.CreateDirectory(OutputDir);
            string reportPath = Path.Combine(OutputDir, "cocos_ui_sprite_frame_repair_build_report.json");
            File.WriteAllText(reportPath, JsonUtility.ToJson(report, true));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string summary = "Cocos UI SpriteFrame repair: prefabs=" + report.prefabCount + "/" + report.dumpCount +
                             ", framed=" + report.resolvedFramedReferences + "/" + report.framedReferences +
                             ", assets=" + report.uniqueSpriteAssets + ", errors=" + report.errors.Count +
                             ". Report: " + reportPath;
            if (report.success)
                Debug.Log(summary);
            else
                Debug.LogError(summary);
        }

        private static void ValidateNode(CocosUiNode node, CocosUiSpriteResourceIndex index,
            RepairReport report, HashSet<string> assetPaths)
        {
            if (node == null)
                return;
            CocosNodeResources resources = node.resources;
            if (resources != null)
            {
                ValidateRenderer(node.path, resources.renderer, resources.scale9Enabled ? resources.capInsets : default(CocosRect), index, report, assetPaths);
                ValidateRenderer(node.path + "#normal", resources.normal, resources.normalCapInsets, index, report, assetPaths);
                ValidateRenderer(node.path + "#pressed", resources.pressed, resources.pressedCapInsets, index, report, assetPaths);
                ValidateRenderer(node.path + "#disabled", resources.disabled, resources.disabledCapInsets, index, report, assetPaths);
            }

            if (node.children != null)
            {
                foreach (CocosUiNode child in node.children)
                    ValidateNode(child, index, report, assetPaths);
            }
        }

        private static void ValidateRenderer(string nodePath, CocosRendererResource renderer, CocosRect capInsets,
            CocosUiSpriteResourceIndex index, RepairReport report, HashSet<string> assetPaths)
        {
            if (renderer == null || renderer.spriteFrame == null ||
                renderer.spriteFrame.rect.w <= 0f || renderer.spriteFrame.rect.h <= 0f)
                return;

            report.framedReferences++;
            Sprite sprite = capInsets.w > 0f && capInsets.h > 0f
                ? index.ResolveSprite(renderer, capInsets)
                : index.ResolveSprite(renderer);
            if (sprite == null)
            {
                report.errors.Add("SpriteFrame unresolved: " + nodePath);
                return;
            }

            string assetPath = AssetDatabase.GetAssetPath(sprite).Replace('\\', '/');
            if (assetPath.Contains("/Textures/") && !CocosUiSpriteResourceIndex.IsDirectFullTextureFrame(renderer))
            {
                report.errors.Add("Atlas texture fallback is forbidden: " + nodePath + " -> " + assetPath);
                return;
            }

            float expectedWidth = renderer.spriteFrame.originalSize.w;
            float expectedHeight = renderer.spriteFrame.originalSize.h;
            if (expectedWidth > 0f && expectedHeight > 0f &&
                (!Mathf.Approximately(sprite.rect.width, expectedWidth) ||
                 !Mathf.Approximately(sprite.rect.height, expectedHeight)))
            {
                report.errors.Add("SpriteFrame size mismatch: " + nodePath + " expected=" +
                                  expectedWidth + "x" + expectedHeight + " actual=" +
                                  sprite.rect.width + "x" + sprite.rect.height);
                return;
            }

            assetPaths.Add(assetPath);
            report.resolvedFramedReferences++;
        }

        private static string SanitizePrefabName(string source)
        {
            string value = string.IsNullOrEmpty(source) ? "CocosUi" : source.Replace(".csb", "");
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value.Replace("/", "_").Replace("\\", "_");
        }

        [Serializable]
        private sealed class RepairReport
        {
            public string generatedAt;
            public string dumpDirectory;
            public string prefabDirectory;
            public bool success;
            public int dumpCount;
            public int prefabCount;
            public int reboundImageNodes;
            public int framedReferences;
            public int resolvedFramedReferences;
            public int uniqueSpriteAssets;
            public List<string> errors = new List<string>();
        }
    }
}
