using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXStandalonePlayerAcceptanceBuilder
    {
        private const string RegistryPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXStandalonePlayerAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXStandalonePlayerAcceptance.prefab";

        [Serializable] private sealed class Artifact
        {
            public string path;
            public long size;
            public string sha256;
        }

        [Serializable] private sealed class PlayerBuildReport
        {
            public string schemaVersion = "projectx-standalone-player-build-report-v1";
            public string generatedAtUtc;
            public bool success;
            public string unityVersion;
            public string buildTarget;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string buildDirectory;
            public string executablePath;
            public string buildResult;
            public ulong totalSize;
            public int totalWarnings;
            public int totalErrors;
            public string sourceManifestSha256;
            public string catalogSha256;
            public string publishedTableSha256;
            public string sourceLuaSha256;
            public string acceptanceLuaSha256;
            public string projectXLuaRuntimeSha256;
            public string dataServiceSha256;
            public string playerBridgeSha256;
            public List<Artifact> playerArtifacts = new List<Artifact>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Standalone Data/Build M2 Player Acceptance")]
        public static void Build()
        {
            var report = new PlayerBuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                unityVersion = Application.unityVersion,
                buildTarget = BuildTarget.StandaloneWindows64.ToString(),
            };
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative UI registry missing or changed.");
            BindSourceArtifacts(report);
            if (report.errors.Count == 0) BuildScene(registry);
            if (report.errors.Count == 0) BuildPlayerOnly(report);
            report.success = report.errors.Count == 0 && report.totalErrors == 0 && report.totalWarnings == 0 && report.playerArtifacts.Count > 0;
            string output = GeneratedPath("DataPipeline/standalone-dev-m2");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "player_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("M2 Player acceptance build passed: artifacts=" + report.playerArtifacts.Count + ", errors=0, warnings=0; Player was not launched.");
        }

        private static void BindSourceArtifacts(PlayerBuildReport report)
        {
            string manifest = UnityRootPath("DataPipeline/SourceManifests/standalone_m2_frozen_sources.json");
            string catalog = Path.Combine(Application.streamingAssetsPath, "ProjectX/Data/standalone-dev/catalog.json");
            string tableDirectory = Path.Combine(Application.streamingAssetsPath, "ProjectX/Data/standalone-dev/tables");
            string sourceLua = WorkspacePath("client/ProjectX/src/Logic/LGameLogic.lua");
            string acceptanceLua = AssetPath("ProjectX/Lua/Resources/ProjectXLua/Acceptance/standalone_player_acceptance.lua.txt");
            string runtime = AssetPath("ProjectX/Migration/Runtime/ProjectXLuaRuntime.cs");
            string dataService = AssetPath("ProjectX/Migration/Runtime/ProjectXStandaloneDataService.cs");
            string playerBridge = AssetPath("ProjectX/Migration/Runtime/ProjectXStandalonePlayerAcceptanceBridge.cs");
            foreach (string path in new[] { manifest, catalog, sourceLua, acceptanceLua, runtime, dataService, playerBridge })
                if (!File.Exists(path)) report.errors.Add("Player build evidence missing: " + path);
            string[] tables = Directory.Exists(tableDirectory) ? Directory.GetFiles(tableDirectory, "*.json") : Array.Empty<string>();
            if (tables.Length != 1) report.errors.Add("Expected exactly one published M2 table, found " + tables.Length + ".");
            if (report.errors.Count != 0) return;
            report.sourceManifestSha256 = Sha256(manifest);
            report.catalogSha256 = Sha256(catalog);
            report.publishedTableSha256 = Sha256(tables[0]);
            report.sourceLuaSha256 = Sha256(sourceLua);
            report.acceptanceLuaSha256 = Sha256(acceptanceLua);
            report.projectXLuaRuntimeSha256 = Sha256(runtime);
            report.dataServiceSha256 = Sha256(dataService);
            report.playerBridgeSha256 = Sha256(playerBridge);
        }

        private static void BuildPlayerOnly(PlayerBuildReport report)
        {
            string buildId = "standalone-dev-m2-player-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            string buildDirectory = UnityRootPath(".local/Builds/" + buildId);
            Directory.CreateDirectory(buildDirectory);
            string executable = Path.Combine(buildDirectory, "ProjectXStandaloneDataAcceptance.exe");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = executable,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development | BuildOptions.StrictMode,
            };
            UnityEditor.Build.Reporting.BuildReport unityReport = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = unityReport.summary;
            report.buildDirectory = buildDirectory.Replace('\\', '/');
            report.executablePath = executable.Replace('\\', '/');
            report.buildResult = summary.result.ToString();
            report.totalSize = summary.totalSize;
            report.totalWarnings = summary.totalWarnings;
            report.totalErrors = summary.totalErrors;
            if (summary.result != BuildResult.Succeeded) report.errors.Add("BuildPipeline result: " + summary.result);
            if (summary.totalWarnings != 0) report.errors.Add("Player build warnings: " + summary.totalWarnings);
            if (summary.totalErrors != 0) report.errors.Add("Player build errors: " + summary.totalErrors);
            if (!File.Exists(executable)) report.errors.Add("Player executable was not produced.");
            if (report.errors.Count != 0) return;
            foreach (string path in Directory.GetFiles(buildDirectory, "*", SearchOption.AllDirectories))
            {
                var info = new FileInfo(path);
                report.playerArtifacts.Add(new Artifact
                {
                    path = Path.GetRelativePath(buildDirectory, path).Replace('\\', '/'),
                    size = info.Length,
                    sha256 = Sha256(path),
                });
            }
            report.playerArtifacts.Sort((a, b) => string.CompareOrdinal(a.path, b.path));
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.012f, .024f, .045f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            GameObject root = new GameObject("ProjectXStandalonePlayerAcceptance", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(ProjectXLuaRuntime), typeof(ProjectXStandalonePlayerAcceptance));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1334, 750);
            scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, new Vector2(1260, 670), new Color(.04f, .07f, .12f, .98f));
            CreateText(root.transform, "M2 PLAYER PROCESS ACCEPTANCE", font, 34, new Vector2(0, 220), new Vector2(1100, 60), Color.white);
            Text status = CreateText(root.transform, "WAITING FOR PHASE ARGUMENT", font, 28, new Vector2(0, 80), new Vector2(1100, 60), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "Build-only artifact. External orchestrator launches phase A then phase B.", font, 20, new Vector2(0, -70), new Vector2(1100, 200), new Color(.6f, .9f, 1));
            CreateText(root.transform, "DATA/PROFILE ACCEPTANCE ONLY | ACTUAL LOGIN UI MIGRATION IS NOT CLAIMED", font, 16, new Vector2(0, -250), new Vector2(1150, 40), new Color(1, .62f, .35f));
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>();
            compatibility.Initialize(registry, null);
            ProjectXStandalonePlayerAcceptance runner = root.GetComponent<ProjectXStandalonePlayerAcceptance>();
            runner.compatibility = compatibility;
            runner.luaRuntime = root.GetComponent<ProjectXLuaRuntime>();
            runner.status = status;
            runner.details = details;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static void CreatePanel(Transform parent, Vector2 size, Color color)
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            go.GetComponent<Image>().color = color;
        }

        private static Text CreateText(Transform parent, string value, Font font, int size, Vector2 position, Vector2 dimensions, Color color)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            return text;
        }

        private static string AssetPath(string relative) => Path.Combine(Application.dataPath, relative.Replace('/', Path.DirectorySeparatorChar));
        private static string UnityRootPath(string relative) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../", relative));
        private static string WorkspacePath(string relative) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../", relative));
        private static string GeneratedPath(string relative) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated", relative));
        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
