using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    public enum CocosUiAniPlayMode
    {
        Once,
        Loop
    }

    public enum CocosUiAniPlacementMode
    {
        StaticLocal,
        RuntimePosition,
        RuntimeChild
    }

    [Serializable]
    public sealed class CocosUiAniBindingEntry
    {
        public string id;
        public string resourcePath;
        public string targetPath;
        public Vector2 localPosition;
        public Vector2 localScale = Vector2.one;
        public int actionIndex;
        public int localZOrder;
        public CocosUiAniPlayMode playMode;
        public CocosUiAniPlacementMode placementMode;
        public string sourceFile;
        public int sourceLineStart;
        public int sourceLineEnd;
        public string sourceExpression;
    }

    public sealed class CocosUiAniBindingSet : MonoBehaviour
    {
        [SerializeField] private CocosUiBinding nodeBinding;
        [SerializeField] private List<CocosUiAniBindingEntry> entries = new List<CocosUiAniBindingEntry>();
        [SerializeField] private List<CocosAniPlayer> players = new List<CocosAniPlayer>();

        public IReadOnlyList<CocosUiAniBindingEntry> Entries => entries;
        public int EntryCount => entries.Count;
        public int LoadedPlayerCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < players.Count; i++)
                    if (players[i] != null && players[i].IsLoaded) count++;
                return count;
            }
        }

        public void Configure(CocosUiBinding binding, IReadOnlyList<CocosUiAniBindingEntry> value)
        {
            nodeBinding = binding;
            entries.Clear();
            if (value == null) return;
            for (int i = 0; i < value.Count; i++) entries.Add(value[i]);
        }

        public CocosUiAniBindingEntry FindEntry(string id)
        {
            for (int i = 0; i < entries.Count; i++)
                if (entries[i].id == id) return entries[i];
            return null;
        }

        public CocosAniPlayer Play(string id, Action<CocosAniPlayer> onCompleted = null)
        {
            CocosUiAniBindingEntry entry = FindEntry(id);
            return entry == null ? null : PlayEntry(entry, entry.localPosition, null, onCompleted);
        }

        public CocosAniPlayer PlayAt(string id, Vector2 localPosition, Action<CocosAniPlayer> onCompleted = null)
        {
            CocosUiAniBindingEntry entry = FindEntry(id);
            return entry == null ? null : PlayEntry(entry, localPosition, null, onCompleted);
        }

        public CocosAniPlayer PlayUnder(string id, RectTransform runtimeParent, Vector2 localPosition,
            Action<CocosAniPlayer> onCompleted = null)
        {
            CocosUiAniBindingEntry entry = FindEntry(id);
            return entry == null ? null : PlayEntry(entry, localPosition, runtimeParent, onCompleted);
        }

        public void Stop(string id)
        {
            string objectName = RuntimeObjectName(id);
            for (int i = 0; i < players.Count; i++)
                if (players[i] != null && players[i].gameObject.name == objectName)
                    players[i].StopPlayback();
        }

        private CocosAniPlayer PlayEntry(CocosUiAniBindingEntry entry, Vector2 position,
            RectTransform runtimeParent, Action<CocosAniPlayer> onCompleted)
        {
            if (nodeBinding == null) nodeBinding = GetComponent<CocosUiBinding>();
            GameObject target = runtimeParent != null ? runtimeParent.gameObject : nodeBinding?.Find(entry.targetPath);
            if (target == null) return null;

            CocosAniPlayer player = FindOrCreatePlayer(entry, target.transform);
            RectTransform rect = player.transform as RectTransform;
            rect.anchoredPosition = position;
            Vector2 scale = entry.localScale == Vector2.zero ? Vector2.one : entry.localScale;
            rect.localScale = new Vector3(scale.x, scale.y, 1f);
            player.gameObject.SetActive(true);
            if (!player.IsLoaded && !player.ConfigureAndLoad(entry.resourcePath, entry.actionIndex,
                    entry.playMode == CocosUiAniPlayMode.Loop))
                return null;

            if (entry.playMode == CocosUiAniPlayMode.Loop)
                player.PlayLoop(entry.actionIndex);
            else
                player.PlayOnce(entry.actionIndex, completed =>
                {
                    if (onCompleted != null) onCompleted(completed);
                });
            return player;
        }

        private CocosAniPlayer FindOrCreatePlayer(CocosUiAniBindingEntry entry, Transform parent)
        {
            string objectName = RuntimeObjectName(entry.id);
            for (int i = 0; i < players.Count; i++)
            {
                CocosAniPlayer existing = players[i];
                if (existing != null && existing.gameObject.name == objectName)
                {
                    if (existing.transform.parent != parent) existing.transform.SetParent(parent, false);
                    return existing;
                }
            }

            GameObject child = new GameObject(objectName, typeof(RectTransform), typeof(CocosAniPlayer));
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = Vector2.zero;
            CocosAniPlayer player = child.GetComponent<CocosAniPlayer>();
            player.ConfigureAndLoad(entry.resourcePath, entry.actionIndex, entry.playMode == CocosUiAniPlayMode.Loop);
            player.SetPlaybackEnabled(false);
            players.Add(player);
            return player;
        }

        private static string RuntimeObjectName(string id) => "CsbAni_" + id;
    }
}
