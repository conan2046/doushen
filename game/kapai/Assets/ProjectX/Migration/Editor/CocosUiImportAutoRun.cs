using System.IO;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    [InitializeOnLoad]
    public static class CocosUiImportAutoRun
    {
        private static readonly string MarkerPath =
            Path.GetFullPath(Path.Combine(Application.dataPath, "../CocosUiImport.autorun"));

        static CocosUiImportAutoRun()
        {
            EditorApplication.delayCall += RunIfRequested;
        }

        private static void RunIfRequested()
        {
            if (!File.Exists(MarkerPath))
                return;

            try
            {
                CocosUiImportWindow.BuildFirstBatchPrefabs();
                Debug.Log("Cocos UI Importer: autorun completed.");
            }
            finally
            {
                File.Delete(MarkerPath);
            }
        }
    }
}
