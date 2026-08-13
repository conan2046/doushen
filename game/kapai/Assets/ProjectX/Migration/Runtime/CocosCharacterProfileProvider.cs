using System;
using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosCharacterProfileProvider : MonoBehaviour
    {
        [SerializeField] private TextAsset profileAsset;
        [SerializeField] private CocosUnityCharacterProfile current = new CocosUnityCharacterProfile();
        [SerializeField] private bool loadOnAwake = true;

        public event Action<CocosUnityCharacterProfile> ProfileChanged;
        public TextAsset ProfileAsset => profileAsset;
        public CocosUnityCharacterProfile Current => current;
        public bool IsLoaded { get; private set; }

        public void Configure(TextAsset valueProfileAsset, bool loadNow = true)
        {
            profileAsset = valueProfileAsset;
            if (loadNow) Reload();
        }

        private void Awake()
        {
            if (loadOnAwake && !IsLoaded) Reload();
        }

        public bool Reload()
        {
            if (profileAsset == null || string.IsNullOrWhiteSpace(profileAsset.text)) return false;
            CocosUnityCharacterProfile parsed = JsonUtility.FromJson<CocosUnityCharacterProfile>(profileAsset.text);
            if (parsed == null || parsed.schemaVersion != 1) return false;
            current = parsed;
            IsLoaded = true;
            ProfileChanged?.Invoke(current);
            return true;
        }

        public void ApplyAppearance(int weaponEffectId, int mountId, int wingId, int artifactId)
        {
            if (!IsLoaded) return;
            current.weaponEffectId = Mathf.Max(1, weaponEffectId);
            current.mountId = Mathf.Max(0, mountId);
            current.wingId = Mathf.Max(0, wingId);
            current.artifactId = Mathf.Max(0, artifactId);
            current.appearanceSource = "Unity runtime appearance update";
            ProfileChanged?.Invoke(current);
        }
    }
}
