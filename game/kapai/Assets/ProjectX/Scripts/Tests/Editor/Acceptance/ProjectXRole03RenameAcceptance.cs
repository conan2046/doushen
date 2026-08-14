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
    public static class ProjectXRole03RenameAcceptance
    {
        private const string SeedPath =
            "Assets/ProjectX/Migration/Data/RoleWindow/main_character_inventory_seed.json";
        private const string ForbiddenWordsPath =
            "Assets/ProjectX/Lua/Resources/ProjectXLua/Config/rename_forbidden_words.txt";

        [Serializable]
        private sealed class Report
        {
            public string generatedUtc;
            public int passed;
            public int failed;
            public string[] cases;
        }

        private sealed class MemoryStore : IProjectXSaveStore
        {
            public MemoryStore(string location) { Location = location; }
            public string Location { get; }
            public bool Exists => Content != null;
            public string Content { get; private set; }
            public bool FailWrites { get; set; }
            public string Read() => Content ?? throw new FileNotFoundException(Location);
            public void Write(string content)
            {
                if (FailWrites) throw new IOException("Injected Role03 save failure.");
                Content = content;
            }
        }

        [MenuItem("ProjectX/Migration/Run Role03 Rename Acceptance")]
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
                passed = cases.Count(value => value.StartsWith("PASS:", StringComparison.Ordinal)),
                failed = failed,
                cases = cases.ToArray()
            };
            string output = Path.GetFullPath(Path.Combine(Application.dataPath,
                "..", "Library", "Role03Acceptance", "role03_rename_acceptance_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(output, JsonUtility.ToJson(report, true) + "\n", new UTF8Encoding(false));
            Debug.Log("[Role03] rename acceptance report: " + output);
            if (failed != 0) throw new InvalidOperationException(cases.Last());
        }

        private static void RunCases(ICollection<string> cases)
        {
            TextAsset seed = AssetDatabase.LoadAssetAtPath<TextAsset>(SeedPath);
            TextAsset wordsAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(ForbiddenWordsPath);
            Require(seed != null && wordsAsset != null, "Role03 source assets missing");
            string[] words = wordsAsset.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            Require(words.Length == 8937 && words.Contains("毛泽东") && words.Contains("傻逼"),
                "forbidden-word source extraction mismatch");
            Pass(cases, "8937 original forbidden words loaded");

            var store = new MemoryStore("memory://role03-success");
            var service = Service(seed, store, "role03-success", words);
            ProjectXMainCharacterInventoryState initial = service.LoadOrCreate();
            int initialRevision = initial.revision;
            Require(initial.playerName == "Player" && CardCount(initial) == 1,
                "initial name or rename-card fixture mismatch");

            string[] invalidNames = { "", "Player", "1234567", "a b", "GameGM", "毛泽东" };
            string[] invalidCodes = { "EMPTY_NAME", "NAME_UNCHANGED", "INVALID_LENGTH", "ILLEGAL_NAME", "ILLEGAL_NAME", "ILLEGAL_NAME" };
            for (int i = 0; i < invalidNames.Length; i++)
            {
                string before = Sha(store.Content);
                ProjectXInventoryTransactionResult invalid = service.RenamePlayer("invalid-" + i, invalidNames[i]);
                Require(!invalid.Success && invalid.ErrorCode == invalidCodes[i] && Sha(store.Content) == before,
                    "invalid rename changed save: " + invalidNames[i]);
            }
            Pass(cases, "empty/same/length/symbol/gm/source-sensitive failures are zero-write");

            ProjectXInventoryTransactionResult success = service.RenamePlayer("rename-once", "青瞳");
            Require(success.Success && success.state.playerName == "青瞳" && CardCount(success.state) == 0 &&
                    success.state.revision == initialRevision + 1 && success.record.operation == "rename",
                "rename did not atomically change name, consume card and advance one revision");
            string committedSha = Sha(store.Content);
            ProjectXInventoryTransactionResult replay = service.RenamePlayer("rename-once", "青瞳");
            Require(replay.Success && replay.replayed && replay.state.revision == initialRevision + 1 &&
                    Sha(store.Content) == committedSha, "rename replay mutated state");
            Pass(cases, "success consumes one card and replay is idempotent");

            string noCardBefore = Sha(store.Content);
            ProjectXInventoryTransactionResult noCard = service.RenamePlayer("rename-no-card", "青瞳二");
            Require(!noCard.Success && noCard.ErrorCode == "RENAME_CARD_MISSING" &&
                    Sha(store.Content) == noCardBefore, "missing-card rename changed save");
            Pass(cases, "missing rename card is zero-write");

            var otherStore = new MemoryStore("memory://role03-other");
            var other = Service(seed, otherStore, "role03-other", words);
            ProjectXMainCharacterInventoryState otherInitial = other.LoadOrCreate();
            Require(otherInitial.playerName == "Player" && CardCount(otherInitial) == 1,
                "saveId isolation failed");
            Pass(cases, "saveId names and rename cards are isolated");

            var failingStore = new MemoryStore("memory://role03-failure");
            var failing = Service(seed, failingStore, "role03-failure", words);
            ProjectXMainCharacterInventoryState failureInitial = failing.LoadOrCreate();
            string failureSha = Sha(failingStore.Content);
            failingStore.FailWrites = true;
            ProjectXInventoryTransactionResult saveFailed = failing.RenamePlayer("rename-save-fail", "新名字");
            Require(!saveFailed.Success && saveFailed.ErrorCode == "SAVE_FAILED" &&
                    saveFailed.state.playerName == failureInitial.playerName && CardCount(saveFailed.state) == 1 &&
                    saveFailed.state.revision == failureInitial.revision && Sha(failingStore.Content) == failureSha,
                "save failure exposed partial rename or card consumption");
            Pass(cases, "injected save failure preserves old name, card, revision and SHA");
        }

        private static ProjectXStandaloneMainCharacterInventoryService Service(TextAsset seed, MemoryStore store,
            string saveId, IEnumerable<string> words) =>
            new ProjectXStandaloneMainCharacterInventoryService(seed, 0, 0, store.Location, saveId, store,
                initialPlayerName: "Player", forbiddenNameWords: words);

        private static int CardCount(ProjectXMainCharacterInventoryState state) => state.bag
            .Where(value => value.id == ProjectXStandaloneMainCharacterInventoryService.RenameCardItemId &&
                            value.type == ProjectXStandaloneMainCharacterInventoryService.RenameCardItemType &&
                            value.isEquip == 0).Sum(value => value.num);

        private static string Sha(string value)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty)))
                    .Replace("-", string.Empty);
        }

        private static void Pass(ICollection<string> cases, string value) => cases.Add("PASS: " + value);
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
