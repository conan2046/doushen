using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class ProjectXStandaloneLoginDefaults
    {
        public int schema_version;
        public string logical_id;
        public string account;
        public string password;
        public string entry_ui;
        public int ui_parameter;
        public string source_path;
        public string source_sha256;
    }

    [Serializable] internal sealed class ProjectXRuntimeCatalog
    {
        public string schema_version;
        public string profile;
        public string build_id;
        public string validation_report_sha256;
        public ProjectXRuntimeCatalogEntry[] tables;
    }

    [Serializable] internal sealed class ProjectXRuntimeCatalogEntry
    {
        public string logical_id;
        public string file;
        public string content_sha256;
        public string schema_sha256;
        public string source_sha256;
    }

    public sealed class ProjectXStandaloneDataService
    {
        private readonly string profileRoot;
        private readonly ProjectXRuntimeCatalog catalog;

        public ProjectXStandaloneDataService(string profile)
        {
            if (string.IsNullOrWhiteSpace(profile)) throw new ArgumentException("Profile is required.", nameof(profile));
            profileRoot = Path.Combine(Application.streamingAssetsPath, "ProjectX", "Data", profile);
            string catalogPath = Path.Combine(profileRoot, "catalog.json");
            if (!File.Exists(catalogPath)) throw new FileNotFoundException("Standalone data catalog missing.", catalogPath);
            CatalogSha256 = Sha256(catalogPath);
            catalog = JsonUtility.FromJson<ProjectXRuntimeCatalog>(File.ReadAllText(catalogPath, Encoding.UTF8));
            if (catalog == null || catalog.schema_version != "projectx-runtime-catalog-v1" || catalog.profile != profile)
                throw new InvalidDataException("Standalone data catalog identity is invalid.");
        }

        public string CatalogSha256 { get; }

        public string LoadTableJson(string logicalId)
        {
            if (string.IsNullOrWhiteSpace(logicalId)) throw new ArgumentException("Logical table ID is required.", nameof(logicalId));
            ProjectXRuntimeCatalogEntry match = null;
            foreach (ProjectXRuntimeCatalogEntry entry in catalog.tables ?? Array.Empty<ProjectXRuntimeCatalogEntry>())
            {
                if (entry.logical_id != logicalId) continue;
                if (match != null) throw new InvalidDataException("Duplicate logical table ID: " + logicalId);
                match = entry;
            }
            if (match == null) throw new FileNotFoundException("Logical table is not published: " + logicalId);
            string fullPath = Path.GetFullPath(Path.Combine(profileRoot, match.file));
            string fullRoot = Path.GetFullPath(profileRoot) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Catalog path escaped the profile root.");
            if (!File.Exists(fullPath) || !string.Equals(Sha256(fullPath), match.content_sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Published table is missing or its SHA drifted: " + logicalId);
            return File.ReadAllText(fullPath, Encoding.UTF8);
        }

        public ProjectXStandaloneLoginDefaults LoadLoginDefaults()
        {
            ProjectXStandaloneLoginDefaults value = JsonUtility.FromJson<ProjectXStandaloneLoginDefaults>(
                LoadTableJson("standalone.login_defaults"));
            if (value == null || value.logical_id != "standalone.login_defaults" ||
                string.IsNullOrEmpty(value.account) || string.IsNullOrEmpty(value.entry_ui))
                throw new InvalidDataException("Standalone login defaults failed runtime validation.");
            return value;
        }

        internal static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }

    [Serializable]
    public sealed class ProjectXStandaloneProfile
    {
        public int schemaVersion = 1;
        public string account;
        public string password;
        public string entryUi;
        public int uiParameter;
        public int revision;
    }

    public sealed class ProjectXStandaloneProfileService
    {
        public ProjectXStandaloneProfileService()
        {
            ProfilePath = Path.Combine(Application.persistentDataPath, "ProjectX", "Profiles", "singleplayer.json");
        }

        public string ProfilePath { get; }

        public ProjectXStandaloneProfile Ensure(ProjectXStandaloneLoginDefaults defaults)
        {
            if (File.Exists(ProfilePath)) return Load();
            var profile = new ProjectXStandaloneProfile
            {
                account = defaults.account,
                password = defaults.password,
                entryUi = defaults.entry_ui,
                uiParameter = defaults.ui_parameter,
                revision = 0,
            };
            Save(profile);
            return profile;
        }

        public ProjectXStandaloneProfile Load()
        {
            if (!File.Exists(ProfilePath)) throw new FileNotFoundException("Standalone profile missing.", ProfilePath);
            ProjectXStandaloneProfile profile = JsonUtility.FromJson<ProjectXStandaloneProfile>(File.ReadAllText(ProfilePath, Encoding.UTF8));
            if (profile == null || profile.schemaVersion != 1 || string.IsNullOrEmpty(profile.account))
                throw new InvalidDataException("Standalone profile is invalid.");
            return profile;
        }

        public void Save(ProjectXStandaloneProfile profile)
        {
            if (profile == null || profile.schemaVersion != 1 || string.IsNullOrEmpty(profile.account))
                throw new InvalidDataException("Refusing to save an invalid standalone profile.");
            string directory = Path.GetDirectoryName(ProfilePath);
            Directory.CreateDirectory(directory);
            string temporary = ProfilePath + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(profile, true) + "\n", new UTF8Encoding(false));
            if (File.Exists(ProfilePath))
            {
                string backup = ProfilePath + ".replace-backup";
                try { File.Replace(temporary, ProfilePath, backup); }
                finally { if (File.Exists(backup)) File.Delete(backup); }
            }
            else File.Move(temporary, ProfilePath);
        }
    }

    public sealed class ProjectXStandaloneAcceptanceBridge : IDisposable
    {
        private readonly ProjectXStandaloneDataService data = new ProjectXStandaloneDataService("standalone-dev");
        private readonly ProjectXStandaloneProfileService profile = new ProjectXStandaloneProfileService();
        private byte[] originalBytes;
        private bool originalExisted;
        private bool fixtureActive;

        public string CatalogSha256 => data.CatalogSha256;
        public string ProfilePath => profile.ProfilePath;
        public int DataLoads { get; private set; }
        public int Saves { get; private set; }
        public int Reloads { get; private set; }

        public void BeginFixture()
        {
            if (fixtureActive) throw new InvalidOperationException("Fixture already active.");
            originalExisted = File.Exists(profile.ProfilePath);
            originalBytes = originalExisted ? File.ReadAllBytes(profile.ProfilePath) : null;
            fixtureActive = true;
        }

        public string GetDefaultAccount() { DataLoads++; return data.LoadLoginDefaults().account; }
        public string GetDefaultEntryUi() { DataLoads++; return data.LoadLoginDefaults().entry_ui; }

        public int EnsureProfile()
        {
            ProjectXStandaloneProfile value = profile.Ensure(data.LoadLoginDefaults());
            DataLoads++;
            return value.revision;
        }

        public int IncrementRevision()
        {
            ProjectXStandaloneProfile value = profile.Load();
            value.revision++;
            profile.Save(value);
            Saves++;
            return value.revision;
        }

        public int ReloadRevision()
        {
            Reloads++;
            return new ProjectXStandaloneProfileService().Load().revision;
        }

        public bool RestoreFixture()
        {
            if (!fixtureActive) return true;
            string path = profile.ProfilePath;
            if (originalExisted)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path + ".restore", originalBytes);
                if (File.Exists(path))
                {
                    string backup = path + ".restore-backup";
                    try { File.Replace(path + ".restore", path, backup); }
                    finally { if (File.Exists(backup)) File.Delete(backup); }
                }
                else File.Move(path + ".restore", path);
            }
            else if (File.Exists(path)) File.Delete(path);
            fixtureActive = false;
            bool restored = File.Exists(path) == originalExisted;
            if (restored && originalExisted)
                restored = Convert.ToBase64String(File.ReadAllBytes(path)) == Convert.ToBase64String(originalBytes);
            return restored;
        }

        public void Dispose() => RestoreFixture();
    }
}
