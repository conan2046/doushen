using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiSafeReimportPipeline
    {
        private const string RepairReportRelative = "unity_game/Generated/CocosUi/SpriteFrameRepair/cocos_ui_sprite_frame_repair_build_report.json";
        private const string AuditReportRelative = "unity_game/Generated/CocosUi/SpriteFrameRepair/cocos_ui_asset_directory_audit.json";
        private const string PipelineReportRelative = "unity_game/Generated/CocosUi/SafeReimport/cocos_ui_safe_reimport_report.json";

        [Serializable]
        private sealed class StepReport
        {
            public string name;
            public bool success;
            public long durationMs;
            public string evidencePath;
            public string evidenceSha256;
            public string summary;
        }

        [Serializable]
        private sealed class PipelineReport
        {
            public string generatedAt;
            public bool success;
            public string unityProject;
            public string sourceRes = "client/ProjectX/res";
            public bool buildAndRunUsed;
            public string requiredFinalRegression = "ProjectX/Cocos UI Importer V2/Run Automated Acceptance";
            public List<StepReport> steps = new List<StepReport>();
            public List<string> errors = new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Run Safe Reimport Gates")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Safe reimport requires Edit Mode.");
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("Unity is compiling or updating assets; retry when the editor is ready.");

            string workspace = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string pipelineReportPath = Path.Combine(workspace, PipelineReportRelative.Replace('/', Path.DirectorySeparatorChar));
            PipelineReport report = new PipelineReport
            {
                generatedAt = DateTimeOffset.Now.ToString("o"),
                unityProject = Path.GetFullPath(Path.Combine(Application.dataPath, ".."))
            };

            try
            {
                RunStep(report, workspace, "Generate source-proven Images index", () =>
                {
                    string output = RunPython(workspace,
                        "unity_game/ImporterV2/tools/prepare_unity_ui_assets.py",
                        "--res-root", "client/ProjectX/res");
                    string path = Path.Combine(workspace,
                        "unity_game/game/kapai/Assets/ProjectX/CocosAssets/cocos_sprite_index.json".Replace('/', Path.DirectorySeparatorChar));
                    JObject index = RequireJson(path);
                    Require((int?)index["spriteCount"] == 574, "SpriteFrame index count changed from 574.");
                    Require((int?)index["directTextureCount"] == 76, "Direct texture index count changed from 76.");
                    Require((int?)index["scale9SpriteCount"] == 359, "Scale9 index count changed from 359.");
                    Require((int?)index["unresolvedCount"] == 0, "Generated image index contains unresolved source assets.");
                    return EvidenceStep(path, "Images index generated: SpriteFrame 574, Direct 76, Scale9 359, unresolved 0. " + LastLine(output));
                });

                RunStep(report, workspace, "Import generated Sprite and Scale9 settings", () =>
                {
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    CocosUiSpriteResourceIndex index = CocosUiSpriteResourceIndex.LoadDefault();
                    CocosUiSpriteImportSettings.ConfigureGeneratedSprites(index, null);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    return new StepReport { summary = "Generated image assets imported with Sprite/Border settings." };
                });

                RunStep(report, workspace, "Repair and validate all SpriteFrame bindings", () =>
                {
                    CocosUiSpriteFrameRepairBuilder.Repair();
                    string path = Path.Combine(workspace, RepairReportRelative.Replace('/', Path.DirectorySeparatorChar));
                    JObject repair = RequireJson(path);
                    Require((bool?)repair["success"] == true, "SpriteFrame repair report failed.");
                    Require((int?)repair["prefabCount"] == 232 && (int?)repair["dumpCount"] == 232,
                        "SpriteFrame repair did not cover 232/232 prefabs.");
                    Require((int?)repair["framedReferences"] == (int?)repair["resolvedFramedReferences"],
                        "SpriteFrame repair left unresolved framed references.");
                    Require((repair["errors"] as JArray)?.Count == 0, "SpriteFrame repair contains errors.");
                    return EvidenceStep(path, "SpriteFrame repair passed 232/232 with all framed references resolved.");
                });

                RunStep(report, workspace, "Rebuild serialized common and interaction acceptance references", () =>
                {
                    CocosUiCommonPrefabBuilder.BuildCommonPrefabs();
                    Require(AssetDatabase.LoadAssetAtPath<GameObject>(CocosUiCommonPrefabBuilder.FirstClassFramePath) != null,
                        "FirstClassFrame prefab was not rebuilt.");
                    Require(AssetDatabase.LoadAssetAtPath<GameObject>(CocosUiCommonPrefabBuilder.TopCurrencyBarPath) != null,
                        "TopCurrencyBar prefab was not rebuilt.");
                    CocosUiInteractionAcceptanceBuilder.Build();
                    string path = Path.Combine(workspace,
                        "unity_game/Generated/CocosUi/Interactions/cocos_ui_interaction_build_report.json".Replace('/', Path.DirectorySeparatorChar));
                    JObject interaction = RequireJson(path);
                    Require((int?)interaction["rectMasks"] == 235 && (int?)interaction["scrollRects"] == 235,
                        "Interaction gate did not prove masks/ScrollRects 235/235.");
                    Require((int?)interaction["pageControllers"] == 3 && (int?)interaction["deferredInteractiveContainers"] == 0,
                        "Interaction gate did not prove PageControllers 3/3 and deferred 0.");
                    Require((interaction["errors"] as JArray)?.Count == 0 && (interaction["warnings"] as JArray)?.Count == 0,
                        "Interaction gate contains errors or warnings.");
                    return EvidenceStep(path,
                        "Common prefabs rebuilt; interaction gate passed masks/ScrollRects 235/235, PageControllers 3/3, deferred 0.");
                });

                RunStep(report, workspace, "Run strict resource governance audit", () =>
                {
                    string output = RunPython(workspace,
                        "unity_game/ImporterV2/tools/audit_cocos_ui_asset_layout.py", "--strict");
                    string path = Path.Combine(workspace, AuditReportRelative.Replace('/', Path.DirectorySeparatorChar));
                    JObject audit = RequireJson(path);
                    Require((bool?)audit["success"] == true, "Resource governance audit failed.");
                    Require((int?)audit["staleUnreferencedCount"] == 0, "Stale generated assets remain.");
                    Require((int?)audit["referencedStaleCount"] == 0, "Serialized references still use stale assets.");
                    Require((int?)audit["missingIndexedCount"] == 0, "Indexed generated assets are missing.");
                    return EvidenceStep(path, LastLine(output));
                });

                report.success = true;
                WriteReport(pipelineReportPath, report);
                UnityEngine.Debug.Log("Cocos UI safe reimport gates passed. Final regression must be run separately with: " +
                                      report.requiredFinalRegression + ". Report: " + pipelineReportPath);
            }
            catch (Exception exception)
            {
                report.success = false;
                report.errors.Add(exception.Message);
                WriteReport(pipelineReportPath, report);
                UnityEngine.Debug.LogError("Cocos UI safe reimport stopped at the first failed gate: " + exception.Message +
                                           ". Report: " + pipelineReportPath);
                throw;
            }
        }

        private static void RunStep(PipelineReport report, string workspace, string name, Func<StepReport> action)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            try
            {
                StepReport step = action() ?? new StepReport();
                step.name = name;
                step.success = true;
                stopwatch.Stop();
                step.durationMs = stopwatch.ElapsedMilliseconds;
                report.steps.Add(step);
            }
            catch (Exception exception)
            {
                stopwatch.Stop();
                report.steps.Add(new StepReport
                {
                    name = name,
                    success = false,
                    durationMs = stopwatch.ElapsedMilliseconds,
                    summary = exception.Message
                });
                throw new InvalidOperationException(name + ": " + exception.Message, exception);
            }
        }

        private static string RunPython(string workspace, params string[] arguments)
        {
            ProcessStartInfo start = new ProcessStartInfo
            {
                FileName = "python",
                WorkingDirectory = workspace,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                Arguments = string.Join(" ", Array.ConvertAll(arguments, Quote))
            };
            using (Process process = Process.Start(start))
            {
                if (process == null)
                    throw new InvalidOperationException("Failed to start Python.");
                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("Python exit " + process.ExitCode + ": " + stderr + " " + stdout);
                return stdout;
            }
        }

        private static string Quote(string value)
        {
            return "\"" + (value ?? string.Empty).Replace("\"", "\\\"") + "\"";
        }

        private static string LastLine(string value)
        {
            string[] lines = (value ?? string.Empty).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return lines.Length == 0 ? string.Empty : lines[lines.Length - 1];
        }

        private static JObject RequireJson(string path)
        {
            Require(File.Exists(path), "Evidence report missing: " + path);
            return JObject.Parse(File.ReadAllText(path));
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        private static StepReport EvidenceStep(string path, string summary)
        {
            return new StepReport
            {
                evidencePath = path,
                evidenceSha256 = Sha256(path),
                summary = summary
            };
        }

        private static string Sha256(string path)
        {
            using (SHA256 algorithm = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(algorithm.ComputeHash(stream)).Replace("-", string.Empty);
        }

        private static void WriteReport(string path, PipelineReport report)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonConvert.SerializeObject(report, Formatting.Indented));
        }
    }
}
