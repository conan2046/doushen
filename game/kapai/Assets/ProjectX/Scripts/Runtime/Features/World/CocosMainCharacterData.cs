using System;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosMainCharacterData
    {
        public string playerName;
        public int level;
        public int professional;
        public int weaponId;
        public int weaponEffectId;
        public int mountId;
        public int wingId;
        public int artifactId;
        public string weaponEffectSource;

        public static CocosMainCharacterData Resolve(string playerJson, string gmJson)
        {
            SinglePlayerSaveData player = SinglePlayerSaveData.Parse(playerJson);
            GmData gm = string.IsNullOrWhiteSpace(gmJson) ? null : JsonUtility.FromJson<GmData>(gmJson);
            GmEquip weapon = gm != null ? gm.FindSlot(5) : null;

            int explicitEffect = ReadExplicitWeaponEffect(playerJson);
            int effect = explicitEffect > 0 ? explicitEffect : weapon != null && weapon.type > 0 ? weapon.type : 1;
            return new CocosMainCharacterData
            {
                playerName = player.name,
                level = player.level,
                professional = Mathf.Clamp(player.professional, 1, 6),
                weaponId = weapon != null ? weapon.id : 0,
                weaponEffectId = effect,
                mountId = Math.Max(0, player.cultivation.mountId),
                wingId = Math.Max(0, player.cultivation.wingId),
                artifactId = player.cultivation.ActiveArtifactId,
                weaponEffectSource = explicitEffect > 0
                    ? "player_data.weaponEffectId/LightEffect"
                    : weapon != null && weapon.type > 0
                        ? "gm_data.equip[slot=5].type fallback (single-player save has no LightEffect)"
                        : "ModelAni minimum effect fallback"
            };
        }

        private static int ReadExplicitWeaponEffect(string json)
        {
            ExplicitWeaponEffect data = JsonUtility.FromJson<ExplicitWeaponEffect>(json);
            if (data == null) return 0;
            return data.weaponEffectId > 0 ? data.weaponEffectId : data.LightEffect;
        }

        [Serializable]
        private sealed class ExplicitWeaponEffect
        {
            public int weaponEffectId;
            public int LightEffect;
        }

        [Serializable]
        private sealed class GmData
        {
            public GmEquip[] equip = Array.Empty<GmEquip>();

            public GmEquip FindSlot(int slot)
            {
                if (equip == null) return null;
                for (int i = 0; i < equip.Length; i++)
                    if (equip[i] != null && equip[i].slot == slot) return equip[i];
                return null;
            }
        }

        [Serializable]
        private sealed class GmEquip
        {
            public int slot;
            public int id;
            public int type;
        }
    }
}
