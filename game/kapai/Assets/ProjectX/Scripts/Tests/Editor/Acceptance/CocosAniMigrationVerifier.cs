using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosAniMigrationVerifier
    {
        private static readonly string[] RequiredDirectories =
        {
            "hero", "Monster", "NPC", "Ride", "shenqi", "Skill", "UI", "Wings"
        };

        private static string ResourceRoot =>
            Path.Combine(Application.streamingAssetsPath, CocosAniPlayer.StreamingRoot);

        private static string ReportPath => Path.GetFullPath(Path.Combine(
            Application.dataPath, "../../../Generated/CocosAni/ani_migration_report.json"));

        [MenuItem("ProjectX/Cocos ANI/Validate Copied ANI Resources")]
        public static void ValidateCopiedResources()
        {
            AniMigrationReport report = BuildReport();
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
            AssetDatabase.Refresh();

            string summary = "Cocos ANI validation: ani=" + report.aniFiles +
                             ", png=" + report.pngFiles +
                             ", parsed=" + report.parsedAniFiles +
                             ", errors=" + report.errors.Count +
                             ". Report: " + ReportPath.Replace('\\', '/');
            if (report.errors.Count > 0)
                Debug.LogError(summary);
            else
                Debug.Log(summary);
        }

        public static AniMigrationReport BuildReport()
        {
            AniMigrationReport report = new AniMigrationReport
            {
                generatedAt = DateTime.Now.ToString("s"),
                resourceRoot = ResourceRoot.Replace('\\', '/'),
                directories = new List<AniDirectoryReport>(),
                errors = new List<string>()
            };

            foreach (string directoryName in RequiredDirectories)
            {
                string directory = Path.Combine(ResourceRoot, directoryName);
                AniDirectoryReport directoryReport = new AniDirectoryReport { name = directoryName };
                report.directories.Add(directoryReport);
                if (!Directory.Exists(directory))
                {
                    report.errors.Add("Missing directory: " + directoryName);
                    continue;
                }

                string[] aniFiles = Directory.GetFiles(directory, "*.ani", SearchOption.AllDirectories);
                string[] pngFiles = Directory.GetFiles(directory, "*.png", SearchOption.AllDirectories);
                directoryReport.aniFiles = aniFiles.Length;
                directoryReport.pngFiles = pngFiles.Length;
                directoryReport.bytes = aniFiles.Concat(pngFiles).Sum(path => new FileInfo(path).Length);
                report.aniFiles += aniFiles.Length;
                report.pngFiles += pngFiles.Length;
                report.bytes += directoryReport.bytes;

                foreach (string aniPath in aniFiles)
                {
                    try
                    {
                        CocosAniData data = CocosAniData.Parse(File.ReadAllBytes(aniPath));
                        report.parsedAniFiles++;
                        directoryReport.parsedAniFiles++;
                        report.modules += data.modules.Length;
                        report.frames += data.frames.Length;
                        report.actions += data.actions.Length;
                    }
                    catch (Exception exception)
                    {
                        string relative = aniPath.Substring(ResourceRoot.Length).TrimStart(Path.DirectorySeparatorChar);
                        report.errors.Add(relative.Replace('\\', '/') + ": " + exception.Message);
                    }
                }
            }

            return report;
        }

        [Serializable]
        public sealed class AniMigrationReport
        {
            public string generatedAt;
            public string resourceRoot;
            public int aniFiles;
            public int pngFiles;
            public int parsedAniFiles;
            public long bytes;
            public long modules;
            public long frames;
            public long actions;
            public List<AniDirectoryReport> directories;
            public List<string> errors;
        }

        [Serializable]
        public sealed class AniDirectoryReport
        {
            public string name;
            public int aniFiles;
            public int pngFiles;
            public int parsedAniFiles;
            public long bytes;
        }
    }
}
