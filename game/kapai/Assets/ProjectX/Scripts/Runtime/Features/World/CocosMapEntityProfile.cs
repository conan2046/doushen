using System;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosMapEntityProfile
    {
        public int mapId;
        public string mapName;
        public string npcInstanceSourceSha256;
        public string npcTemplateSourceSha256;
        public string monsterDistributionSourceSha256;
        public string monsterBasicSourceSha256;
        public CocosMapNpcProfile[] npcs = Array.Empty<CocosMapNpcProfile>();
        public CocosMapMonsterProfile[] monsters = Array.Empty<CocosMapMonsterProfile>();
    }

    [Serializable]
    public sealed class CocosMapNpcProfile
    {
        public int instanceId;
        public int templateId;
        public int mapId;
        public int pictureId;
        public int type;
        public int face;
        public int colorType;
        public int serialNumber;
        public int state;
        public int state2;
        public int logo;
        public string displayName;
        public Vector2 requestedSpawn;
    }

    [Serializable]
    public sealed class CocosMapMonsterProfile
    {
        public uint instanceId;
        public uint monsterId;
        public int mapId;
        public int pictureId;
        public int face;
        public int level;
        public int type;
        public float movementSpeed;
        public string displayName;
        public Vector2 requestedSpawn;
    }
}
