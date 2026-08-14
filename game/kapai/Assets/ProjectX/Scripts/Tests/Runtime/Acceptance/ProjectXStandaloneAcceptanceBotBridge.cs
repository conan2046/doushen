using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable] internal sealed class ProjectXBotFixtureState
    {
        public string schemaVersion = "projectx-standalone-bot-fixture-v1";
        public bool originalExisted;
        public string originalSha256;
        public string profilePath;
        public int initialRevision;
        public int expectedRevision;
        public string phaseASaveSha256;
    }

    [Serializable] public sealed class ProjectXBotStepReport
    {
        public int sequence;
        public string actionId;
        public string semanticPath;
        public bool eventSystemInvoked;
        public int callbackDelta;
        public string stateBeforeSha256;
        public string stateAfterSha256;
        public long elapsedMilliseconds;
        public bool success;
        public string error;
    }

    [Serializable] public sealed class ProjectXBotPhaseReport
    {
        public string schemaVersion = "projectx-standalone-bot-phase-report-v1";
        public string generatedAtUtc;
        public string moduleId;
        public string phase;
        public string mode;
        public bool success;
        public int processId;
        public string registrySha256;
        public string catalogSha256;
        public string profilePath;
        public string profileInitialSha256;
        public string phaseASaveSha256;
        public string phaseBLoadedSha256;
        public string restoredSha256;
        public int expectedRevision;
        public int observedRevision;
        public string targetUiIdentity;
        public bool targetUiIdentityMatched;
        public bool actualLoginUiOpened;
        public string actualLoginUiStatus = "harness_only_login_ui_not_opened";
        public string actualUiClaim;
        public bool equipmentHarnessPanelOpened;
        public int originalLuaSelectedHeroId;
        public bool originalLuaSourceExecuted;
        public uint acceptanceEquipmentUid;
        public bool restartPersistenceVerified;
        public bool fixtureRestored;
        public int residualTemporaryFiles;
        public int residualFixtureFiles;
        public int expectedActionCount;
        public int completedActionCount;
        public int eventSystemActionCount;
        public List<ProjectXBotStepReport> steps = new List<ProjectXBotStepReport>();
        public List<string> errors = new List<string>();
        public List<string> warnings = new List<string>();
    }

    public sealed class ProjectXStandaloneAcceptanceBotBridge
    {
        private const string FixtureName = "fixture_state.json";
        private const string BackupName = "original_profile.bin";
        private readonly string directory;
        private readonly Transform actionRoot;
        private readonly Text status;
        private readonly Text details;
        private readonly ProjectXStandaloneDataService data = new ProjectXStandaloneDataService("standalone-dev");
        private readonly ProjectXStandaloneProfileService profiles = new ProjectXStandaloneProfileService();
        private readonly ProjectXStandalonePetEquipmentService equipment;
        private readonly Dictionary<string, ProjectXStandaloneAcceptanceBotAction> actions;
        private ProjectXBotFixtureState fixture;
        private ProjectXStandaloneLoginDefaults defaults;
        private ProjectXStandaloneProfile loaded;
        private readonly bool equipmentModule;

        public ProjectXStandaloneAcceptanceBotBridge(
            string acceptanceDirectory,
            Transform root,
            Text statusText,
            Text detailsText,
            string moduleId,
            string phase,
            string mode,
            string registrySha,
            string[] expectedActions)
        {
            if (string.IsNullOrWhiteSpace(acceptanceDirectory)) throw new ArgumentException("Bot output directory is required.");
            directory = Path.GetFullPath(acceptanceDirectory);
            Directory.CreateDirectory(directory);
            actionRoot = root != null ? root : throw new ArgumentNullException(nameof(root));
            status = statusText;
            details = detailsText;
            ExpectedActions = expectedActions ?? Array.Empty<string>();
            equipmentModule = moduleId == "standalone.pet_equipment.vertical_slice";
            equipment = new ProjectXStandalonePetEquipmentService(data);
            Report = new ProjectXBotPhaseReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("O"),
                moduleId = moduleId,
                phase = phase,
                mode = mode,
                processId = Process.GetCurrentProcess().Id,
                registrySha256 = registrySha,
                catalogSha256 = data.CatalogSha256,
                profilePath = (equipmentModule ? equipment.StatePath : profiles.ProfilePath).Replace('\\', '/'),
                expectedActionCount = ExpectedActions.Length,
                actualUiClaim = equipmentModule ? "acceptance_harness_pet_equipment_panel_opened" : "harness_only_login_ui_not_opened",
                acceptanceEquipmentUid = ProjectXStandalonePetEquipmentService.AcceptanceUid,
            };
            actions = actionRoot.GetComponentsInChildren<ProjectXStandaloneAcceptanceBotAction>(true)
                .GroupBy(value => value.actionId, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.Single(), StringComparer.Ordinal);
            BindActions();
        }

        public ProjectXBotPhaseReport Report { get; }
        public string[] ExpectedActions { get; }
        public string ScreenshotPath => Path.Combine(directory, "phase_b_bot.png");

        public void AddHostError(Exception exception) => Report.errors.Add("HOST: " + exception);

        public void InvokeSemanticAction(string actionId)
        {
            int sequence = Report.steps.Count;
            var step = new ProjectXBotStepReport
            {
                sequence = sequence + 1,
                actionId = actionId,
                stateBeforeSha256 = StateSha(),
            };
            var watch = Stopwatch.StartNew();
            try
            {
                if (sequence >= ExpectedActions.Length || ExpectedActions[sequence] != actionId)
                    throw new InvalidOperationException("Bot action sequence drift at " + sequence + ": " + actionId);
                if (!actions.TryGetValue(actionId, out ProjectXStandaloneAcceptanceBotAction action))
                    throw new KeyNotFoundException("Semantic Bot action missing: " + actionId);
                if (EventSystem.current == null) throw new InvalidOperationException("Unity EventSystem is missing.");
                step.semanticPath = action.HierarchyPath();
                int beforeCallbacks = action.CallbackCount;
                var pointer = new PointerEventData(EventSystem.current)
                {
                    button = PointerEventData.InputButton.Left,
                    position = RectTransformUtility.WorldToScreenPoint(null, action.transform.position),
                };
                EventSystem.current.SetSelectedGameObject(action.gameObject);
                ExecuteEvents.Execute(action.gameObject, pointer, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(action.gameObject, pointer, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(action.gameObject, pointer, ExecuteEvents.pointerClickHandler);
                step.eventSystemInvoked = true;
                step.callbackDelta = action.CallbackCount - beforeCallbacks;
                if (action.LastException != null) throw new InvalidOperationException("Bot action callback failed.", action.LastException);
                if (step.callbackDelta != 1) throw new InvalidOperationException("Unity Button callback count was not exactly one.");
                step.success = true;
                Report.eventSystemActionCount++;
            }
            catch (Exception exception)
            {
                step.error = exception.ToString();
                Report.errors.Add("ACTION " + actionId + ": " + exception.Message);
                throw;
            }
            finally
            {
                watch.Stop();
                step.elapsedMilliseconds = watch.ElapsedMilliseconds;
                step.stateAfterSha256 = StateSha();
                Report.steps.Add(step);
                Report.completedActionCount = Report.steps.Count(value => value.success);
                if (status != null) status.text = (step.success ? "PASS " : "FAIL ") + actionId;
                if (details != null) details.text = "step " + step.sequence + "/" + ExpectedActions.Length +
                    " | EventSystem=" + step.eventSystemInvoked + " | callback=" + step.callbackDelta +
                    "\nstate " + step.stateBeforeSha256 + " → " + step.stateAfterSha256;
            }
        }

        public void Complete(bool luaPassed)
        {
            bool sequenceMatches = Report.steps.Count == ExpectedActions.Length;
            for (int index = 0; sequenceMatches && index < ExpectedActions.Length; index++)
                sequenceMatches = Report.steps[index].actionId == ExpectedActions[index] && Report.steps[index].success;
            if (!sequenceMatches) Report.errors.Add("Executed action sequence did not exactly match registry phase actions.");
            bool phaseRequirement = Report.phase == "A" ||
                (Report.restartPersistenceVerified && Report.fixtureRestored &&
                 Report.residualTemporaryFiles == 0 && Report.residualFixtureFiles == 0);
            Report.success = luaPassed && sequenceMatches && phaseRequirement &&
                Report.completedActionCount == ExpectedActions.Length &&
                Report.eventSystemActionCount == ExpectedActions.Length &&
                Report.errors.Count == 0 && Report.warnings.Count == 0;
            WriteJson(Path.Combine(directory, "phase_" + Report.phase.ToLowerInvariant() + "_runtime.json"), Report);
        }

        private void BindActions()
        {
            if (equipmentModule)
            {
                Bind("snapshot_equipment_fixture", SnapshotEquipmentFixture);
                Bind("open_equipment_bag", OpenEquipmentBag);
                Bind("equip_selected_item", EquipSelectedItem);
                Bind("assert_equipped", AssertEquipped);
                Bind("persist_equipment_state", PersistEquipmentState);
                Bind("load_equipment_restart", LoadEquipmentRestart);
                Bind("unequip_selected_item", UnequipSelectedItem);
                Bind("assert_unequipped", AssertUnequipped);
                Bind("restore_equipment_fixture", RestoreEquipmentFixture);
                Bind("assert_equipment_residual_zero", AssertEquipmentResidualZero);
                return;
            }
            Bind("snapshot_fixture", SnapshotFixture);
            Bind("open_profile", OpenProfile);
            Bind("save_revision", SaveRevision);
            Bind("reload_profile", ReloadProfile);
            Bind("assert_identity", AssertIdentity);
            Bind("load_restart", LoadRestart);
            Bind("restore_fixture", RestoreFixture);
            Bind("assert_residual_zero", AssertResidualZero);
        }

        public void RecordOriginalLuaPetSelection(int heroId)
        {
            if (!equipmentModule || heroId != equipment.Catalog.acceptance_hero_id)
                throw new InvalidDataException("Original PetEquipSubUI selected an unexpected hero identity.");
            Report.originalLuaSelectedHeroId = heroId;
            Report.originalLuaSourceExecuted = true;
        }

        private string EquipmentFixtureName => "equipment_fixture_state.json";
        private string EquipmentBackupName => "original_pet_equipment.bin";

        private void SnapshotEquipmentFixture()
        {
            DeleteExact("phase_a_runtime.json"); DeleteExact("phase_b_runtime.json"); DeleteExact("phase_b_bot.png");
            bool existed = File.Exists(equipment.StatePath); byte[] original = existed ? File.ReadAllBytes(equipment.StatePath) : null;
            if (existed) File.WriteAllBytes(Path.Combine(directory, EquipmentBackupName), original); else DeleteExact(EquipmentBackupName);
            fixture = new ProjectXBotFixtureState { originalExisted = existed, originalSha256 = existed ? ShaBytes(original) : "MISSING", profilePath = equipment.StatePath.Replace('\\', '/') };
            Report.profileInitialSha256 = fixture.originalSha256;
            WriteJson(Path.Combine(directory, EquipmentFixtureName), fixture);
        }

        private void OpenEquipmentBag()
        {
            if (fixture == null || !Report.originalLuaSourceExecuted) throw new InvalidOperationException("Equipment fixture and original Lua probe must precede UI open.");
            ProjectXPetEquipmentState state = equipment.EnsureAcceptanceItem();
            Report.equipmentHarnessPanelOpened = state.items.Any(item => item.uid == ProjectXStandalonePetEquipmentService.AcceptanceUid);
            if (!Report.equipmentHarnessPanelOpened) throw new InvalidDataException("Equipment acceptance panel did not contain the acceptance item.");
            if (status != null) status.text = "背包 1/60 | 女娲娘娘 | 星日马•武器";
            if (details != null) details.text = "Unity 背包/装备验收测试面板已打开\nUID 18010001 | 模板 1801 | 武器 | 推荐套装 9";
            SetEquipmentUi("武器位：未装备", "背包：星日马•武器  UID 18010001");
        }

        private void EquipSelectedItem()
        {
            ProjectXPetEquipmentState state = equipment.EquipAcceptanceItem();
            fixture.expectedRevision = state.revision; fixture.phaseASaveSha256 = StateSha();
            Report.expectedRevision = state.revision; Report.phaseASaveSha256 = fixture.phaseASaveSha256;
            WriteJson(Path.Combine(directory, EquipmentFixtureName), fixture);
            if (details != null) details.text = "已装备：女娲娘娘 / 武器位 / 星日马•武器";
            SetEquipmentUi("武器位：星日马•武器", "背包：空（已装备）");
        }

        private void AssertEquipped()
        {
            ProjectXPetEquipmentItem item = equipment.Load().items.Single(value => value.uid == ProjectXStandalonePetEquipmentService.AcceptanceUid);
            if (item.heroId != 10 || item.equippedPart != 1) throw new InvalidDataException("Equipment was not persisted in hero 10 part 1.");
            Report.targetUiIdentity = "hero:10/part:1/equip:1801"; Report.targetUiIdentityMatched = true;
        }

        private void PersistEquipmentState()
        {
            if (fixture == null || StateSha() != fixture.phaseASaveSha256) throw new InvalidDataException("Equipment state SHA drifted before phase A exit.");
        }

        private void LoadEquipmentRestart()
        {
            fixture = ReadEquipmentFixture(); ProjectXPetEquipmentState state = equipment.Load(); string current = StateSha();
            Report.profileInitialSha256 = fixture.originalSha256; Report.phaseASaveSha256 = fixture.phaseASaveSha256;
            Report.phaseBLoadedSha256 = current; Report.expectedRevision = fixture.expectedRevision; Report.observedRevision = state.revision;
            Report.restartPersistenceVerified = current == fixture.phaseASaveSha256 && state.revision == fixture.expectedRevision;
            Report.equipmentHarnessPanelOpened = true;
            if (!Report.restartPersistenceVerified) throw new InvalidDataException("New Player process did not load exact equipment state.");
        }

        private void UnequipSelectedItem()
        {
            equipment.UnequipAcceptanceItem();
            if (details != null) details.text = "已卸下：星日马•武器返回背包";
            SetEquipmentUi("武器位：未装备", "背包：星日马•武器  UID 18010001");
        }

        private void AssertUnequipped()
        {
            ProjectXPetEquipmentItem item = equipment.Load().items.Single(value => value.uid == ProjectXStandalonePetEquipmentService.AcceptanceUid);
            if (item.heroId != 0 || item.equippedPart != 0) throw new InvalidDataException("Equipment did not return to bag.");
        }

        private void RestoreEquipmentFixture()
        {
            if (fixture == null) fixture = ReadEquipmentFixture(); string backupPath = Path.Combine(directory, EquipmentBackupName);
            if (fixture.originalExisted)
            {
                byte[] bytes = File.ReadAllBytes(backupPath); if (ShaBytes(bytes) != fixture.originalSha256) throw new InvalidDataException("Equipment backup SHA mismatch.");
                Directory.CreateDirectory(Path.GetDirectoryName(equipment.StatePath)); File.WriteAllBytes(equipment.StatePath + ".bot-restore", bytes);
                if (File.Exists(equipment.StatePath)) { string backup = equipment.StatePath + ".bot-replace-backup"; try { File.Replace(equipment.StatePath + ".bot-restore", equipment.StatePath, backup); } finally { if (File.Exists(backup)) File.Delete(backup); } }
                else File.Move(equipment.StatePath + ".bot-restore", equipment.StatePath);
            }
            else if (File.Exists(equipment.StatePath)) File.Delete(equipment.StatePath);
            DeleteExact(EquipmentBackupName); DeleteExact(EquipmentFixtureName);
            Report.restoredSha256 = StateSha(); Report.fixtureRestored = Report.restoredSha256 == fixture.originalSha256;
            if (!Report.fixtureRestored) throw new InvalidDataException("Equipment fixture restoration SHA mismatch.");
        }

        private void AssertEquipmentResidualZero()
        {
            string parent = Path.GetDirectoryName(equipment.StatePath);
            Report.residualTemporaryFiles = Directory.Exists(parent) ? Directory.GetFiles(parent, "pet_equipment.json.*").Count(path => path.Contains("tmp") || path.Contains("backup") || path.Contains("restore")) : 0;
            Report.residualFixtureFiles = new[] { EquipmentFixtureName, EquipmentBackupName }.Count(name => File.Exists(Path.Combine(directory, name)));
            if (!Report.fixtureRestored || Report.residualTemporaryFiles != 0 || Report.residualFixtureFiles != 0) throw new InvalidDataException("Equipment residual-zero gate failed.");
        }

        private ProjectXBotFixtureState ReadEquipmentFixture()
        {
            string path = Path.Combine(directory, EquipmentFixtureName); if (!File.Exists(path)) throw new FileNotFoundException("Equipment fixture missing.", path);
            ProjectXBotFixtureState value = JsonUtility.FromJson<ProjectXBotFixtureState>(File.ReadAllText(path, Encoding.UTF8));
            if (value == null || value.schemaVersion != "projectx-standalone-bot-fixture-v1") throw new InvalidDataException("Equipment fixture schema mismatch.");
            return value;
        }

        private void SetEquipmentUi(string slotValue, string bagValue)
        {
            Text[] labels = actionRoot.root.GetComponentsInChildren<Text>(true);
            Text hero = labels.Single(value => value.name == "EquipmentHeroLabel");
            Text slot = labels.Single(value => value.name == "EquipmentSlotLabel");
            Text bag = labels.Single(value => value.name == "EquipmentBagLabel");
            ProjectXPetEquipmentHero sourceHero = equipment.Catalog.heroes.Single(value => value.id == equipment.Catalog.acceptance_hero_id);
            hero.text = sourceHero.name + "  Lv.55"; slot.text = slotValue; bag.text = bagValue;
        }

        private void Bind(string id, Action handler)
        {
            if (!actions.TryGetValue(id, out ProjectXStandaloneAcceptanceBotAction action))
                throw new KeyNotFoundException("Required Bot action object missing: " + id);
            action.Bind(handler);
        }

        private void SnapshotFixture()
        {
            DeleteExact("phase_a_runtime.json");
            DeleteExact("phase_b_runtime.json");
            DeleteExact("phase_b_bot.png");
            bool existed = File.Exists(profiles.ProfilePath);
            byte[] original = existed ? File.ReadAllBytes(profiles.ProfilePath) : null;
            if (existed) File.WriteAllBytes(Path.Combine(directory, BackupName), original);
            else DeleteExact(BackupName);
            fixture = new ProjectXBotFixtureState
            {
                originalExisted = existed,
                originalSha256 = existed ? ShaBytes(original) : "MISSING",
                profilePath = profiles.ProfilePath.Replace('\\', '/'),
            };
            Report.profileInitialSha256 = fixture.originalSha256;
            WriteJson(Path.Combine(directory, FixtureName), fixture);
        }

        private void OpenProfile()
        {
            defaults = data.LoadLoginDefaults();
            loaded = profiles.Ensure(defaults);
            if (fixture == null) throw new InvalidOperationException("Fixture snapshot must precede profile open.");
            fixture.initialRevision = loaded.revision;
            WriteJson(Path.Combine(directory, FixtureName), fixture);
        }

        private void SaveRevision()
        {
            if (fixture == null) throw new InvalidOperationException("Fixture state missing.");
            loaded = profiles.Load();
            loaded.revision++;
            profiles.Save(loaded);
            fixture.expectedRevision = loaded.revision;
            fixture.phaseASaveSha256 = ProfileSha();
            Report.expectedRevision = loaded.revision;
            Report.phaseASaveSha256 = fixture.phaseASaveSha256;
            WriteJson(Path.Combine(directory, FixtureName), fixture);
        }

        private void ReloadProfile()
        {
            loaded = new ProjectXStandaloneProfileService().Load();
            Report.observedRevision = loaded.revision;
            if (fixture == null || loaded.revision != fixture.expectedRevision)
                throw new InvalidDataException("Same-process profile reload revision mismatch.");
        }

        private void AssertIdentity()
        {
            defaults = data.LoadLoginDefaults();
            loaded = profiles.Load();
            Report.targetUiIdentity = loaded.entryUi;
            Report.targetUiIdentityMatched = loaded.entryUi == defaults.entry_ui && loaded.entryUi == "Login.LoginUI";
            if (loaded.account != defaults.account || !Report.targetUiIdentityMatched)
                throw new InvalidDataException("Profile identity drifted from catalog source.");
        }

        private void LoadRestart()
        {
            fixture = ReadFixture();
            loaded = profiles.Load();
            string current = ProfileSha();
            Report.profileInitialSha256 = fixture.originalSha256;
            Report.phaseASaveSha256 = fixture.phaseASaveSha256;
            Report.phaseBLoadedSha256 = current;
            Report.expectedRevision = fixture.expectedRevision;
            Report.observedRevision = loaded.revision;
            Report.restartPersistenceVerified = current == fixture.phaseASaveSha256 && loaded.revision == fixture.expectedRevision;
            if (!Report.restartPersistenceVerified) throw new InvalidDataException("New Player process did not load exact Phase A profile.");
        }

        private void RestoreFixture()
        {
            if (fixture == null) fixture = ReadFixture();
            string backupPath = Path.Combine(directory, BackupName);
            if (fixture.originalExisted)
            {
                if (!File.Exists(backupPath)) throw new FileNotFoundException("Bot profile backup missing.", backupPath);
                byte[] backup = File.ReadAllBytes(backupPath);
                if (ShaBytes(backup) != fixture.originalSha256) throw new InvalidDataException("Bot profile backup SHA mismatch.");
                Directory.CreateDirectory(Path.GetDirectoryName(profiles.ProfilePath));
                string restore = profiles.ProfilePath + ".bot-restore";
                File.WriteAllBytes(restore, backup);
                if (File.Exists(profiles.ProfilePath))
                {
                    string replaceBackup = profiles.ProfilePath + ".bot-replace-backup";
                    try { File.Replace(restore, profiles.ProfilePath, replaceBackup); }
                    finally { if (File.Exists(replaceBackup)) File.Delete(replaceBackup); }
                }
                else File.Move(restore, profiles.ProfilePath);
            }
            else if (File.Exists(profiles.ProfilePath)) File.Delete(profiles.ProfilePath);
            DeleteExact(BackupName);
            DeleteExact(FixtureName);
            Report.restoredSha256 = ProfileSha();
            Report.fixtureRestored = Report.restoredSha256 == fixture.originalSha256;
            if (!Report.fixtureRestored) throw new InvalidDataException("Bot fixture restoration SHA mismatch.");
        }

        private void AssertResidualZero()
        {
            Report.residualTemporaryFiles = CountProfileResiduals();
            Report.residualFixtureFiles = new[] { FixtureName, BackupName, FixtureName + ".tmp", BackupName + ".tmp" }
                .Count(name => File.Exists(Path.Combine(directory, name)));
            if (!Report.fixtureRestored || Report.residualTemporaryFiles != 0 || Report.residualFixtureFiles != 0)
                throw new InvalidDataException("Bot fixture or temporary files remain after restore.");
        }

        private ProjectXBotFixtureState ReadFixture()
        {
            string path = Path.Combine(directory, FixtureName);
            if (!File.Exists(path)) throw new FileNotFoundException("Bot Phase A fixture missing.", path);
            ProjectXBotFixtureState value = JsonUtility.FromJson<ProjectXBotFixtureState>(File.ReadAllText(path, Encoding.UTF8));
            if (value == null || value.schemaVersion != "projectx-standalone-bot-fixture-v1")
                throw new InvalidDataException("Bot fixture schema mismatch.");
            return value;
        }

        private int CountProfileResiduals()
        {
            string parent = Path.GetDirectoryName(profiles.ProfilePath);
            if (!Directory.Exists(parent)) return 0;
            return Directory.GetFiles(parent, "singleplayer.json.*")
                .Count(path => path.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) ||
                               path.IndexOf("backup", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               path.IndexOf("restore", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private string ProfileSha() => File.Exists(profiles.ProfilePath)
            ? ProjectXStandaloneDataService.Sha256(profiles.ProfilePath)
            : "MISSING";
        private string StateSha() => equipmentModule
            ? (File.Exists(equipment.StatePath) ? ProjectXStandaloneDataService.Sha256(equipment.StatePath) : "MISSING")
            : ProfileSha();

        private void DeleteExact(string name)
        {
            string path = Path.Combine(directory, name);
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(path + ".tmp")) File.Delete(path + ".tmp");
        }

        private static void WriteJson(string path, object value)
        {
            string temporary = path + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(value, true) + "\n", new UTF8Encoding(false));
            if (File.Exists(path)) File.Delete(path);
            File.Move(temporary, path);
        }

        private static string ShaBytes(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty);
        }
    }
}
