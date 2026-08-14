using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXRole02PlayerAcceptance : MonoBehaviour
    {
        [SerializeField]
        private string serializedMarker = "projectx-role02-player-acceptance-v2";

        [Serializable]
        private sealed class AwakeEvidence
        {
            public string serializedMarker;
            public string generatedAtUtc;
            public int processId;
            public bool isEditor;
            public bool debugBuild;
            public string[] commandLineArgs;
        }

        [Serializable]
        private sealed class Report
        {
            public string serializedMarker;
            public string phase;
            public bool passed;
            public bool isEditor;
            public bool debugBuild;
            public int processId;
            public string[] commandLineArgs;
            public string saveId;
            public string isolationSaveId;
            public int loadedRevision;
            public int revision;
            public int equippedWeaponId;
            public int bagCount;
            public string stateSha256;
            public string loadedStateSha256;
            public string expectedPhaseAStateSha256;
            public bool restartPersistenceVerified;
            public string isolationStateSha256;
            public string expectedIsolationStateSha256;
            public bool isolationUnchanged;
            public bool transactionAdvancedOnce;
            public string detailText;
            public int activeModels;
            public int weaponModels;
            public int residualTransient;
            public bool fixtureRestoreVerified;
            public string restoredStateSha256;
            public string restoredIsolationStateSha256;
            public int residualFixtureFiles;
            public string error;
        }

        /// <summary>
        /// 构建器在临时验收场景中显式写入标记，证明最终 Player 使用的是本次专用场景副本。
        /// </summary>
        public void ConfigureSerializedMarker(string marker)
        {
            if (string.IsNullOrWhiteSpace(marker))
                throw new ArgumentException("Role02 Player serialized marker is empty.", nameof(marker));
            serializedMarker = marker;
        }

        /// <summary>
        /// 最早生命周期证据：在任何业务点击前把序列化标记和完整命令行写入独立文件与 Player 日志。
        /// </summary>
        private void Awake()
        {
            string[] args = Environment.GetCommandLineArgs();
            var evidence = new AwakeEvidence
            {
                serializedMarker = serializedMarker,
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                processId = System.Diagnostics.Process.GetCurrentProcess().Id,
                isEditor = Application.isEditor,
                debugBuild = Debug.isDebugBuild,
                commandLineArgs = args,
            };
            string json = JsonUtility.ToJson(evidence, true);
            Debug.Log("[Role02 Player Awake] " + json);
            string output = Argument("--projectx-role02-dir=");
            if (!string.IsNullOrWhiteSpace(output) && Path.IsPathRooted(output))
            {
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "role02_player_awake_evidence.json"), json);
            }
        }

        /// <summary>
        /// 在首个启动帧同步执行验收。独立 Player 可能因隐藏窗口失去焦点而停止后续帧，
        /// 因此这里不能先 yield 一帧；Unity 已保证全部 Awake 在任一 Start 之前完成。
        /// </summary>
        private void Start()
        {
            string requestedPhase = Argument("--projectx-role02-phase=");
            if (requestedPhase == null)
            {
                Destroy(gameObject);
                return;
            }
            var report = new Report
            {
                serializedMarker = serializedMarker,
                phase = requestedPhase,
                isEditor = Application.isEditor,
                debugBuild = Debug.isDebugBuild,
                processId = System.Diagnostics.Process.GetCurrentProcess().Id,
                commandLineArgs = Environment.GetCommandLineArgs(),
            };
            string output = Argument("--projectx-role02-dir=");
            ProjectXStandaloneMainCharacterInventoryService service = null;
            ProjectXStandaloneMainCharacterInventoryService isolationService = null;
            try
            {
                if (report.phase != "A" && report.phase != "B")
                    throw new InvalidOperationException("Role02 Player phase must be A or B.");
                if (string.IsNullOrWhiteSpace(output) || !Path.IsPathRooted(output))
                    throw new InvalidOperationException("Role02 Player output directory must be absolute.");
                Directory.CreateDirectory(output);
                report.saveId = RequiredArgument("--projectx-role-save-id=");
                report.isolationSaveId = RequiredArgument("--projectx-role02-isolation-save-id=");
                if (report.saveId == report.isolationSaveId ||
                    !report.saveId.StartsWith("role02-player-", StringComparison.Ordinal) ||
                    !report.isolationSaveId.StartsWith("role02-player-isolation-", StringComparison.Ordinal))
                    throw new InvalidOperationException("Role02 Player fixture saveIds are not isolated test identities.");
                ProjectXLuaRuntime runtime = FindObjectsOfType<ProjectXLuaRuntime>(true).Single();
                service = Service(runtime, report.saveId);
                isolationService = Service(runtime, report.isolationSaveId);
                if (report.phase == "A")
                {
                    PreparePhaseA(service);
                    if (File.Exists(isolationService.StatePath))
                        throw new InvalidOperationException("Role02 isolation fixture must be absent before phase A: " + isolationService.StatePath);
                    isolationService.LoadOrCreate();
                }
                else
                {
                    if (!File.Exists(service.StatePath)) throw new FileNotFoundException("Phase A state is missing.", service.StatePath);
                    if (!File.Exists(isolationService.StatePath)) throw new FileNotFoundException("Phase A isolation state is missing.", isolationService.StatePath);
                    report.loadedStateSha256 = Sha(service.StatePath);
                    report.expectedPhaseAStateSha256 = RequiredArgument("--projectx-role02-phase-a-sha=");
                    report.expectedIsolationStateSha256 = RequiredArgument("--projectx-role02-isolation-sha=");
                    report.restartPersistenceVerified = report.loadedStateSha256 == report.expectedPhaseAStateSha256;
                    if (!report.restartPersistenceVerified)
                        throw new InvalidOperationException("Phase B did not load the exact Phase A state SHA.");
                }
                report.isolationStateSha256 = Sha(isolationService.StatePath);
                string isolationBefore = report.isolationStateSha256;
                if (report.phase == "B" && isolationBefore != report.expectedIsolationStateSha256)
                    throw new InvalidOperationException("Phase B isolation save SHA drifted before the transaction.");

                if (report.phase == "A") Click(ActiveButton("Head"));
                else Click(ActiveButton("btn_Bag"));
                if (!runtime.IsInitialized) throw new InvalidOperationException(runtime.LastError ?? "Lua runtime did not initialize.");

                if (report.phase == "A")
                {
                    Click(ActiveButton("EquipIcon5"));
                    report.detailText = ActiveDetailText();
                    RequireDynamicDetail(report.detailText);
                    Click(ActiveAction("卸下"));
                    ProjectXLuaRoleBackpackBridge bridge = Bridge(runtime);
                    if (bridge.GetEquipItemId(5) != 0) throw new InvalidOperationException("Phase A weapon slot is not empty.");
                    RequireWeaponModels(0, report);
                }
                else
                {
                    CocosLuaRuntimeNodeState cell = FindObjectsOfType<CocosLuaRuntimeNodeState>(true).Single(value =>
                        value.tag == 18 && value.gameObject.name == "BagIcon3" && value.gameObject.activeInHierarchy &&
                        value.GetComponent<Button>() != null);
                    Click(cell.GetComponent<Button>());
                    report.detailText = ActiveDetailText();
                    RequireDynamicDetail(report.detailText);
                    Click(ActiveAction("穿戴"));
                    ProjectXLuaRoleBackpackBridge bridge = Bridge(runtime);
                    if (bridge.GetEquipItemId(5) != 5011) throw new InvalidOperationException("Phase B weapon was not restored.");
                    RequireWeaponModels(1, report);
                }

                ProjectXLuaRoleBackpackBridge finalBridge = Bridge(runtime);
                report.loadedRevision = report.phase == "A" ? 1 : 2;
                report.revision = finalBridge.Revision;
                report.equippedWeaponId = finalBridge.GetEquipItemId(5);
                report.bagCount = finalBridge.GetBagItemCount();
                report.stateSha256 = Sha(finalBridge.StatePath);
                report.isolationUnchanged = Sha(isolationService.StatePath) == isolationBefore;
                if (!report.isolationUnchanged)
                    throw new InvalidOperationException("Role02 primary transaction modified the isolated save.");
                report.transactionAdvancedOnce = report.revision == report.loadedRevision + 1;
                if (!report.transactionAdvancedOnce)
                    throw new InvalidOperationException("Role02 transaction revision did not advance exactly once.");
                Click(ActiveButton("CloseBtn"));
                report.residualTransient = FindObjectsOfType<Transform>(true).Count(value =>
                    (value.name.StartsWith("__CocosTransient__", StringComparison.Ordinal) ||
                     value.name.StartsWith("__Lua", StringComparison.Ordinal)) && value.gameObject.activeInHierarchy);
                if (report.residualTransient != 0) throw new InvalidOperationException("Role02 transient residual is not zero.");
                if (report.isEditor || report.debugBuild) throw new InvalidOperationException("Player is not a non-Development build.");
                report.passed = true;
            }
            catch (Exception exception)
            {
                report.error = exception.ToString();
                Debug.LogException(exception);
            }
            finally
            {
                if (report.phase == "B")
                {
                    RestoreMissingFixture(service, report, false);
                    RestoreMissingFixture(isolationService, report, true);
                    report.fixtureRestoreVerified = report.restoredStateSha256 == "MISSING" &&
                                                    report.restoredIsolationStateSha256 == "MISSING" &&
                                                    report.residualFixtureFiles == 0;
                    if (!report.fixtureRestoreVerified)
                    {
                        report.passed = false;
                        if (string.IsNullOrEmpty(report.error)) report.error = "Role02 fixture restore or residual-zero failed.";
                    }
                }
                if (!string.IsNullOrWhiteSpace(output))
                {
                    Directory.CreateDirectory(output);
                    File.WriteAllText(Path.Combine(output, "role02_player_phase_" + (report.phase ?? "invalid") + ".json"),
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
            return new ProjectXStandaloneMainCharacterInventoryService(seed, profile.money, profile.shenHun,
                saveId: saveId);
        }

        private static void RestoreMissingFixture(ProjectXStandaloneMainCharacterInventoryService service,
            Report report, bool isolation)
        {
            if (service == null) return;
            string statePath = Path.GetFullPath(service.StatePath);
            string directory = Path.GetDirectoryName(statePath);
            if (!Path.GetFileName(directory).StartsWith("role02-player-", StringComparison.Ordinal))
                throw new InvalidOperationException("Refusing to restore a non-test Role02 save path: " + statePath);
            if (File.Exists(statePath)) File.Delete(statePath);
            string[] residual = Directory.Exists(directory)
                ? Directory.GetFiles(directory, Path.GetFileName(statePath) + ".*", SearchOption.TopDirectoryOnly)
                : Array.Empty<string>();
            report.residualFixtureFiles += residual.Length;
            if (Directory.Exists(directory) && Directory.GetFileSystemEntries(directory).Length == 0)
                Directory.Delete(directory);
            string restored = File.Exists(statePath) ? Sha(statePath) : "MISSING";
            if (isolation) report.restoredIsolationStateSha256 = restored;
            else report.restoredStateSha256 = restored;
        }

        private static void PreparePhaseA(ProjectXStandaloneMainCharacterInventoryService service)
        {
            if (File.Exists(service.StatePath))
                throw new InvalidOperationException("Role02 fixture must be absent before phase A: " + service.StatePath);
            ProjectXMainCharacterInventoryState state = service.LoadOrCreate();
            ProjectXMainCharacterEquippedItem weapon = state.equip.Single(value => value.slot == 5);
            weapon.strengthenLevel = 12;
            weapon.customName = "动态实例·黑炎刀";
            weapon.cuilian = new[] { new ProjectXEquipmentAttribute { type = 1, value = 345, star = 3, cost = 99 } };
            weapon.xilian = new[] { new ProjectXEquipmentAttribute { type = 19, value = 250, star = 2 } };
            weapon.savedXilian = new[] { new ProjectXEquipmentAttribute { type = 2, value = 456, star = 4 } };
            service.Save(state);
        }

        private static ProjectXLuaRoleBackpackBridge Bridge(ProjectXLuaRuntime runtime) =>
            (ProjectXLuaRoleBackpackBridge)typeof(ProjectXLuaRuntime)
                .GetField("roleBackpackBridge", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(runtime);

        private static Button ActiveButton(string name) => FindObjectsOfType<Button>(true)
            .Single(value => value.name == name && value.gameObject.activeInHierarchy);

        private static Button ActiveAction(string title) => FindObjectsOfType<Button>(true).Single(value =>
            value.gameObject.activeInHierarchy && value.name.EndsWith("__CocosClone", StringComparison.Ordinal) &&
            value.GetComponentsInChildren<Text>(true).Any(text => text.text == title));

        private static void Click(Button button)
        {
            if (button == null || EventSystem.current == null) throw new InvalidOperationException("EventSystem button is unavailable.");
            var data = new PointerEventData(EventSystem.current);
            ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
        }

        private static string ActiveDetailText()
        {
            Transform root = FindObjectsOfType<Transform>(true).Single(value =>
                value.name == "RoleItemInfoLayer" && value.gameObject.activeInHierarchy);
            return string.Join(" | ", root.GetComponentsInChildren<Text>(true)
                .Where(value => value.gameObject.activeInHierarchy && !string.IsNullOrWhiteSpace(value.text))
                .Select(value => value.text));
        }

        private static void RequireDynamicDetail(string text)
        {
            if (string.IsNullOrEmpty(text) || !text.Contains("+12") || !text.Contains("【淬炼属性】") ||
                !text.Contains("攻击 345") || !text.Contains("【洗炼属性】") || !text.Contains("增伤率 2.50%"))
                throw new InvalidOperationException("Dynamic instance detail is incomplete: " + text);
            if (text.Contains("战力:") || text.Contains("战斗力:"))
                throw new InvalidOperationException("Frozen template power leaked into item detail: " + text);
        }

        private static void RequireWeaponModels(int expected, Report report)
        {
            CocosModelAniPlayer[] models = FindObjectsOfType<CocosModelAniPlayer>(true)
                .Where(value => value.gameObject.activeInHierarchy).ToArray();
            report.activeModels = models.Length;
            report.weaponModels = models.Count(value => value.WeaponEffectId == expected);
            if (models.Length != 2 || report.weaponModels != 2)
                throw new InvalidOperationException("Map/window weapon models did not converge to " + expected + ".");
        }

        private static string Sha(string path)
        {
            using (SHA256 hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(path))).Replace("-", string.Empty);
        }

        private static string Argument(string prefix)
        {
            string value = Environment.GetCommandLineArgs().FirstOrDefault(item =>
                item.StartsWith(prefix, StringComparison.Ordinal));
            return value == null ? null : value.Substring(prefix.Length);
        }

        private static string RequiredArgument(string prefix)
        {
            string value = Argument(prefix);
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("Missing required Role02 Player argument: " + prefix);
            return value;
        }
    }
}
