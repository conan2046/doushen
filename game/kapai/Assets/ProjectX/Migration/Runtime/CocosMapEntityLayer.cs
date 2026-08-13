using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosMapEntityLayer : MonoBehaviour
    {
        [SerializeField] private TextAsset profileAsset;
        [SerializeField] private CocosMapCollisionGrid collisionGrid;
        [SerializeField] private RectTransform mapRoot;
        [SerializeField] private CocosMapEntityView entityPrefab;
        [SerializeField] private List<CocosMapEntityView> entities = new List<CocosMapEntityView>();

        public TextAsset ProfileAsset => profileAsset;
        public IReadOnlyList<CocosMapEntityView> Entities => entities;
        public int NpcCount => Count(CocosMapEntityKind.Npc);
        public int MonsterCount => Count(CocosMapEntityKind.Monster);

        public void Configure(TextAsset valueProfile, CocosMapCollisionGrid valueGrid, RectTransform valueMapRoot,
            CocosMapEntityView valuePrefab = null)
        {
            profileAsset = valueProfile;
            collisionGrid = valueGrid;
            mapRoot = valueMapRoot;
            entityPrefab = valuePrefab;
        }

        private void Awake()
        {
            entities.RemoveAll(entity => entity == null);
            if (entities.Count == 0) Rebuild();
        }

        public bool Rebuild()
        {
            if (profileAsset == null || collisionGrid == null || mapRoot == null) return false;
            foreach (CocosMapEntityView entity in entities)
            {
                if (entity == null) continue;
                if (Application.isPlaying) Destroy(entity.gameObject); else DestroyImmediate(entity.gameObject);
            }
            entities.Clear();

            CocosMapEntityProfile profile = JsonUtility.FromJson<CocosMapEntityProfile>(profileAsset.text);
            if (profile == null || profile.mapId <= 0) return false;
            foreach (CocosMapNpcProfile npc in profile.npcs)
            {
                CocosMapEntityView view = Create("NPC_" + npc.instanceId + "_" + npc.displayName);
                if (!view.ConfigureNpc(npc, collisionGrid)) return false;
                entities.Add(view);
            }
            foreach (CocosMapMonsterProfile monster in profile.monsters)
            {
                CocosMapEntityView view = Create("Monster_" + monster.instanceId + "_" + monster.displayName);
                if (!view.ConfigureMonster(monster, collisionGrid)) return false;
                entities.Add(view);
            }
            CocosMapDepthLayer depth = mapRoot.GetComponent<CocosMapDepthLayer>();
            if (depth == null) depth = mapRoot.gameObject.AddComponent<CocosMapDepthLayer>();
            depth.SortNow();
            return true;
        }

        public CocosMapEntityView Find(CocosMapEntityKind kind, int id)
        {
            return entities.Find(entity => entity != null && entity.Kind == kind && entity.ConfigId == id);
        }

        private CocosMapEntityView Create(string objectName)
        {
            GameObject entity = entityPrefab != null
                ? Instantiate(entityPrefab.gameObject)
                : new GameObject(objectName, typeof(RectTransform), typeof(CocosMapEntityView));
            entity.name = objectName;
            RectTransform rect = entity.GetComponent<RectTransform>();
            rect.SetParent(mapRoot, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            return entity.GetComponent<CocosMapEntityView>();
        }

        private int Count(CocosMapEntityKind value) => entities.FindAll(entity => entity != null && entity.Kind == value).Count;
    }
}
