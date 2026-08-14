using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class ProjectXRole02InventoryAcceptance
    {
        private const string SeedPath =
            "Assets/ProjectX/Migration/Data/RoleWindow/main_character_inventory_seed.json";
        private const string RolePagePath =
            "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_RoleCharacterPage.prefab";
        private const string XinweiFontPath = "Assets/ProjectX/CocosAssets/Fonts/STXINWEI.TTF";

        [Serializable]
        private sealed class Report
        {
            public string generatedUtc;
            public string protocolContract;
            public int passed;
            public int failed;
            public string[] cases;
        }

        private sealed class MemoryStore : IProjectXSaveStore
        {
            public MemoryStore(string location, string content = null)
            {
                Location = location;
                Content = content;
            }

            public string Location { get; }
            public bool Exists => Content != null;
            public string Content { get; private set; }
            public bool FailWrites { get; set; }
            public string Read() => Content ?? throw new FileNotFoundException(Location);
            public void Write(string content)
            {
                if (FailWrites) throw new IOException("Injected Role02 save failure.");
                Content = content;
            }
        }

        [MenuItem("ProjectX/Migration/Run Role02 Inventory Acceptance")]
        public static void Run()
        {
            var cases = new List<string>();
            int failed = 0;
            try { RunCases(cases); }
            catch (Exception exception)
            {
                failed = 1;
                cases.Add("FAIL: " + exception);
            }

            var report = new Report
            {
                generatedUtc = DateTime.UtcNow.ToString("O"),
                protocolContract = ProjectXStandaloneMainCharacterInventoryService.ProtocolContract,
                passed = cases.Count(value => value.StartsWith("PASS:", StringComparison.Ordinal)),
                failed = failed,
                cases = cases.ToArray()
            };
            string output = Path.GetFullPath(Path.Combine(Application.dataPath,
                "..", "Library", "Role02Acceptance", "role02_inventory_acceptance_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
            Debug.Log("[Role02] inventory acceptance report: " + output);
            if (failed != 0) throw new InvalidOperationException(cases.Last());
        }

        private static void RunCases(List<string> cases)
        {
            TextAsset seed = AssetDatabase.LoadAssetAtPath<TextAsset>(SeedPath);
            Require(seed != null, "seed asset missing");

            string legacyJson = seed.text;
            var legacy = new MemoryStore("memory://legacy", legacyJson);
            var migratedStore = new MemoryStore("memory://migrated");
            var migratedService = Service(seed, "legacy-slot", migratedStore, legacy);
            ProjectXMainCharacterInventoryState migrated = migratedService.LoadOrCreate();
            Require(legacy.Content == legacyJson, "legacy source changed during additive migration");
            Require(migrated.schemaVersion == 2 && migrated.saveId == "legacy-slot" &&
                    migrated.protocolContract == ProjectXStandaloneMainCharacterInventoryService.ProtocolContract,
                "v1 to v2 migration contract mismatch");
            Require(System.Text.RegularExpressions.Regex.IsMatch(migrated.roleId, "^[0-9]{10,12}-[0-9]{4,}$"),
                "roleId format mismatch");
            Require(System.Text.RegularExpressions.Regex.IsMatch(
                    ProjectXStandaloneMainCharacterInventoryService.GetTimestampRoleIdForDisplay(migrated.roleId),
                    "^[0-9]{10,12}$"), "roleId display is not a Unix timestamp");
            Pass(cases, "v1 source preserved and additively migrated to v2 Unix timestamp roleId");

            string oldDateRoleId = "20260814083429382-0000";
            var dateStore = new MemoryStore("memory://date-role-id",
                migratedStore.Content.Replace(migrated.roleId, oldDateRoleId));
            ProjectXMainCharacterInventoryState dateMigrated = Service(seed, "date-role-id", dateStore).LoadOrCreate();
            long expectedSeconds = new DateTimeOffset(DateTime.SpecifyKind(
                DateTime.ParseExact("20260814083429382", "yyyyMMddHHmmssfff",
                    System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc)).ToUnixTimeSeconds();
            Require(dateMigrated.roleId == expectedSeconds + "-0000" &&
                    ProjectXStandaloneMainCharacterInventoryService.GetTimestampRoleIdForDisplay(dateMigrated.roleId) ==
                    expectedSeconds.ToString(), "date-text roleId migration/display mismatch");
            Pass(cases, "date-text roleId migrates to Unix seconds and hides collision suffix in UI");

            GameObject rolePage = AssetDatabase.LoadAssetAtPath<GameObject>(RolePagePath);
            Font xinwei = AssetDatabase.LoadAssetAtPath<Font>(XinweiFontPath);
            UnityEngine.UI.Text idText = rolePage != null
                ? rolePage.GetComponentsInChildren<UnityEngine.UI.Text>(true)
                    .SingleOrDefault(value => value.name == "IDNum")
                : null;
            Require(xinwei != null && idText != null && idText.font == xinwei,
                "IDNum must use STXINWEI font asset");
            Pass(cases, "IDNum uses STXINWEI font asset");

            string[] issuedRoleIds = Enumerable.Range(0, 4)
                .Select(_ => ProjectXStandaloneMainCharacterInventoryService.CreateTimestampRoleId())
                .ToArray();
            Require(issuedRoleIds.Distinct(StringComparer.Ordinal).Count() == issuedRoleIds.Length &&
                    issuedRoleIds.All(value => System.Text.RegularExpressions.Regex.IsMatch(
                        value, "^[0-9]{10,12}-[0-9]{4,}$")),
                "same-second roleId collision protection mismatch");
            Pass(cases, "same-second Unix timestamp roleIds remain unique by storage suffix");

            var storeA = new MemoryStore("memory://A");
            var storeB = new MemoryStore("memory://B");
            var serviceA = Service(seed, "A", storeA);
            var serviceB = Service(seed, "B", storeB);
            serviceA.LoadOrCreate();
            ProjectXMainCharacterInventoryState untouchedB = serviceB.LoadOrCreate();
            string bBefore = Sha(storeB.Content);
            ProjectXInventoryTransactionResult aWear = serviceA.WearFromBag("tx-a-wear", 0, 1);
            Require(aWear.Success && aWear.record.slot == 5 && aWear.record.displacedBagPosition == 17,
                "wear with free slot did not move old equipment to first free slot");
            Require(Sha(storeB.Content) == bBefore && untouchedB.revision == 0, "save B changed with save A");
            Pass(cases, "A/B save isolation and first-free displacement");

            int firstRevision = aWear.state.revision;
            ProjectXInventoryTransactionResult replay = serviceA.WearFromBag("tx-a-wear", 0, 1);
            Require(replay.Success && replay.replayed && replay.record.revision == firstRevision &&
                    replay.state.revision == firstRevision, "transaction replay mutated state");
            Pass(cases, "same transactionId returns first result without revision increase");

            string wrongBefore = Sha(storeA.Content);
            ProjectXInventoryTransactionResult wrong = serviceA.WearFromBag("tx-wrong-profession", 1, 2);
            Require(!wrong.Success && wrong.ErrorCode == "WRONG_PROFESSION" && Sha(storeA.Content) == wrongBefore,
                "wrong-profession failure changed save");
            Pass(cases, "wrong profession is a zero-write structured failure");

            var fullStore = new MemoryStore("memory://full");
            var fullService = Service(seed, "full", fullStore);
            ProjectXMainCharacterInventoryState full = fullService.LoadOrCreate();
            var bag = full.bag.ToList();
            for (int pos = 17; pos < ProjectXStandaloneMainCharacterInventoryService.BagCapacity; pos++)
                bag.Add(new ProjectXMainCharacterBagItem
                    { pos = pos, id = 900000 + pos, num = 1, type = 101, isEquip = 0 });
            full.bag = bag.OrderBy(value => value.pos).ToArray();
            fullService.Save(full);
            ProjectXInventoryTransactionResult direct = fullService.WearFromBag("tx-full-direct", 0, 1);
            Require(direct.Success && direct.record.displacedBagPosition == 0 &&
                    direct.state.bag.Single(value => value.pos == 0).id == 5011,
                "full-bag direct swap did not return old gear to incoming position");
            string fullBeforeUnequip = Sha(fullStore.Content);
            ProjectXInventoryTransactionResult fullUnequip = fullService.UnequipToBag("tx-full-unequip", 1);
            Require(!fullUnequip.Success && fullUnequip.ErrorCode == "BAG_FULL" &&
                    Sha(fullStore.Content) == fullBeforeUnequip, "full-bag unequip changed save");
            Pass(cases, "full bag direct swap and BAG_FULL unequip rollback");

            var detailStore = new MemoryStore("memory://detail");
            var detailService = Service(seed, "detail", detailStore);
            ProjectXMainCharacterInventoryState detail = detailService.LoadOrCreate();
            ProjectXMainCharacterEquippedItem detailItem = detail.equip.Single(value => value.slot == 1);
            detailItem.strengthenLevel = 12;
            detailItem.cuilian = new[]
            {
                new ProjectXEquipmentAttribute { type = 1, value = 345, star = 3, cost = 99 }
            };
            detailItem.xilian = new[]
            {
                new ProjectXEquipmentAttribute { type = 19, value = 250, star = 2 }
            };
            detailItem.savedXilian = new[]
            {
                new ProjectXEquipmentAttribute { type = 2, value = 456, star = 4 }
            };
            detailItem.customName = "fixture";
            detailService.Save(detail);
            ProjectXMainCharacterEquippedItem reloaded = detailService.Load().equip.Single(value => value.slot == 1);
            Require(reloaded.strengthenLevel == 12 && reloaded.cuilian[0].cost == 99 &&
                    reloaded.xilian[0].value == 250 && reloaded.savedXilian[0].star == 4 &&
                    reloaded.customName == "fixture", "dynamic equipment fields did not round-trip");
            Pass(cases, "dynamic instance fields survive save and reload");

            var failingStore = new MemoryStore("memory://failure");
            var failingService = Service(seed, "failure", failingStore);
            ProjectXMainCharacterInventoryState beforeFailure = failingService.LoadOrCreate();
            string failureBefore = Sha(failingStore.Content);
            failingStore.FailWrites = true;
            ProjectXInventoryTransactionResult failedWrite =
                failingService.WearFromBag("tx-write-failure", 0, 1);
            Require(!failedWrite.Success && failedWrite.ErrorCode == "SAVE_FAILED" &&
                    failedWrite.state.revision == beforeFailure.revision && Sha(failingStore.Content) == failureBefore,
                "write failure published a partial transaction");
            Pass(cases, "injected write failure preserves persisted state and revision");
        }

        private static ProjectXStandaloneMainCharacterInventoryService Service(TextAsset seed, string saveId,
            MemoryStore store, MemoryStore legacy = null) =>
            new ProjectXStandaloneMainCharacterInventoryService(seed, 0, 0, store.Location, saveId, store, legacy);

        private static void Pass(ICollection<string> cases, string value) => cases.Add("PASS: " + value);

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static string Sha(string value)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty)))
                    .Replace("-", string.Empty);
        }
    }
}
