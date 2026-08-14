using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXRole03PlayerAcceptanceBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXOriginalRoleGame.unity";
        private const string TemporaryScenePath = "Assets/ProjectX/Migration/Scenes/__Role03PlayerAcceptanceBuild.unity";

        [MenuItem("ProjectX/Migration/Build Role03 Player Acceptance")]
        private static void Build()
        {
            if (EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("当前场景存在未保存修改；Role03构建拒绝切换场景。");
            string output = Path.GetFullPath(Path.Combine(Application.dataPath,
                "..", "..", "..", ".local", "Role03Acceptance", "Player", "ProjectXRole03.exe"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            SceneSetup[] setup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                Scene source = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var go = new GameObject("ProjectXRole03PlayerAcceptance");
                go.AddComponent<ProjectXRole03PlayerAcceptance>()
                    .ConfigureSerializedMarker("projectx-role03-player-acceptance-v1");
                if (!EditorSceneManager.SaveScene(source, TemporaryScenePath, true))
                    throw new InvalidOperationException("Role03临时验收场景保存失败。");
                AssetDatabase.ImportAsset(TemporaryScenePath, ImportAssetOptions.ForceSynchronousImport);
                Scene buildScene = EditorSceneManager.OpenScene(TemporaryScenePath, OpenSceneMode.Single);
                if (UnityEngine.Object.FindObjectsOfType<ProjectXRole03PlayerAcceptance>(true).Length != 1)
                    throw new InvalidOperationException("Role03验收组件序列化数量不是1。");
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { TemporaryScenePath },
                    locationPathName = output,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.StrictMode,
                });
                if (report.summary.result != BuildResult.Succeeded ||
                    (report.summary.options & BuildOptions.Development) != 0)
                    throw new InvalidOperationException("Role03非Development Player构建失败：" + report.summary.result);
                Debug.Log("[Role03] non-Development Player build-only passed: " + output);
            }
            finally
            {
                EditorSceneManager.RestoreSceneManagerSetup(setup);
                AssetDatabase.DeleteAsset(TemporaryScenePath);
            }
        }
    }
}
