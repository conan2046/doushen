using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// 从原 Common/Tips.lua 读取并序列化到 RoleWindow Prefab 的必要文案绑定。
    /// 它不是新的文案表：Builder 每次重建都从原表按键读取，C# 不保存中文常量。
    /// </summary>
    [Serializable]
    public sealed class ProjectXRoleOriginalTextBindings
    {
        public string equipPutOff;
        public string equipPutOn;
        public string itemNeedProfession;
        public string levelOpenSuffix;
        public string itemUse;
        public string itemDiscard;
        public string itemSale;
        public string itemFrom;
        public string itemSynthesis;
        public string itemResolve;
        public string itemPower;
        public string[] professionNames;
    }

    /// <summary>
    /// 人物装备栏、人物背包和道具详情共用的只读目录查询工具。
    /// 这里不保存玩家数据，也不执行穿戴/卸下；它只把 item_template.dat 导出的
    /// 定义与原版图标转换成 UI 可直接使用的数据，避免三个子功能各自复制一套查表逻辑。
    /// </summary>
    public sealed class ProjectXRoleItemViewCatalog
    {
        private readonly int[] itemIds;
        private readonly Sprite[] itemSprites;
        private readonly ProjectXMainCharacterItemDefinition[] definitions;
        private readonly Sprite[] qualityFrames;

        public ProjectXRoleItemViewCatalog(int[] ids, Sprite[] sprites,
            ProjectXMainCharacterItemDefinition[] sourceDefinitions, Sprite[] sourceQualityFrames)
        {
            itemIds = ids ?? throw new ArgumentNullException(nameof(ids));
            itemSprites = sprites ?? throw new ArgumentNullException(nameof(sprites));
            definitions = sourceDefinitions ?? throw new ArgumentNullException(nameof(sourceDefinitions));
            qualityFrames = sourceQualityFrames ?? Array.Empty<Sprite>();
            if (itemIds.Length != itemSprites.Length)
                throw new InvalidOperationException("Role item id/sprite catalog length differs.");
        }

        public ProjectXMainCharacterItemDefinition Definition(int itemId)
        {
            ProjectXMainCharacterItemDefinition result = definitions.FirstOrDefault(value => value.id == itemId);
            return result ?? throw new InvalidOperationException("Role item definition missing: " + itemId);
        }

        public Sprite Sprite(int itemId)
        {
            for (int i = 0; i < itemIds.Length; i++)
                if (itemIds[i] == itemId) return itemSprites[i];
            throw new InvalidOperationException("Role item sprite missing: " + itemId);
        }

        public ProjectXMainCharacterItemDefinition[] Definitions => definitions;

        /// <summary>统一应用原品质框，确保装备栏、背包格和详情图标的品质表现一致。</summary>
        public void ApplyIcon(Image icon, Image qualityFrame, Sprite sprite, int quality)
        {
            if (icon == null || qualityFrame == null)
                throw new InvalidOperationException("Role item icon or quality-frame Image is missing.");
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            Sprite frame = quality > 0 && quality <= qualityFrames.Length ? qualityFrames[quality - 1] : null;
            qualityFrame.sprite = frame;
            qualityFrame.enabled = sprite != null && frame != null;
            qualityFrame.preserveAspect = true;
            qualityFrame.raycastTarget = false;
        }
    }
}
