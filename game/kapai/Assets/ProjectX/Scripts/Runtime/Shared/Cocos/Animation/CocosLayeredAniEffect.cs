using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosAniEffectLayer
    {
        public string resourcePath;
        public string textureResourcePath;
        public int actionIndex;
        public Vector2 offset;
        public Vector2 scale = Vector2.one;
    }

    public sealed class CocosLayeredAniEffect : MonoBehaviour
    {
        public const int MaxLayerCount = 5;

        [SerializeField] private List<CocosAniEffectLayer> layerProfiles = new List<CocosAniEffectLayer>();
        [SerializeField] private List<CocosAniPlayer> players = new List<CocosAniPlayer>();
        [SerializeField] private bool playOnEnable;
        [SerializeField] private bool loop;
        [SerializeField] private float speed = 1f;

        private Action<CocosLayeredAniEffect> completionCallback;
        private int pendingCompletions;
        private bool completionPending;
        private float elapsed;
        private int synchronizedTickCount;

        public IReadOnlyList<CocosAniEffectLayer> LayerProfiles => layerProfiles;
        public IReadOnlyList<CocosAniPlayer> Players => players;
        public int LayerCount => players.Count;
        public int SynchronizedTickCount => synchronizedTickCount;
        public bool IsLoaded
        {
            get
            {
                if (players.Count == 0) return false;
                foreach (CocosAniPlayer player in players)
                    if (player == null || !player.IsLoaded) return false;
                return true;
            }
        }
        public bool IsPlaying
        {
            get
            {
                foreach (CocosAniPlayer player in players)
                    if (player != null && player.IsPlaying) return true;
                return false;
            }
        }

        public void Configure(IReadOnlyList<CocosAniEffectLayer> profiles, bool valueLoop = false, bool valuePlayOnEnable = false)
        {
            if (profiles == null) throw new ArgumentNullException(nameof(profiles));
            if (profiles.Count == 0 || profiles.Count > MaxLayerCount)
                throw new ArgumentOutOfRangeException(nameof(profiles), "Layer count must be between 1 and " + MaxLayerCount + ".");
            layerProfiles.Clear();
            foreach (CocosAniEffectLayer profile in profiles)
                layerProfiles.Add(profile);
            loop = valueLoop;
            playOnEnable = valuePlayOnEnable;
            Rebuild();
        }

        public bool Rebuild()
        {
            EnsurePlayerCount(layerProfiles.Count);
            bool loaded = layerProfiles.Count > 0;
            for (int i = 0; i < layerProfiles.Count; i++)
            {
                CocosAniEffectLayer profile = layerProfiles[i];
                CocosAniPlayer player = players[i];
                RectTransform rect = player.transform as RectTransform;
                if (rect != null)
                {
                    rect.anchoredPosition = profile.offset;
                    Vector2 valueScale = profile.scale == Vector2.zero ? Vector2.one : profile.scale;
                    rect.localScale = new Vector3(valueScale.x, valueScale.y, 1f);
                }
                string texturePath = string.IsNullOrWhiteSpace(profile.textureResourcePath)
                    ? profile.resourcePath
                    : profile.textureResourcePath;
                loaded &= player.ConfigureAndLoad(profile.resourcePath, texturePath, profile.actionIndex, loop);
                player.SetExternalClock(true);
                player.SetPlaybackEnabled(false);
            }
            return loaded;
        }

        public bool PlayOnce(Action<CocosLayeredAniEffect> onCompleted = null)
        {
            if (!IsLoaded) return false;
            completionCallback = onCompleted;
            pendingCompletions = players.Count;
            completionPending = true;
            elapsed = 0f;
            synchronizedTickCount = 0;
            foreach (CocosAniPlayer player in players)
            {
                player.SetCompletionCallback(OnLayerCompleted);
                player.PlayOnce(player.ActionIndex);
            }
            return true;
        }

        public bool PlayLoop()
        {
            if (!IsLoaded) return false;
            completionPending = false;
            pendingCompletions = 0;
            elapsed = 0f;
            synchronizedTickCount = 0;
            foreach (CocosAniPlayer player in players)
                player.PlayLoop(player.ActionIndex);
            return true;
        }

        public void StopPlayback()
        {
            completionPending = false;
            pendingCompletions = 0;
            foreach (CocosAniPlayer player in players)
                if (player != null) player.StopPlayback();
        }

        public void AdvancePlaybackTick()
        {
            bool advanced = false;
            foreach (CocosAniPlayer player in players)
                if (player != null && player.AdvancePlaybackTick()) advanced = true;
            if (advanced) synchronizedTickCount++;
        }

        private void Update()
        {
            if (!Application.isPlaying || !IsPlaying || players.Count == 0 || speed <= 0f)
                return;
            float tickDuration = players[players.Count - 1].CurrentFrameDuration;
            elapsed += Time.unscaledDeltaTime * speed;
            int safety = 0;
            while (elapsed >= tickDuration && safety++ < 100)
            {
                elapsed -= tickDuration;
                AdvancePlaybackTick();
            }
        }

        private void OnEnable()
        {
            if (!playOnEnable || !Application.isPlaying) return;
            if (!IsLoaded) Rebuild();
            if (loop) PlayLoop(); else PlayOnce();
        }

        private void OnLayerCompleted(CocosAniPlayer player)
        {
            if (!completionPending) return;
            pendingCompletions = Mathf.Max(0, pendingCompletions - 1);
            if (pendingCompletions > 0) return;
            completionPending = false;
            Action<CocosLayeredAniEffect> callback = completionCallback;
            if (callback != null) callback(this);
        }

        private void EnsurePlayerCount(int count)
        {
            players.RemoveAll(player => player == null);
            while (players.Count < count)
            {
                int index = players.Count;
                GameObject child = new GameObject("AniLayer" + index, typeof(RectTransform), typeof(CocosAniPlayer));
                RectTransform rect = child.GetComponent<RectTransform>();
                rect.SetParent(transform, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = Vector2.zero;
                players.Add(child.GetComponent<CocosAniPlayer>());
            }
            while (players.Count > count)
            {
                int last = players.Count - 1;
                CocosAniPlayer player = players[last];
                players.RemoveAt(last);
                if (player == null) continue;
                if (Application.isPlaying) Destroy(player.gameObject); else DestroyImmediate(player.gameObject);
            }
            for (int i = 0; i < players.Count; i++)
                players[i].transform.SetSiblingIndex(i);
        }
    }
}
