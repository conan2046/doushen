using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class ProjectXRole03PlayerAcceptance : MonoBehaviour
    {
        [SerializeField] private string serializedMarker = "projectx-role03-player-acceptance-v1";

        [Serializable]
        private sealed class Report
        {
            public string marker;
            public string phase;
            public bool passed;
            public int processId;
            public bool isEditor;
            public bool debugBuild;
            public string saveId;
            public string playerName;
            public int renameCards;
            public int revision;
            public string loadedSha256;
            public string stateSha256;
            public bool phaseAShaVerified;
            public bool transactionAdvancedOnce;
            public bool fixtureRestoreVerified;
            public int residualFixtureFiles;
            public string error;
        }

        public void ConfigureSerializedMarker(string value) => serializedMarker = value;

        private void Start()
        {
            string phase = Argument("--projectx-role03-phase=");
            if (phase == null) { Destroy(gameObject); return; }
            string output = Argument("--projectx-role03-dir=");
            var report = new Report
            {
                marker = serializedMarker,
                phase = phase,
                processId = System.Diagnostics.Process.GetCurrentProcess().Id,
                isEditor = Application.isEditor,
                debugBuild = Debug.isDebugBuild,
            };
            ProjectXStandaloneMainCharacterInventoryService service = null;
            try
            {
                if (phase != "A" && phase != "B") throw new InvalidOperationException("Role03 phase must be A or B.");
                if (string.IsNullOrWhiteSpace(output) || !Path.IsPathRooted(output))
                    throw new InvalidOperationException("Role03 output directory must be absolute.");
                Directory.CreateDirectory(output);
                report.saveId = RequiredArgument("--projectx-role-save-id=");
                if (!report.saveId.StartsWith("role03-player-", StringComparison.Ordinal))
                    throw new InvalidOperationException("Role03 fixture saveId is unsafe.");
                ProjectXLuaRuntime runtime = FindObjectsOfType<ProjectXLuaRuntime>(true).Single();
                service = Service(runtime, report.saveId);
                if (phase == "A")
                {
                    if (File.Exists(service.StatePath)) throw new InvalidOperationException("Role03 phase A fixture already exists.");
                    ProjectXMainCharacterInventoryState before = service.LoadOrCreate();
                    int beforeRevision = before.revision;
                    ProjectXInventoryTransactionResult result = service.RenamePlayer("role03-player-rename", "跨程改名");
                    if (!result.Success || result.state.playerName != "跨程改名" || CardCount(result.state) != 0)
                        throw new InvalidOperationException("Role03 phase A rename/card result mismatch.");
                    report.transactionAdvancedOnce = result.state.revision == beforeRevision + 1;
                    if (!report.transactionAdvancedOnce) throw new InvalidOperationException("Role03 phase A revision mismatch.");
                }
                else
                {
                    if (!File.Exists(service.StatePath)) throw new FileNotFoundException("Role03 phase A state missing.");
                    report.loadedSha256 = Sha(service.StatePath);
                    report.phaseAShaVerified = report.loadedSha256 == RequiredArgument("--projectx-role03-phase-a-sha=");
                    if (!report.phaseAShaVerified) throw new InvalidOperationException("Role03 phase B SHA mismatch.");
                }
                ProjectXMainCharacterInventoryState state = service.Load();
                report.playerName = state.playerName;
                report.renameCards = CardCount(state);
                report.revision = state.revision;
                report.stateSha256 = Sha(service.StatePath);
                if (state.playerName != "跨程改名" || report.renameCards != 0 || state.revision != 1)
                    throw new InvalidOperationException("Role03 persisted state mismatch.");
                if (report.isEditor || report.debugBuild) throw new InvalidOperationException("Role03 build is not non-Development Player.");
                report.passed = true;
            }
            catch (Exception exception)
            {
                report.error = exception.ToString();
                Debug.LogException(exception);
            }
            finally
            {
                if (phase == "B" && service != null)
                {
                    string directory = Path.GetDirectoryName(service.StatePath);
                    if (!Path.GetFileName(directory).StartsWith("role03-player-", StringComparison.Ordinal))
                        throw new InvalidOperationException("Refusing to restore non-test Role03 save.");
                    if (File.Exists(service.StatePath)) File.Delete(service.StatePath);
                    report.residualFixtureFiles = Directory.Exists(directory)
                        ? Directory.GetFiles(directory, "*", SearchOption.TopDirectoryOnly).Length : 0;
                    if (Directory.Exists(directory) && Directory.GetFileSystemEntries(directory).Length == 0)
                        Directory.Delete(directory);
                    report.fixtureRestoreVerified = !File.Exists(service.StatePath) && report.residualFixtureFiles == 0;
                    if (!report.fixtureRestoreVerified) report.passed = false;
                }
                if (!string.IsNullOrWhiteSpace(output))
                {
                    Directory.CreateDirectory(output);
                    File.WriteAllText(Path.Combine(output, "role03_player_phase_" + (phase ?? "invalid") + ".json"),
                        JsonUtility.ToJson(report, true));
                }
                Application.Quit(report.passed ? 0 : 2);
            }
        }

        private static ProjectXStandaloneMainCharacterInventoryService Service(ProjectXLuaRuntime runtime, string saveId)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            Type type = typeof(ProjectXLuaRuntime);
            TextAsset profileAsset = (TextAsset)type.GetField("roleBackpackProfile", flags).GetValue(runtime);
            TextAsset seed = (TextAsset)type.GetField("roleBackpackInventorySeed", flags).GetValue(runtime);
            ProjectXRoleWindowProfile profile = JsonUtility.FromJson<ProjectXRoleWindowProfile>(profileAsset.text);
            TextAsset words = Resources.Load<TextAsset>("ProjectXLua/Config/rename_forbidden_words");
            return new ProjectXStandaloneMainCharacterInventoryService(seed, profile.money, profile.shenHun,
                saveId: saveId, initialPlayerName: profile.playerName,
                forbiddenNameWords: words.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        }

        private static int CardCount(ProjectXMainCharacterInventoryState state) => state.bag
            .Where(value => value.id == 2503 && value.type == 22 && value.isEquip == 0).Sum(value => value.num);
        private static string Sha(string path)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", string.Empty);
        }
        private static string Argument(string prefix)
        {
            string value = Environment.GetCommandLineArgs().FirstOrDefault(item => item.StartsWith(prefix, StringComparison.Ordinal));
            return value == null ? null : value.Substring(prefix.Length);
        }
        private static string RequiredArgument(string prefix)
        {
            string value = Argument(prefix);
            if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("Missing Role03 argument: " + prefix);
            return value;
        }
    }
}
