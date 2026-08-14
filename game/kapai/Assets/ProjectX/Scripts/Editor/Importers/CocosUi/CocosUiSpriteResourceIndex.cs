using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public sealed class CocosUiSpriteResourceIndex
    {
        public const string DefaultAssetPath = "Assets/ProjectX/CocosAssets/cocos_sprite_index.json";

        private readonly string resRoot;
        private readonly Dictionary<string, string> spritesByKey = new Dictionary<string, string>();
        private readonly Dictionary<string, string> directTexturesByPath = new Dictionary<string, string>();
        private readonly Dictionary<string, CocosScale9SpriteIndexEntry> scale9SpritesByKey = new Dictionary<string, CocosScale9SpriteIndexEntry>();

        private CocosUiSpriteResourceIndex(CocosSpriteIndexDocument doc)
        {
            resRoot = NormalizePath(doc.resRoot);

            if (doc.sprites != null)
            {
                foreach (CocosSpriteIndexEntry sprite in doc.sprites)
                {
                    if (!string.IsNullOrEmpty(sprite.key) && !string.IsNullOrEmpty(sprite.assetPath))
                        spritesByKey[sprite.key] = NormalizePath(sprite.assetPath);
                }
            }

            if (doc.directTextures != null)
            {
                foreach (CocosDirectTextureEntry texture in doc.directTextures)
                {
                    if (!string.IsNullOrEmpty(texture.texture) && !string.IsNullOrEmpty(texture.assetPath))
                        directTexturesByPath[NormalizePath(texture.texture)] = NormalizePath(texture.assetPath);
                }
            }

            if (doc.scale9Sprites != null)
            {
                foreach (CocosScale9SpriteIndexEntry sprite in doc.scale9Sprites)
                {
                    if (string.IsNullOrEmpty(sprite.assetPath) || string.IsNullOrEmpty(sprite.borderKey))
                        continue;

                    string lookupKey = Scale9LookupKey(sprite.key, sprite.texture, sprite.borderKey);
                    if (!string.IsNullOrEmpty(lookupKey))
                    {
                        sprite.assetPath = NormalizePath(sprite.assetPath);
                        scale9SpritesByKey[lookupKey] = sprite;
                    }
                }
            }
        }

        public static CocosUiSpriteResourceIndex LoadDefault()
        {
            TextAsset text = AssetDatabase.LoadAssetAtPath<TextAsset>(DefaultAssetPath);
            if (text == null)
            {
                string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../", DefaultAssetPath.Substring("Assets/".Length)));
                if (!File.Exists(fullPath))
                {
                    Debug.LogWarning("Cocos UI Importer: sprite index not found: " + DefaultAssetPath);
                    return new CocosUiSpriteResourceIndex(new CocosSpriteIndexDocument());
                }

                return new CocosUiSpriteResourceIndex(JsonUtility.FromJson<CocosSpriteIndexDocument>(File.ReadAllText(fullPath)));
            }

            return new CocosUiSpriteResourceIndex(JsonUtility.FromJson<CocosSpriteIndexDocument>(text.text));
        }

        public IEnumerable<string> AllAssetPaths
        {
            get
            {
                foreach (string value in spritesByKey.Values)
                    yield return value;
                foreach (string value in directTexturesByPath.Values)
                    yield return value;
                foreach (CocosScale9SpriteIndexEntry value in scale9SpritesByKey.Values)
                    yield return value.assetPath;
            }
        }

        public Sprite ResolveSprite(CocosRendererResource renderer)
        {
            string assetPath = FindAssetPath(renderer);
            if (string.IsNullOrEmpty(assetPath))
                return null;
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        public Sprite ResolveSprite(CocosRendererResource renderer, CocosRect capInsets)
        {
            string assetPath = FindAssetPath(renderer, capInsets);
            if (string.IsNullOrEmpty(assetPath))
                return null;
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        public string FindAssetPath(CocosRendererResource renderer)
        {
            if (renderer == null || string.IsNullOrEmpty(renderer.texture))
                return null;

            string textureRel = TextureRelativePath(renderer.texture);
            CocosSpriteFrame spriteFrame = renderer.spriteFrame;
            if (spriteFrame != null && spriteFrame.rect.w > 0f && spriteFrame.rect.h > 0f)
            {
                string key = RectKey(textureRel, spriteFrame.rect, spriteFrame.rotated);
                string assetPath;
                if (spritesByKey.TryGetValue(key, out assetPath))
                    return assetPath;

                // A framed renderer points at one region of an atlas. Falling
                // back to the atlas texture itself renders the full sheet and
                // silently turns a missing extraction into a visually corrupt
                // prefab. Keep it unresolved so verification fails loudly.
                // Native Cocos also reports a full-size SpriteFrame for plain
                // PNG files (for example Default/ImageFile.png). That case is
                // not an atlas fallback and remains a valid direct texture.
                if (IsDirectFullTextureFrame(renderer) &&
                    directTexturesByPath.TryGetValue(textureRel, out assetPath))
                    return assetPath;
                return null;
            }

            string directAssetPath;
            return directTexturesByPath.TryGetValue(textureRel, out directAssetPath) ? directAssetPath : null;
        }

        public string FindAssetPath(CocosRendererResource renderer, CocosRect capInsets)
        {
            if (renderer == null || !HasCapInsets(capInsets))
                return FindAssetPath(renderer);

            Vector4 border = ToUnityBorder(renderer, capInsets);
            if (border == Vector4.zero)
                return FindAssetPath(renderer);

            string textureRel = TextureRelativePath(renderer.texture);
            CocosSpriteFrame spriteFrame = renderer.spriteFrame;
            string spriteKey = null;
            if (spriteFrame != null && spriteFrame.rect.w > 0f && spriteFrame.rect.h > 0f)
                spriteKey = RectKey(textureRel, spriteFrame.rect, spriteFrame.rotated);

            CocosScale9SpriteIndexEntry entry;
            string borderKey = BorderKey(border);
            string lookupKey = Scale9LookupKey(spriteKey, null, borderKey);
            if (!string.IsNullOrEmpty(lookupKey) && scale9SpritesByKey.TryGetValue(lookupKey, out entry))
                return entry.assetPath;

            lookupKey = Scale9LookupKey(null, textureRel, borderKey);
            if (!string.IsNullOrEmpty(lookupKey) && scale9SpritesByKey.TryGetValue(lookupKey, out entry))
                return entry.assetPath;

            return FindAssetPath(renderer);
        }

        public Vector4 ExpectedBorder(CocosRendererResource renderer, CocosRect capInsets)
        {
            return renderer == null || !HasCapInsets(capInsets) ? Vector4.zero : ToUnityBorder(renderer, capInsets);
        }

        public IEnumerable<CocosSpriteImportSetting> ImportSettings
        {
            get
            {
                HashSet<string> seen = new HashSet<string>();
                foreach (string value in spritesByKey.Values)
                {
                    if (seen.Add(value))
                        yield return new CocosSpriteImportSetting(value, Vector4.zero);
                }
                foreach (string value in directTexturesByPath.Values)
                {
                    if (seen.Add(value))
                        yield return new CocosSpriteImportSetting(value, Vector4.zero);
                }
                foreach (CocosScale9SpriteIndexEntry value in scale9SpritesByKey.Values)
                {
                    if (seen.Add(value.assetPath))
                        yield return new CocosSpriteImportSetting(value.assetPath, value.border.ToVector4());
                }
            }
        }

        private string TextureRelativePath(string texturePath)
        {
            string value = NormalizePath(texturePath);
            if (!string.IsNullOrEmpty(resRoot) &&
                value.StartsWith(resRoot + "/", StringComparison.OrdinalIgnoreCase))
            {
                return value.Substring(resRoot.Length + 1);
            }

            string[] markers =
            {
                "/client/ProjectX/simulator/win32/res/",
                "/client/ProjectX/res/",
                "/steam_game/game/res/"
            };
            foreach (string marker in markers)
            {
                int markerIndex = value.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (markerIndex >= 0)
                    return value.Substring(markerIndex + marker.Length);
            }

            return value;
        }

        private static string RectKey(string textureRel, CocosRect rect, bool rotated)
        {
            return string.Format(
                "{0}|{1}|{2}|{3}|{4}|{5}",
                textureRel,
                Mathf.RoundToInt(rect.x),
                Mathf.RoundToInt(rect.y),
                Mathf.RoundToInt(rect.w),
                Mathf.RoundToInt(rect.h),
                rotated ? 1 : 0);
        }

        private static string NormalizePath(string value)
        {
            return string.IsNullOrEmpty(value) ? string.Empty : value.Replace("\\", "/");
        }

        private static bool HasCapInsets(CocosRect rect)
        {
            return rect.w > 0f && rect.h > 0f;
        }

        public static bool IsDirectFullTextureFrame(CocosRendererResource renderer)
        {
            if (renderer == null || renderer.spriteFrame == null)
                return false;
            CocosRect rect = renderer.spriteFrame.rect;
            CocosSize size = renderer.spriteFrame.originalSize;
            return Mathf.RoundToInt(rect.x) == 0 && Mathf.RoundToInt(rect.y) == 0 &&
                   Mathf.RoundToInt(rect.w) == Mathf.RoundToInt(size.w) &&
                   Mathf.RoundToInt(rect.h) == Mathf.RoundToInt(size.h);
        }

        private static Vector4 ToUnityBorder(CocosRendererResource renderer, CocosRect capInsets)
        {
            float sourceWidth = renderer.spriteFrame != null ? renderer.spriteFrame.originalSize.w : renderer.contentSize.w;
            float sourceHeight = renderer.spriteFrame != null ? renderer.spriteFrame.originalSize.h : renderer.contentSize.h;
            sourceWidth = Mathf.Max(sourceWidth, capInsets.x + capInsets.w);
            sourceHeight = Mathf.Max(sourceHeight, capInsets.y + capInsets.h);

            float left = Mathf.Max(0f, capInsets.x);
            float bottom = Mathf.Max(0f, capInsets.y);
            float right = Mathf.Max(0f, sourceWidth - capInsets.x - capInsets.w);
            float top = Mathf.Max(0f, sourceHeight - capInsets.y - capInsets.h);
            return new Vector4(left, bottom, right, top);
        }

        private static string BorderKey(Vector4 border)
        {
            return string.Format(
                "{0}|{1}|{2}|{3}",
                Mathf.RoundToInt(border.x),
                Mathf.RoundToInt(border.y),
                Mathf.RoundToInt(border.z),
                Mathf.RoundToInt(border.w));
        }

        private static string Scale9LookupKey(string spriteKey, string texture, string borderKey)
        {
            if (!string.IsNullOrEmpty(spriteKey))
                return "sprite|" + spriteKey + "|" + borderKey;
            if (!string.IsNullOrEmpty(texture))
                return "direct|" + NormalizePath(texture) + "|" + borderKey;
            return string.Empty;
        }
    }

    public static class CocosUiSpriteImportSettings
    {
        public static void ConfigureGeneratedSprites(
            CocosUiSpriteResourceIndex index,
            IReadOnlyDictionary<string, Vector4> bordersByAssetPath)
        {
            int changed = 0;
            HashSet<string> seen = new HashSet<string>();
            foreach (CocosSpriteImportSetting setting in index.ImportSettings)
            {
                string assetPath = setting.assetPath;
                if (string.IsNullOrEmpty(assetPath) || !seen.Add(assetPath))
                    continue;

                TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null)
                    continue;

                Vector4 border = setting.border;
                if (border == Vector4.zero && bordersByAssetPath != null)
                    bordersByAssetPath.TryGetValue(assetPath, out border);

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
                if (!importer.alphaIsTransparency)
                {
                    importer.alphaIsTransparency = true;
                    dirty = true;
                }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    dirty = true;
                }
                TextureImporterSettings textureSettings = new TextureImporterSettings();
                importer.ReadTextureSettings(textureSettings);
                if (textureSettings.spriteMeshType != SpriteMeshType.FullRect)
                {
                    textureSettings.spriteMeshType = SpriteMeshType.FullRect;
                    importer.SetTextureSettings(textureSettings);
                    dirty = true;
                }
                if (!Mathf.Approximately(importer.spritePixelsPerUnit, 100f))
                {
                    importer.spritePixelsPerUnit = 100f;
                    dirty = true;
                }
                if (importer.spriteBorder != border)
                {
                    importer.spriteBorder = border;
                    dirty = true;
                }

                if (!dirty)
                    continue;

                importer.SaveAndReimport();
                changed++;
            }

            Debug.Log("Cocos UI Importer: configured sprite import settings, changed=" + changed);
        }

    }

    public static class CocosUiResourceBorderCollector
    {
        public static Dictionary<string, Vector4> Collect(IEnumerable<CocosUiDump> dumps, CocosUiSpriteResourceIndex index)
        {
            Dictionary<string, Vector4> borders = new Dictionary<string, Vector4>();
            foreach (CocosUiDump dump in dumps)
            {
                if (dump != null && dump.root != null)
                    CollectNode(dump.root, index, borders);
            }
            return borders;
        }

        private static void CollectNode(CocosUiNode node, CocosUiSpriteResourceIndex index, Dictionary<string, Vector4> borders)
        {
            CocosNodeResources resources = node.resources;
            if (resources != null)
            {
                if (resources.scale9Enabled)
                {
                    AddBorder(index, borders, resources.renderer, resources.capInsets);
                    AddBorder(index, borders, resources.normal, resources.normalCapInsets);
                    AddBorder(index, borders, resources.pressed, resources.pressedCapInsets);
                    AddBorder(index, borders, resources.disabled, resources.disabledCapInsets);
                }
            }

            if (node.children != null)
            {
                foreach (CocosUiNode child in node.children)
                    CollectNode(child, index, borders);
            }
        }

        private static void AddBorder(
            CocosUiSpriteResourceIndex index,
            Dictionary<string, Vector4> borders,
            CocosRendererResource renderer,
            CocosRect capInsets)
        {
            if (renderer == null || capInsets.w <= 0f || capInsets.h <= 0f)
                return;

            string assetPath = index.FindAssetPath(renderer);
            if (string.IsNullOrEmpty(assetPath))
                return;

            Vector4 border = ToUnityBorder(renderer, capInsets);
            if (border == Vector4.zero)
                return;

            Vector4 existing;
            if (borders.TryGetValue(assetPath, out existing))
                borders[assetPath] = new Vector4(
                    Mathf.Max(existing.x, border.x),
                    Mathf.Max(existing.y, border.y),
                    Mathf.Max(existing.z, border.z),
                    Mathf.Max(existing.w, border.w));
            else
                borders[assetPath] = border;
        }

        private static Vector4 ToUnityBorder(CocosRendererResource renderer, CocosRect capInsets)
        {
            float sourceWidth = renderer.spriteFrame != null ? renderer.spriteFrame.originalSize.w : renderer.contentSize.w;
            float sourceHeight = renderer.spriteFrame != null ? renderer.spriteFrame.originalSize.h : renderer.contentSize.h;
            sourceWidth = Mathf.Max(sourceWidth, capInsets.x + capInsets.w);
            sourceHeight = Mathf.Max(sourceHeight, capInsets.y + capInsets.h);

            float left = Mathf.Max(0f, capInsets.x);
            float bottom = Mathf.Max(0f, capInsets.y);
            float right = Mathf.Max(0f, sourceWidth - capInsets.x - capInsets.w);
            float top = Mathf.Max(0f, sourceHeight - capInsets.y - capInsets.h);
            return new Vector4(left, bottom, right, top);
        }
    }

    [Serializable]
    internal sealed class CocosSpriteIndexDocument
    {
        public string resRoot;
        public List<CocosSpriteIndexEntry> sprites;
        public List<CocosDirectTextureEntry> directTextures;
        public List<CocosScale9SpriteIndexEntry> scale9Sprites;
    }

    [Serializable]
    internal sealed class CocosSpriteIndexEntry
    {
        public string key;
        public string assetPath;
    }

    [Serializable]
    internal sealed class CocosDirectTextureEntry
    {
        public string texture;
        public string assetPath;
    }

    [Serializable]
    internal sealed class CocosScale9SpriteIndexEntry
    {
        public string key;
        public string texture;
        public string borderKey;
        public CocosSpriteBorder border;
        public string assetPath;
    }

    [Serializable]
    internal struct CocosSpriteBorder
    {
        public float x;
        public float y;
        public float z;
        public float w;

        public Vector4 ToVector4()
        {
            return new Vector4(x, y, z, w);
        }
    }

    public struct CocosSpriteImportSetting
    {
        public readonly string assetPath;
        public readonly Vector4 border;

        public CocosSpriteImportSetting(string assetPath, Vector4 border)
        {
            this.assetPath = assetPath;
            this.border = border;
        }
    }
}
