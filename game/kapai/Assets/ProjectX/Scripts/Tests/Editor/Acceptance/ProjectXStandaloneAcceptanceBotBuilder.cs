using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public static class ProjectXStandaloneAcceptanceBotBuilder
    {
        private const string RegistryAssetPath = "Assets/ProjectX/CocosAssets/UiMapping/CocosUiAuthoritativeRegistry.asset";
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/ProjectXStandaloneAcceptanceBot.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/ProjectXStandaloneAcceptanceBot.prefab";

        [Serializable] private sealed class Artifact
        {
            public string path;
            public long size;
            public string sha256;
        }

        [Serializable] private sealed class BotBuildReport
        {
            public string schemaVersion = "projectx-standalone-acceptance-bot-build-v1";
            public string generatedAtUtc;
            public bool success;
            public string unityVersion;
            public string buildTarget;
            public string scenePath = ScenePath;
            public string prefabPath = PrefabPath;
            public string buildDirectory;
            public string executablePath;
            public string buildResult;
            public bool developmentBuild;
            public bool networkPermissionExpected;
            public ulong totalSize;
            public int totalWarnings;
            public int actionableWarnings;
            public List<string> transportWarnings = new List<string>();
            public int totalErrors;
            public int playerArtifactCount;
            public string playerArtifactManifestSha256;
            public string sourceSelfTestBotSha256;
            public string sourceCoverageSha256;
            public string sourceAuditSha256;
            public string contractReportSha256;
            public string botRegistrySha256;
            public string botScenarioLuaSha256;
            public string botRuntimeSha256;
            public string botBridgeSha256;
            public string botActionSha256;
            public string projectXLuaRuntimeSha256;
            public string dataServiceSha256;
            public string catalogSha256;
            public List<Artifact> criticalArtifacts = new List<Artifact>();
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        [MenuItem("ProjectX/Standalone Acceptance Bot/Build M3 Player Bot")]
        public static void Build()
        {
            var report = new BotBuildReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                unityVersion = Application.unityVersion,
                buildTarget = BuildTarget.StandaloneWindows64.ToString(),
            };
            CocosUiAuthoritativeRegistry registry = AssetDatabase.LoadAssetAtPath<CocosUiAuthoritativeRegistry>(RegistryAssetPath);
            if (registry == null || registry.Entries.Count != 232) report.errors.Add("Authoritative UI registry missing or changed.");
            BindEvidence(report);
            if (report.errors.Count == 0) BuildScene(registry);
            if (report.errors.Count == 0) BuildPlayerOnly(report);
            report.success = report.errors.Count == 0 && report.totalErrors == 0 && report.actionableWarnings == 0 && report.playerArtifactCount > 0;
            string output = UnityRootPath("Generated/AcceptanceBot/standalone-dev-m3");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "player_build_report.json"), JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (!report.success) throw new InvalidOperationException(string.Join(" | ", report.errors));
            Debug.Log("M3 Standalone Acceptance Bot Build-only passed: artifacts=" + report.playerArtifactCount +
                ", actionable warnings=0, transport warnings=" + report.transportWarnings.Count + ", errors=0; Player was not launched.");
        }

        private static void BindEvidence(BotBuildReport report)
        {
            string sourceBot = WorkspacePath("client/ProjectX/src/Logic/SelfTestBot.lua");
            string sourceCoverage = WorkspacePath("client/ProjectX/src/Logic/modules_coverage.lua");
            string sourceAudit = UnityRootPath("Generated/AcceptanceBot/standalone-dev-m3/source_audit_report.json");
            string contract = UnityRootPath("Generated/AcceptanceBot/standalone-dev-m3/contract_report.json");
            string registry = AssetPath("StreamingAssets/ProjectX/AcceptanceBot/registry.json");
            string scenario = AssetPath("ProjectX/Lua/Resources/ProjectXLua/Acceptance/standalone_bot_login_profile.lua.txt");
            string runtime = AssetPath("ProjectX/Migration/Runtime/ProjectXStandaloneAcceptanceBot.cs");
            string bridge = AssetPath("ProjectX/Migration/Runtime/ProjectXStandaloneAcceptanceBotBridge.cs");
            string action = AssetPath("ProjectX/Migration/Runtime/ProjectXStandaloneAcceptanceBotAction.cs");
            string luaRuntime = AssetPath("ProjectX/Migration/Runtime/ProjectXLuaRuntime.cs");
            string dataService = AssetPath("ProjectX/Migration/Runtime/ProjectXStandaloneDataService.cs");
            string equipmentService = AssetPath("ProjectX/Migration/Runtime/ProjectXStandalonePetEquipmentService.cs");
            string catalog = AssetPath("StreamingAssets/ProjectX/Data/standalone-dev/catalog.json");
            foreach (string path in new[] { sourceBot, sourceCoverage, sourceAudit, contract, registry, scenario, runtime, bridge, action, luaRuntime, dataService, equipmentService, catalog })
                if (!File.Exists(path)) report.errors.Add("Bot build evidence missing: " + path);
            if (report.errors.Count != 0) return;
            report.sourceSelfTestBotSha256 = Sha256(sourceBot);
            report.sourceCoverageSha256 = Sha256(sourceCoverage);
            report.sourceAuditSha256 = Sha256(sourceAudit);
            report.contractReportSha256 = Sha256(contract);
            report.botRegistrySha256 = Sha256(registry);
            report.botScenarioLuaSha256 = Sha256(scenario);
            report.botRuntimeSha256 = Sha256(runtime);
            report.botBridgeSha256 = Sha256(bridge);
            report.botActionSha256 = Sha256(action);
            report.projectXLuaRuntimeSha256 = Sha256(luaRuntime);
            report.dataServiceSha256 = Sha256(dataService);
            report.catalogSha256 = Sha256(catalog);
        }

        private static void BuildPlayerOnly(BotBuildReport report)
        {
            string buildsRoot = UnityRootPath(".local/Builds");
            string buildDirectory = Path.Combine(buildsRoot, "standalone-dev-m3-bot");
            string resolvedRoot = Path.GetFullPath(buildsRoot) + Path.DirectorySeparatorChar;
            string resolvedBuild = Path.GetFullPath(buildDirectory);
            if (!resolvedBuild.StartsWith(resolvedRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Bot build directory escaped .local/Builds.");
            if (Directory.Exists(resolvedBuild)) Directory.Delete(resolvedBuild, true);
            Directory.CreateDirectory(buildDirectory);
            string executable = Path.Combine(buildDirectory, "ProjectXStandaloneAcceptanceBot.exe");
            BuildReport unityReport = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = executable,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.StrictMode,
            });
            BuildSummary summary = unityReport.summary;
            report.buildDirectory = buildDirectory.Replace('\\', '/');
            report.executablePath = executable.Replace('\\', '/');
            report.buildResult = summary.result.ToString();
            report.totalSize = summary.totalSize;
            report.totalWarnings = summary.totalWarnings;
            report.totalErrors = summary.totalErrors;
            report.developmentBuild = false;
            report.networkPermissionExpected = false;
            if (summary.result != BuildResult.Succeeded) report.errors.Add("BuildPipeline result: " + summary.result);
            foreach (BuildStep step in unityReport.steps)
            foreach (BuildStepMessage message in step.messages)
            {
                if (message.type != LogType.Warning) continue;
                if (message.content.Contains("MCP-FOR-UNITY") && message.content.Contains("WebSocket"))
                    report.transportWarnings.Add(message.content);
                else report.warnings.Add(message.content);
            }
            report.actionableWarnings = report.warnings.Count;
            if (report.actionableWarnings != 0) report.errors.Add("Player build actionable warnings: " + report.actionableWarnings);
            if (summary.totalErrors != 0) report.errors.Add("Player build errors: " + summary.totalErrors);
            if (!File.Exists(executable)) report.errors.Add("Bot Player executable was not produced.");
            if (report.errors.Count != 0) return;

            string[] files = Directory.GetFiles(buildDirectory, "*", SearchOption.AllDirectories)
                .OrderBy(path => Path.GetRelativePath(buildDirectory, path).Replace('\\', '/'), StringComparer.Ordinal)
                .ToArray();
            var manifest = new StringBuilder();
            foreach (string path in files)
            {
                string relative = Path.GetRelativePath(buildDirectory, path).Replace('\\', '/');
                var info = new FileInfo(path);
                manifest.Append(relative).Append('|').Append(info.Length).Append('|').Append(Sha256(path)).Append('\n');
            }
            report.playerArtifactCount = files.Length;
            report.playerArtifactManifestSha256 = ShaBytes(Encoding.UTF8.GetBytes(manifest.ToString()));
            foreach (string relative in new[]
            {
                "ProjectXStandaloneAcceptanceBot.exe",
                "ProjectXStandaloneAcceptanceBot_Data/Managed/Assembly-CSharp.dll",
                "ProjectXStandaloneAcceptanceBot_Data/Plugins/x86_64/xlua.dll",
                "ProjectXStandaloneAcceptanceBot_Data/StreamingAssets/ProjectX/AcceptanceBot/registry.json",
                "ProjectXStandaloneAcceptanceBot_Data/StreamingAssets/ProjectX/Data/standalone-dev/catalog.json",
            })
            {
                string path = Path.Combine(buildDirectory, relative.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(path))
                {
                    report.errors.Add("Critical Bot artifact missing: " + relative);
                    continue;
                }
                var info = new FileInfo(path);
                report.criticalArtifacts.Add(new Artifact { path = relative, size = info.Length, sha256 = Sha256(path) });
            }
        }

        private static void BuildScene(CocosUiAuthoritativeRegistry registry)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 0, -10);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.008f, .018f, .035f);
            new GameObject("Directional Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            GameObject root = new GameObject("ProjectXStandaloneAcceptanceBot", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(CocosUiCompatibilityRuntime), typeof(ProjectXLuaRuntime), typeof(ProjectXStandaloneAcceptanceBot));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1334, 750);
            scaler.matchWidthOrHeight = .5f;
            Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreatePanel(root.transform, "Backdrop", new Vector2(1260, 680), Vector2.zero, new Color(.035f, .065f, .105f, .98f));
            CreateText(root.transform, "M3 STANDALONE ACCEPTANCE BOT", font, 34, new Vector2(0, 275), new Vector2(1150, 55), Color.white);
            Text status = CreateText(root.transform, "WAITING FOR BOT ARGUMENTS", font, 26, new Vector2(0, 205), new Vector2(1150, 50), new Color(1, .78f, .25f));
            Text details = CreateText(root.transform, "Lua serial steps → semantic Action ID → real Unity EventSystem → local service", font, 18,
                new Vector2(0, -220), new Vector2(1150, 85), new Color(.62f, .9f, 1));
            CreatePanel(root.transform, "EquipmentSlicePanel", new Vector2(1040, 92), new Vector2(0, 116), new Color(.055f, .13f, .19f, 1));
            Text hero = CreateText(root.transform, "等待 catalog", font, 18, new Vector2(-380, 116), new Vector2(250, 60), new Color(1, .86f, .45f));
            hero.name = "EquipmentHeroLabel";
            Text slot = CreateText(root.transform, "武器位：未装备", font, 18, new Vector2(0, 116), new Vector2(330, 60), Color.white);
            slot.name = "EquipmentSlotLabel";
            Text bag = CreateText(root.transform, "背包：等待加载", font, 18, new Vector2(355, 116), new Vector2(380, 60), new Color(.45f, .9f, 1));
            bag.name = "EquipmentBagLabel";
            GameObject actionRoot = new GameObject("SemanticActions", typeof(RectTransform));
            actionRoot.transform.SetParent(root.transform, false);
            actionRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(1120, 330);
            actionRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -82);
            string[] actions =
            {
                "snapshot_fixture", "open_profile", "save_revision", "reload_profile",
                "assert_identity", "load_restart", "restore_fixture", "assert_residual_zero",
                "snapshot_equipment_fixture", "open_equipment_bag", "equip_selected_item", "assert_equipped",
                "persist_equipment_state", "load_equipment_restart", "unequip_selected_item", "assert_unequipped",
                "restore_equipment_fixture", "assert_equipment_residual_zero",
            };
            for (int index = 0; index < actions.Length; index++)
            {
                int column = index % 6;
                int row = index / 6;
                CreateActionButton(actionRoot.transform, actions[index], font,
                    new Vector2(-455 + column * 182, 105 - row * 78));
            }
            CreateText(root.transform, "SAFE MODE | LEGAL SOURCE IDS | NON-EMPTY STATE | SNAPSHOT / RESTORE", font, 15,
                new Vector2(0, -315), new Vector2(1160, 35), new Color(1, .58f, .34f));
            CocosUiCompatibilityRuntime compatibility = root.GetComponent<CocosUiCompatibilityRuntime>();
            compatibility.Initialize(registry, null);
            ProjectXStandaloneAcceptanceBot host = root.GetComponent<ProjectXStandaloneAcceptanceBot>();
            host.compatibility = compatibility;
            host.luaRuntime = root.GetComponent<ProjectXLuaRuntime>();
            host.actionRoot = actionRoot.transform;
            host.status = status;
            host.details = details;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }

        private static void CreateActionButton(Transform parent, string actionId, Font font, Vector2 position)
        {
            GameObject go = new GameObject("Action_" + actionId, typeof(RectTransform), typeof(Image), typeof(Button), typeof(ProjectXStandaloneAcceptanceBotAction));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(170, 58);
            go.GetComponent<Image>().color = new Color(.08f, .25f, .38f, 1);
            ProjectXStandaloneAcceptanceBotAction action = go.GetComponent<ProjectXStandaloneAcceptanceBotAction>();
            action.actionId = actionId;
            action.button = go.GetComponent<Button>();
            CreateText(go.transform, actionId, font, 11, Vector2.zero, new Vector2(164, 54), Color.white);
        }

        private static void CreatePanel(Transform parent, string name, Vector2 size, Vector2 position, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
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
        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
        private static string ShaBytes(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty);
        }
    }
}
