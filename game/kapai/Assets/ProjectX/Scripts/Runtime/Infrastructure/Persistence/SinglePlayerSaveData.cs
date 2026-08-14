using System;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class SinglePlayerSaveData
    {
        public string name;
        public int level;
        public int professional;
        public int sex;
        public long money;
        public long tongBao;
        public long bindTongBao;
        public long shenHun;
        public SinglePlayerCultivationData cultivation = new SinglePlayerCultivationData();
        public SinglePlayerHeroData[] heroes = Array.Empty<SinglePlayerHeroData>();

        public static SinglePlayerSaveData Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("Single-player save JSON is empty.", nameof(json));

            SinglePlayerSaveData data = JsonUtility.FromJson<SinglePlayerSaveData>(json);
            if (data == null)
                throw new InvalidOperationException("Single-player save JSON could not be parsed.");

            if (data.heroes == null)
                data.heroes = Array.Empty<SinglePlayerHeroData>();
            if (data.cultivation == null)
                data.cultivation = new SinglePlayerCultivationData();
            return data;
        }

        public SinglePlayerHeroData GetFirstDeployedHero()
        {
            SinglePlayerHeroData first = null;
            for (int i = 0; i < heroes.Length; i++)
            {
                SinglePlayerHeroData hero = heroes[i];
                if (hero == null)
                    continue;
                if (first == null)
                    first = hero;
                if (hero.fightPos > 0 && (first.fightPos <= 0 || hero.fightPos < first.fightPos))
                    first = hero;
            }
            return first;
        }
    }

    [Serializable]
    public sealed class SinglePlayerCultivationData
    {
        public int mountId;
        public int wingId;
        public int shenqiLevel;
        public int[] shenqiIds = Array.Empty<int>();

        public int ActiveArtifactId
        {
            get
            {
                if (shenqiIds == null)
                    return 0;
                for (int i = 0; i < shenqiIds.Length; i++)
                    if (shenqiIds[i] > 0) return shenqiIds[i];
                return 0;
            }
        }
    }

    [Serializable]
    public sealed class SinglePlayerHeroData
    {
        public int id;
        public string name;
        public int star;
        public int level;
        public int quality;
        public int attackType;
        public int type;
        public long zhanDouli;
        public int fightPos;
        public SinglePlayerHeroAttributes attr = new SinglePlayerHeroAttributes();
    }

    [Serializable]
    public sealed class SinglePlayerHeroAttributes
    {
        public long attack;
        public long wufang;
        public long fafang;
        public long maxHp;
        public long speed;
        public long mingzhong;
        public long shanbi;
        public long baoji;
        public long baojikang;
    }
}
