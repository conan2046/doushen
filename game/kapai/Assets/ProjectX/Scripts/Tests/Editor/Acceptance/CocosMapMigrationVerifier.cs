using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosMapMigrationVerifier
    {
        private const string CatalogAssetPath = "Assets/ProjectX/Migration/Data/Maps/map_catalog.json";
        private static string ReportPath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosMap/unity_map_verify_report.json"));

        [MenuItem("ProjectX/Cocos Map/Import And Verify All")]
        public static void ImportAndVerifyAll()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            TextAsset catalogAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(CatalogAssetPath);
            if (catalogAsset == null)
                throw new FileNotFoundException("Cocos map catalog was not imported", CatalogAssetPath);

            MapCatalog catalog = JsonUtility.FromJson<MapCatalog>(catalogAsset.text);
            if (catalog == null || catalog.maps == null || catalog.blocks == null)
                throw new InvalidDataException("Cocos map catalog JSON is invalid: " + CatalogAssetPath);

            int changed = ConfigureMapTextures(catalog);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            VerifyReport report = Verify(catalog, changed);

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
            Debug.Log(
                "Cocos Map Verify: images=" + report.validImages + "/" + report.expectedImages +
                ", blocks=" + report.validBlocks + "/" + report.expectedBlocks +
                ", configuredWithoutImages=" + report.configuredMapsWithoutImages +
                ", failures=" + report.failures.Count +
                ", importerChanged=" + changed +
                ". Report: " + ReportPath);
            if (report.failures.Count > 0)
                throw new InvalidDataException("Cocos map verification failed. See " + ReportPath);
        }

        private static int ConfigureMapTextures(MapCatalog catalog)
        {
            int changed = 0;
            foreach (MapEntry map in catalog.maps)
            {
                foreach (MapImageEntry image in map.images)
                {
                    TextureImporter importer = AssetImporter.GetAtPath(image.assetPath) as TextureImporter;
                    if (importer == null)
                        continue;
                    bool dirty = false;
                    if (importer.textureType != TextureImporterType.Sprite)
                    {
                        importer.textureType = TextureImporterType.Sprite;
                        dirty = true;
                    }
                    if (importer.spriteImportMode != SpriteImportMode.Single)
                    {
                        importer.spriteImportMode = SpriteImportMode.Single;
                        dirty = true;
                    }
                    if (importer.mipmapEnabled)
                    {
                        importer.mipmapEnabled = false;
                        dirty = true;
                    }
                    if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                    {
                        importer.textureCompression = TextureImporterCompression.Uncompressed;
                        dirty = true;
                    }
                    if (!Mathf.Approximately(importer.spritePixelsPerUnit, 1f))
                    {
                        importer.spritePixelsPerUnit = 1f;
                        dirty = true;
                    }
                    if (importer.wrapMode != TextureWrapMode.Clamp)
                    {
                        importer.wrapMode = TextureWrapMode.Clamp;
                        dirty = true;
                    }
                    if (importer.filterMode != FilterMode.Bilinear)
                    {
                        importer.filterMode = FilterMode.Bilinear;
                        dirty = true;
                    }
                    if (importer.maxTextureSize < 2048)
                    {
                        importer.maxTextureSize = 2048;
                        dirty = true;
                    }
                    if (!dirty)
                        continue;
                    importer.SaveAndReimport();
                    changed++;
                }
            }
            return changed;
        }

        private static VerifyReport Verify(MapCatalog catalog, int importerChanged)
        {
            VerifyReport report = new VerifyReport
            {
                generatedAt = DateTime.Now.ToString("s"),
                catalogAssetPath = CatalogAssetPath,
                expectedImages = catalog.imageFileCount,
                expectedBlocks = catalog.blockFileCount,
                configuredMapsWithoutImages = catalog.configuredMapsWithoutImages != null
                    ? catalog.configuredMapsWithoutImages.Length
                    : 0,
                importerChanged = importerChanged
            };
            if (catalog.errors != null)
            {
                foreach (string error in catalog.errors)
                    report.failures.Add("Catalog error: " + error);
            }

            foreach (MapEntry map in catalog.maps)
            {
                foreach (MapImageEntry image in map.images)
                {
                    Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(image.assetPath);
                    if (texture == null)
                    {
                        report.failures.Add("Missing imported map image: " + image.assetPath);
                        continue;
                    }
                    if (texture.width != image.width || texture.height != image.height)
                    {
                        report.failures.Add(
                            image.assetPath + " dimensions " + texture.width + "x" + texture.height +
                            " != source " + image.width + "x" + image.height);
                        continue;
                    }
                    if (!VerifyHash(image.assetPath, image.sha256, out string hashFailure))
                    {
                        report.failures.Add(hashFailure);
                        continue;
                    }
                    report.validImages++;
                }
            }

            foreach (MapBlockEntry block in catalog.blocks)
            {
                TextAsset asset = AssetDatabase.LoadAssetAtPath<TextAsset>(block.assetPath);
                if (asset == null || asset.bytes == null || asset.bytes.Length < 5)
                {
                    report.failures.Add("Missing or truncated map block: " + block.assetPath);
                    continue;
                }
                int width = asset.bytes[0] | asset.bytes[1] << 8;
                int height = asset.bytes[2] | asset.bytes[3] << 8;
                int requiredBytes = 4 + (width * height + 7) / 8;
                if (width != block.gridWidth || height != block.gridHeight || asset.bytes.Length < requiredBytes)
                {
                    report.failures.Add(
                        block.assetPath + " grid/length mismatch: imported=" + width + "x" + height +
                        ", source=" + block.gridWidth + "x" + block.gridHeight +
                        ", bytes=" + asset.bytes.Length + ", required=" + requiredBytes);
                    continue;
                }
                if (!VerifyHash(block.assetPath, block.sha256, out string hashFailure))
                {
                    report.failures.Add(hashFailure);
                    continue;
                }
                report.validBlocks++;
                report.walkableTiles += block.walkableCount;
                report.blockedTiles += block.blockedCount;
                report.shelterPairs += block.shelterPairCount;
            }
            return report;
        }

        private static bool VerifyHash(string assetPath, string expected, out string failure)
        {
            string absolute = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(absolute))
            {
                string actual = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToLowerInvariant();
                if (string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
                {
                    failure = string.Empty;
                    return true;
                }
                failure = assetPath + " SHA-256 mismatch: " + actual + " != " + expected;
                return false;
            }
        }

        [Serializable]
        private sealed class MapCatalog
        {
            public int imageFileCount;
            public int blockFileCount;
            public int[] configuredMapsWithoutImages;
            public MapEntry[] maps;
            public MapBlockEntry[] blocks;
            public string[] errors;
        }

        [Serializable]
        private sealed class MapEntry
        {
            public int mapId;
            public MapImageEntry[] images;
        }

        [Serializable]
        private sealed class MapImageEntry
        {
            public string assetPath;
            public int width;
            public int height;
            public string sha256;
        }

        [Serializable]
        private sealed class MapBlockEntry
        {
            public string assetPath;
            public int gridWidth;
            public int gridHeight;
            public int walkableCount;
            public int blockedCount;
            public int shelterPairCount;
            public string sha256;
        }

        [Serializable]
        private sealed class VerifyReport
        {
            public string generatedAt;
            public string catalogAssetPath;
            public int expectedImages;
            public int validImages;
            public int expectedBlocks;
            public int validBlocks;
            public int configuredMapsWithoutImages;
            public int walkableTiles;
            public int blockedTiles;
            public int shelterPairs;
            public int importerChanged;
            public List<string> failures = new List<string>();
        }
    }
}
