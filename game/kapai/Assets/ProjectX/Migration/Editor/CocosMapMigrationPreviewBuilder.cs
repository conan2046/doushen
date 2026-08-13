using System;
using System.IO;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectX.Migration.Editor
{
    public static class CocosMapMigrationPreviewBuilder
    {
        private const int MapId = 11;
        private const int MapWidth = 4000;
        private const int MapHeight = 2240;
        private const int Columns = 4;
        private const int SliceCount = 12;
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosMap11MigrationPreview.unity";
        private const string ImageRoot = "Assets/ProjectX/Migration/Data/Maps/Images/Map11";
        private const string BlockPath = "Assets/ProjectX/Migration/Data/Maps/Blocks/map11.bytes";

        [MenuItem("ProjectX/Cocos Map/Build Map11 Migration Preview")]
        public static void Build()
        {
            EditorSceneManager.SaveOpenScenes();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject root = new GameObject("CocosMap11_4000x2240");
            for (int index = 1; index <= SliceCount; index++)
            {
                string path = ImageRoot + "/map" + MapId + "_" + index.ToString("00") + ".jpg";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite == null)
                    throw new FileNotFoundException("Map slice was not imported as Sprite", path);
                int column = (index - 1) % Columns;
                int row = (index - 1) / Columns;
                GameObject tile = new GameObject("map11_" + index.ToString("00"));
                tile.transform.SetParent(root.transform, false);
                SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 0;
                float width = sprite.rect.width;
                float height = sprite.rect.height;
                tile.transform.localPosition = new Vector3(
                    column * 1024f + width * 0.5f,
                    MapHeight - row * 1024f - height * 0.5f,
                    0f);
            }

            TextAsset block = AssetDatabase.LoadAssetAtPath<TextAsset>(BlockPath);
            if (block == null)
                throw new FileNotFoundException("Map11 block asset was not imported", BlockPath);
            CocosMapCollisionGrid collision = root.AddComponent<CocosMapCollisionGrid>();
            collision.Configure(block, new Vector2(MapWidth, MapHeight));
            CocosMapMigrationPreviewProbe probe = root.AddComponent<CocosMapMigrationPreviewProbe>();
            probe.Configure(collision, 125, 70, SliceCount);

            GameObject cameraObject = new GameObject("MapCamera", typeof(Camera));
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 1260f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.02f, 0.02f, 1f);
            camera.transform.position = new Vector3(MapWidth * 0.5f, MapHeight * 0.5f, -10f);
            cameraObject.tag = "MainCamera";

            GameObject lightObject = new GameObject("Directional Light", typeof(Light));
            Light light = lightObject.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.SaveScene(scene, ScenePath);

            string reportPath = Path.GetFullPath(Path.Combine(
                Application.dataPath, "../../../Generated/CocosMap/map11_preview_build_report.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            PreviewBuildReport report = new PreviewBuildReport
            {
                generatedAt = DateTime.Now.ToString("s"),
                scenePath = ScenePath,
                mapId = MapId,
                mapWidth = MapWidth,
                mapHeight = MapHeight,
                sliceCount = root.GetComponentsInChildren<SpriteRenderer>(true).Length,
                gridWidth = collision.GridWidth,
                gridHeight = collision.GridHeight,
                walkableTiles = collision.CountWalkableTiles()
            };
            File.WriteAllText(reportPath, JsonUtility.ToJson(report, true));
            Debug.Log(
                "Cocos Map11 Preview built: slices=" + report.sliceCount +
                ", grid=" + report.gridWidth + "x" + report.gridHeight +
                ", walkable=" + report.walkableTiles + ". Scene: " + ScenePath);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [Serializable]
        private sealed class PreviewBuildReport
        {
            public string generatedAt;
            public string scenePath;
            public int mapId;
            public int mapWidth;
            public int mapHeight;
            public int sliceCount;
            public int gridWidth;
            public int gridHeight;
            public int walkableTiles;
        }
    }
}
