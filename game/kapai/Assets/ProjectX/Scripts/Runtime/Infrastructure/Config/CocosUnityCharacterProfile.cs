using System;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosUnityCharacterProfile
    {
        public int schemaVersion = 1;
        public string playerName;
        public int level;
        public int professional;
        public int weaponId;
        public int weaponEffectId;
        public int mountId;
        public int wingId;
        public int artifactId;
        public int mapId = 1;
        public int mapPictureId = 1;
        public Vector2 requestedSpawn = new Vector2(100f, 100f);
        public CocosModelFace spawnFace = CocosModelFace.Down;
        public string appearanceSource;
        public string playerSourceSha256;
        public string equipmentSourceSha256;

        public CocosMainCharacterData ToCharacterData()
        {
            return new CocosMainCharacterData
            {
                playerName = playerName,
                level = level,
                professional = professional,
                weaponId = weaponId,
                weaponEffectId = weaponEffectId,
                mountId = mountId,
                wingId = wingId,
                artifactId = artifactId,
                weaponEffectSource = appearanceSource
            };
        }
    }

}
