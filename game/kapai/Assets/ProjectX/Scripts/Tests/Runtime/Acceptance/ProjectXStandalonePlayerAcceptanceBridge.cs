using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable] internal sealed class ProjectXPlayerFixtureState
    {
        public string schemaVersion = "projectx-player-fixture-v1";
        public bool originalExisted;
        public string originalSha256;
        public int initialRevision;
        public int expectedRevision;
        public string phaseASaveSha256;
    }

    [Serializable] internal sealed class ProjectXPlayerPhaseReport
    {
        public string schemaVersion = "projectx-player-phase-report-v1";
        public string generatedAtUtc;
        public string phase;
        public bool success;
        public int processId;
        public string profilePath;
        public string catalogSha256;
        public string logicalTableId = "standalone.login_defaults";
        public string account;
        public string targetUiIdentity;
        public bool targetUiIdentityMatched;
        public bool actualTargetUiOpened;
        public string actualTargetUiStatus = "not_in_scope_data_profile_acceptance";
        public bool originalExisted;
        public string originalSha256;
        public string profileBeforeSha256;
        public string profileAfterSha256;
        public string profileRestoredSha256;
        public int initialRevision;
        public int expectedRevision;
        public int observedRevision;
        public bool restartPersistenceVerified;
        public bool fixtureRestored;
        public int residualTemporaryFiles;
        public List<string> errors = new List<string>();
        public List<string> warnings = new List<string>();
    }

    public sealed class ProjectXStandalonePlayerAcceptanceBridge
    {
        private const string FixtureName = "fixture_state.json";
        private const string BackupName = "original_profile.bin";
        private readonly string acceptanceDirectory;
        private readonly ProjectXStandaloneDataService dataService = new ProjectXStandaloneDataService("standalone-dev");
        private readonly ProjectXStandaloneProfileService profileService = new ProjectXStandaloneProfileService();

        public ProjectXStandalonePlayerAcceptanceBridge(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Acceptance directory is required.", nameof(directory));
            acceptanceDirectory = Path.GetFullPath(directory);
            Directory.CreateDirectory(acceptanceDirectory);
        }

        public string LastReportPath { get; private set; }
        public string ScreenshotPath => Path.Combine(acceptanceDirectory, "phase_b_target_identity.png");

        public bool RunPhaseA()
        {
            var report = NewReport("A");
            try
            {
                DeleteExact("phase_a_runtime.json");
                DeleteExact("phase_b_runtime.json");
                DeleteExact("phase_b_target_identity.png");
                string profilePath = profileService.ProfilePath;
                bool originalExisted = File.Exists(profilePath);
                byte[] originalBytes = originalExisted ? File.ReadAllBytes(profilePath) : null;
                if (originalExisted) File.WriteAllBytes(Path.Combine(acceptanceDirectory, BackupName), originalBytes);
                else DeleteExact(BackupName);

                ProjectXStandaloneLoginDefaults defaults = dataService.LoadLoginDefaults();
                ProjectXStandaloneProfile profile = profileService.Ensure(defaults);
                report.originalExisted = originalExisted;
                report.originalSha256 = originalExisted ? ShaBytes(originalBytes) : "MISSING";
                report.profileBeforeSha256 = File.Exists(profilePath) ? ProjectXStandaloneDataService.Sha256(profilePath) : "MISSING";
                report.initialRevision = profile.revision;
                profile.revision++;
                profileService.Save(profile);
                ProjectXStandaloneProfile saved = new ProjectXStandaloneProfileService().Load();
                report.expectedRevision = profile.revision;
                report.observedRevision = saved.revision;
                report.profileAfterSha256 = ProjectXStandaloneDataService.Sha256(profilePath);
                report.account = saved.account;
                report.targetUiIdentity = saved.entryUi;
                report.targetUiIdentityMatched = saved.entryUi == "Login.LoginUI";
                if (saved.revision != profile.revision) report.errors.Add("Phase A save reload revision mismatch.");
                if (saved.account != defaults.account) report.errors.Add("Phase A account drifted from catalog defaults.");
                if (!report.targetUiIdentityMatched) report.errors.Add("Phase A target UI identity mismatch.");

                var fixture = new ProjectXPlayerFixtureState
                {
                    originalExisted = originalExisted,
                    originalSha256 = report.originalSha256,
                    initialRevision = report.initialRevision,
                    expectedRevision = report.expectedRevision,
                    phaseASaveSha256 = report.profileAfterSha256,
                };
                WriteJson(Path.Combine(acceptanceDirectory, FixtureName), fixture);
                report.success = report.errors.Count == 0 && report.warnings.Count == 0;
            }
            catch (Exception exception) { report.errors.Add(exception.ToString()); }
            WritePhaseReport(report);
            return report.success;
        }

        public bool RunPhaseB()
        {
            var report = NewReport("B");
            ProjectXPlayerFixtureState fixture = null;
            try
            {
                string fixturePath = Path.Combine(acceptanceDirectory, FixtureName);
                if (!File.Exists(fixturePath)) throw new FileNotFoundException("Phase A fixture state missing.", fixturePath);
                fixture = JsonUtility.FromJson<ProjectXPlayerFixtureState>(File.ReadAllText(fixturePath, Encoding.UTF8));
                if (fixture == null || fixture.schemaVersion != "projectx-player-fixture-v1")
                    throw new InvalidDataException("Phase A fixture state is invalid.");
                ProjectXStandaloneLoginDefaults defaults = dataService.LoadLoginDefaults();
                ProjectXStandaloneProfile loaded = profileService.Load();
                report.originalExisted = fixture.originalExisted;
                report.originalSha256 = fixture.originalSha256;
                report.profileBeforeSha256 = ProjectXStandaloneDataService.Sha256(profileService.ProfilePath);
                report.initialRevision = fixture.initialRevision;
                report.expectedRevision = fixture.expectedRevision;
                report.observedRevision = loaded.revision;
                report.account = loaded.account;
                report.targetUiIdentity = loaded.entryUi;
                report.targetUiIdentityMatched = loaded.entryUi == "Login.LoginUI";
                report.restartPersistenceVerified = loaded.revision == fixture.expectedRevision &&
                    report.profileBeforeSha256 == fixture.phaseASaveSha256;
                if (!report.restartPersistenceVerified) report.errors.Add("Phase B did not observe the exact Phase A save.");
                if (loaded.account != defaults.account) report.errors.Add("Phase B account drifted from catalog defaults.");
                if (!report.targetUiIdentityMatched) report.errors.Add("Phase B target UI identity mismatch.");
            }
            catch (Exception exception) { report.errors.Add(exception.ToString()); }
            finally
            {
                try
                {
                    RestoreFixture(fixture, report);
                }
                catch (Exception restoreException) { report.errors.Add("RESTORE: " + restoreException); }
            }
            report.success = report.errors.Count == 0 && report.warnings.Count == 0 &&
                report.restartPersistenceVerified && report.fixtureRestored && report.residualTemporaryFiles == 0;
            WritePhaseReport(report);
            return report.success;
        }

        private ProjectXPlayerPhaseReport NewReport(string phase) => new ProjectXPlayerPhaseReport
        {
            generatedAtUtc = DateTime.UtcNow.ToString("O"),
            phase = phase,
            processId = System.Diagnostics.Process.GetCurrentProcess().Id,
            profilePath = profileService.ProfilePath.Replace('\\', '/'),
            catalogSha256 = dataService.CatalogSha256,
        };

        private void RestoreFixture(ProjectXPlayerFixtureState fixture, ProjectXPlayerPhaseReport report)
        {
            if (fixture == null) throw new InvalidOperationException("Cannot restore without Phase A fixture state.");
            string profilePath = profileService.ProfilePath;
            string backupPath = Path.Combine(acceptanceDirectory, BackupName);
            if (fixture.originalExisted)
            {
                if (!File.Exists(backupPath)) throw new FileNotFoundException("Original profile backup missing.", backupPath);
                byte[] backup = File.ReadAllBytes(backupPath);
                if (ShaBytes(backup) != fixture.originalSha256) throw new InvalidDataException("Original profile backup SHA mismatch.");
                Directory.CreateDirectory(Path.GetDirectoryName(profilePath));
                string restorePath = profilePath + ".acceptance-restore";
                File.WriteAllBytes(restorePath, backup);
                if (File.Exists(profilePath))
                {
                    string replaceBackup = profilePath + ".acceptance-replace-backup";
                    try { File.Replace(restorePath, profilePath, replaceBackup); }
                    finally { if (File.Exists(replaceBackup)) File.Delete(replaceBackup); }
                }
                else File.Move(restorePath, profilePath);
                report.profileRestoredSha256 = ProjectXStandaloneDataService.Sha256(profilePath);
                report.fixtureRestored = report.profileRestoredSha256 == fixture.originalSha256;
            }
            else
            {
                if (File.Exists(profilePath)) File.Delete(profilePath);
                report.profileRestoredSha256 = "MISSING";
                report.fixtureRestored = !File.Exists(profilePath);
            }
            DeleteExact(BackupName);
            DeleteExact(FixtureName);
            report.residualTemporaryFiles = CountResidualFiles(profilePath);
            if (!report.fixtureRestored) report.errors.Add("Fixture restoration SHA mismatch.");
            if (report.residualTemporaryFiles != 0) report.errors.Add("Temporary profile files remain after restore.");
        }

        private static int CountResidualFiles(string profilePath)
        {
            string directory = Path.GetDirectoryName(profilePath);
            if (!Directory.Exists(directory)) return 0;
            int count = 0;
            foreach (string path in Directory.GetFiles(directory, "singleplayer.json.*"))
                if (path.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) ||
                    path.Contains("backup") || path.Contains("restore")) count++;
            return count;
        }

        private void WritePhaseReport(ProjectXPlayerPhaseReport report)
        {
            LastReportPath = Path.Combine(acceptanceDirectory, "phase_" + report.phase.ToLowerInvariant() + "_runtime.json");
            WriteJson(LastReportPath, report);
        }

        private static void WriteJson(string path, object value)
        {
            string temporary = path + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(value, true) + "\n", new UTF8Encoding(false));
            if (File.Exists(path)) File.Delete(path);
            File.Move(temporary, path);
        }

        private void DeleteExact(string name)
        {
            string path = Path.Combine(acceptanceDirectory, name);
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(path + ".tmp")) File.Delete(path + ".tmp");
        }

        private static string ShaBytes(byte[] bytes)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty);
        }
    }
}
