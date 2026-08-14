using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXRole02PlayerAcceptanceBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXOriginalRoleGame.unity";
        private const string TemporaryScenePath = "Assets/ProjectX/Migration/Scenes/__Role02PlayerAcceptanceBuild.unity";
        private const string SerializedMarker = "projectx-role02-player-acceptance-v2";

        [Serializable]
        private sealed class BuildEvidence
        {
            public string generatedAtUtc;
            public string sourceScene;
            public string buildScene;
            public string serializedMarker;
            public int serializedAcceptanceComponents;
            public string result;
            public bool developmentBuild;
            public int totalWarnings;
            public int totalErrors;
            public ulong totalSize;
            public string playerPath;
            public string playerSha256;
            public string level0Sha256;
        }

        [MenuItem("ProjectX/Migration/Build Role02 Player Acceptance")]
        private static void Build()
        {
            if (EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("当前场景存在未保存修改；Role02构建拒绝切换场景，避免覆盖用户现场。");

            string output = Path.GetFullPath(Path.Combine(Application.dataPath,
                "..", "..", "..", ".local", "Role02Acceptance", "Player", "ProjectXRole02.exe"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            SceneSetup[] originalSetup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                Scene source = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var acceptanceObject = new GameObject("ProjectXRole02PlayerAcceptance");
                ProjectXRole02PlayerAcceptance acceptance = acceptanceObject.AddComponent<ProjectXRole02PlayerAcceptance>();
                acceptance.ConfigureSerializedMarker(SerializedMarker);
                if (!EditorSceneManager.SaveScene(source, TemporaryScenePath, true))
                    throw new InvalidOperationException("Role02临时验收场景保存失败。");
                AssetDatabase.ImportAsset(TemporaryScenePath, ImportAssetOptions.ForceSynchronousImport);

                Scene buildScene = EditorSceneManager.OpenScene(TemporaryScenePath, OpenSceneMode.Single);
                ProjectXRole02PlayerAcceptance[] serialized = UnityEngine.Object.FindObjectsOfType<ProjectXRole02PlayerAcceptance>(true);
                if (serialized.Length != 1)
                    throw new InvalidOperationException("Role02临时验收场景必须且只能序列化一个验收组件，实际=" + serialized.Length);

                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { TemporaryScenePath },
                    locationPathName = output,
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.StrictMode,
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException("Role02 Player build failed: " + report.summary.result);
                if ((report.summary.options & BuildOptions.Development) != 0)
                    throw new InvalidOperationException("Role02 Player build unexpectedly enabled Development mode.");

                string level0 = Path.Combine(Path.GetDirectoryName(output), "ProjectXRole02_Data", "level0");
                var evidence = new BuildEvidence
                {
                    generatedAtUtc = DateTime.UtcNow.ToString("O"),
                    sourceScene = ScenePath,
                    buildScene = TemporaryScenePath,
                    serializedMarker = SerializedMarker,
                    serializedAcceptanceComponents = serialized.Length,
                    result = report.summary.result.ToString(),
                    developmentBuild = (report.summary.options & BuildOptions.Development) != 0,
                    totalWarnings = report.summary.totalWarnings,
                    totalErrors = report.summary.totalErrors,
                    totalSize = report.summary.totalSize,
                    playerPath = output,
                    playerSha256 = Sha(output),
                    level0Sha256 = Sha(level0),
                };
                string evidencePath = Path.GetFullPath(Path.Combine(Application.dataPath,
                    "..", "..", "..", "Generated", "OriginalRoleUi", "Role02", "role02_player_build_report.json"));
                Directory.CreateDirectory(Path.GetDirectoryName(evidencePath));
                File.WriteAllText(evidencePath, JsonUtility.ToJson(evidence, true));
                Debug.Log("[Role02] non-Development Player build-only passed: " + output);
            }
            finally
            {
                EditorSceneManager.RestoreSceneManagerSetup(originalSetup);
                AssetDatabase.DeleteAsset(TemporaryScenePath);
            }
        }

        private static string Sha(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var hash = System.Security.Cryptography.SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
