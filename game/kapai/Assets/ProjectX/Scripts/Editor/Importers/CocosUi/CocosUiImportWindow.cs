using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public sealed class CocosUiImportWindow : EditorWindow
    {
        private const string DefaultPrefabDir = "Assets/ProjectX/GeneratedPrefabs/CocosUi";

        private string dumpJsonPath = DefaultDumpDir;
        private string prefabPath = DefaultPrefabDir + "/csd_BagLayer.prefab";

        private static string DefaultDumpDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Dumps"));

        [MenuItem("ProjectX/Cocos UI Importer V2/Open Window")]
        public static void Open()
        {
            GetWindow<CocosUiImportWindow>("Cocos UI Importer V2");
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Build First Batch Prefabs")]
        public static void BuildFirstBatchPrefabs()
        {
            BuildAllPrefabs(DefaultDumpDir, DefaultPrefabDir);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Runtime Dump JSON Or Folder", EditorStyles.boldLabel);
            dumpJsonPath = EditorGUILayout.TextField(dumpJsonPath);
            if (GUILayout.Button("Select Dump JSON"))
            {
                string selected = EditorUtility.OpenFilePanel("Select Cocos UI Dump", DefaultDumpDir, "json");
                if (!string.IsNullOrEmpty(selected))
                    dumpJsonPath = selected;
            }
            if (GUILayout.Button("Select Dump Folder"))
            {
                string selected = EditorUtility.OpenFolderPanel("Select Cocos UI Dump Folder", DefaultDumpDir, "");
                if (!string.IsNullOrEmpty(selected))
                    dumpJsonPath = selected;
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Output Prefab", EditorStyles.boldLabel);
            prefabPath = EditorGUILayout.TextField(prefabPath);

            EditorGUILayout.Space(12);
            if (GUILayout.Button("Build Single Prefab From Dump"))
                BuildSinglePrefab(dumpJsonPath, prefabPath);

            if (GUILayout.Button("Build All Prefabs In Folder"))
                BuildAllPrefabs(dumpJsonPath, DefaultPrefabDir);
        }

        public static void BuildAllPrefabs(string dumpDir, string outputDir)
        {
            if (!Directory.Exists(dumpDir))
            {
                EditorUtility.DisplayDialog("Cocos UI Importer", "Dump folder not found:\n" + dumpDir, "OK");
                return;
            }

            Directory.CreateDirectory(outputDir);
            string[] files = Directory.GetFiles(dumpDir, "ui_dump_*.json", SearchOption.TopDirectoryOnly);
            List<CocosUiDump> dumps = new List<CocosUiDump>();
            foreach (string file in files)
            {
                CocosUiDump dump = LoadDump(file);
                if (dump != null && dump.root != null)
                    dumps.Add(dump);
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            CocosUiSpriteResourceIndex resourceIndex = CocosUiSpriteResourceIndex.LoadDefault();
            CocosUiSpriteImportSettings.ConfigureGeneratedSprites(resourceIndex, null);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            int count = 0;
            foreach (CocosUiDump dump in dumps)
            {
                string name = SanitizePrefabName(dump.source);
                SavePrefab(dump, Path.Combine(outputDir, name + ".prefab").Replace("\\", "/"), resourceIndex);
                count++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Cocos UI Importer: built {count} prefabs into {outputDir}");
        }

        private static void BuildSinglePrefab(string dumpPath, string outputPath)
        {
            if (!File.Exists(dumpPath))
            {
                EditorUtility.DisplayDialog("Cocos UI Importer", "Dump JSON not found:\n" + dumpPath, "OK");
                return;
            }

            CocosUiDump dump = LoadDump(dumpPath);
            if (dump == null || dump.root == null)
            {
                EditorUtility.DisplayDialog("Cocos UI Importer", "Invalid dump JSON:\n" + dumpPath, "OK");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            CocosUiSpriteResourceIndex resourceIndex = CocosUiSpriteResourceIndex.LoadDefault();
            CocosUiSpriteImportSettings.ConfigureGeneratedSprites(resourceIndex, null);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            SavePrefab(dump, outputPath, resourceIndex);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static CocosUiDump LoadDump(string path)
        {
            return CocosUiDumpLoader.Load(path);
        }

        private static void SavePrefab(CocosUiDump dump, string outputPath, CocosUiSpriteResourceIndex resourceIndex)
        {
            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            GameObject prefabRoot = CocosUiPrefabBuilder.Build(dump, resourceIndex);
            PrefabUtility.SaveAsPrefabAsset(prefabRoot, outputPath);
            DestroyImmediate(prefabRoot);
        }

        private static string SanitizePrefabName(string source)
        {
            string value = string.IsNullOrEmpty(source) ? "CocosUi" : source;
            value = value.Replace(".csb", "");
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return value.Replace("/", "_").Replace("\\", "_");
        }
    }
}
