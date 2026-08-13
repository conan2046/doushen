using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    [ExecuteAlways]
    public sealed class CocosSceneEffectLayer : MonoBehaviour
    {
        [SerializeField] private TextAsset effectSceneAsset;
        [SerializeField] private int mapId = 1;
        [SerializeField] private CocosMapCollisionGrid collisionGrid;
        [SerializeField] private RectTransform mapRoot;
        [SerializeField] private int recordCount;
        [SerializeField] private int placementCount;
        [SerializeField] private int loadedCount;

        public TextAsset EffectSceneAsset => effectSceneAsset;
        public int MapId => mapId;
        public int RecordCount => recordCount;
        public int PlacementCount => placementCount;
        public int LoadedCount => loadedCount;

        public void Configure(TextAsset valueAsset, int valueMapId, CocosMapCollisionGrid valueGrid, RectTransform valueMapRoot)
        {
            effectSceneAsset = valueAsset;
            mapId = valueMapId;
            collisionGrid = valueGrid;
            mapRoot = valueMapRoot;
        }

        public bool Rebuild()
        {
            ClearChildren();
            recordCount = 0;
            placementCount = 0;
            loadedCount = 0;
            if (effectSceneAsset == null || collisionGrid == null || mapRoot == null) return false;

            List<CocosSceneEffectData.Record> records = CocosSceneEffectData.Parse(effectSceneAsset.bytes);
            foreach (CocosSceneEffectData.Record record in records)
            {
                if (record.mapId != mapId) continue;
                recordCount++;
                for (int index = 0; index < record.positions.Count; index++)
                {
                    Vector2 cocosPosition = record.positions[index];
                    GameObject effect = new GameObject(
                        "SceneEffect_" + record.id + "_" + record.effectName + "_" + index,
                        typeof(RectTransform), typeof(CocosAniPlayer));
                    RectTransform rect = effect.GetComponent<RectTransform>();
                    rect.SetParent(transform, false);
                    rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
                    rect.sizeDelta = Vector2.zero;
                    rect.anchoredPosition = collisionGrid.CocosToVisual(cocosPosition);
                    CocosAniPlayer player = effect.GetComponent<CocosAniPlayer>();
                    placementCount++;
                    if (player.ConfigureAndLoad("map/mapEffect/" + record.effectName, 0, true)) loadedCount++;
                }
            }
            return recordCount > 0 && placementCount > 0 && loadedCount == placementCount;
        }

        private void ClearChildren()
        {
            for (int index = transform.childCount - 1; index >= 0; index--)
            {
                GameObject child = transform.GetChild(index).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }
        }
    }
}
