using System.IO;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public sealed class CocosUiImportWindow : EditorWindow
    {
        private string dumpJsonPath = "../Generated/CocosUi/Dumps/BagLayer.json";
        private string prefabPath = "Assets/ProjectX/GeneratedPrefabs/BagLayer.prefab";

        [MenuItem("ProjectX/Cocos UI Importer V2")]
        public static void Open()
        {
            GetWindow<CocosUiImportWindow>("Cocos UI Importer V2");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Runtime Dump JSON", EditorStyles.boldLabel);
            dumpJsonPath = EditorGUILayout.TextField(dumpJsonPath);
            if (GUILayout.Button("Select Dump JSON"))
            {
                string selected = EditorUtility.OpenFilePanel("Select Cocos UI Dump", "", "json");
                if (!string.IsNullOrEmpty(selected))
                    dumpJsonPath = selected;
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Output Prefab", EditorStyles.boldLabel);
            prefabPath = EditorGUILayout.TextField(prefabPath);

            EditorGUILayout.Space(12);
            if (GUILayout.Button("Build Prefab From Dump"))
                BuildPrefab();
        }

        private void BuildPrefab()
        {
            if (!File.Exists(dumpJsonPath))
            {
                EditorUtility.DisplayDialog("Cocos UI Importer", "Dump JSON not found.", "OK");
                return;
            }

            string json = File.ReadAllText(dumpJsonPath);
            CocosUiDump dump = JsonUtility.FromJson<CocosUiDump>(json);
            if (dump == null || dump.root == null)
            {
                EditorUtility.DisplayDialog("Cocos UI Importer", "Invalid dump JSON.", "OK");
                return;
            }

            GameObject prefabRoot = CocosUiPrefabBuilder.Build(dump);
            string dir = Path.GetDirectoryName(prefabPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
            DestroyImmediate(prefabRoot);
            AssetDatabase.Refresh();
        }
    }
}
