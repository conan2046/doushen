using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// 原角色/背包 Lua 的 Unity 数据边界。这里只提供存档、配置和贴图访问，
    /// 页签、显示、点击与道具业务判断仍由原 Lua 执行。
    /// </summary>
    public sealed class ProjectXLuaRoleBackpackBridge
    {
        private readonly ProjectXRoleWindowProfile profile;
        private readonly ProjectXStandaloneMainCharacterInventoryService inventoryService;
        private readonly Dictionary<int, ProjectXMainCharacterItemDefinition> definitions;
        private readonly Dictionary<int, Sprite> itemSprites;
        private readonly Sprite[] qualitySprites;
        private readonly ProjectXRoleAttributeCalculator calculator;
        private ProjectXMainCharacterInventoryState state;
        private ProjectXRoleComputedAttributes computed;
        private readonly System.Random rewardRandom = new System.Random();
        public int ItemTextureApplyAttempts { get; private set; }
        public int ItemTextureApplySuccesses { get; private set; }
        public int LastItemTextureId { get; private set; }
        public bool LastTransactionReplayed { get; private set; }
        public int LastTransactionSlot { get; private set; }
        public int LastDisplacedBagPosition { get; private set; } = -1;

        public ProjectXLuaRoleBackpackBridge(TextAsset profileAsset, TextAsset inventorySeed,
            ProjectXMainCharacterItemDefinition[] sourceDefinitions, ProjectXRoleAttributeRule[] attributeRules,
            int[] spriteItemIds, Sprite[] sprites, Sprite[] sourceQualitySprites)
        {
            if (profileAsset == null) throw new ArgumentNullException(nameof(profileAsset));
            if (inventorySeed == null) throw new ArgumentNullException(nameof(inventorySeed));
            profile = JsonUtility.FromJson<ProjectXRoleWindowProfile>(profileAsset.text) ??
                      throw new InvalidOperationException("Role profile JSON is invalid.");
            definitions = (sourceDefinitions ?? Array.Empty<ProjectXMainCharacterItemDefinition>())
                .ToDictionary(value => value.id);
            calculator = new ProjectXRoleAttributeCalculator(definitions.Values,
                attributeRules ?? Array.Empty<ProjectXRoleAttributeRule>());
            itemSprites = new Dictionary<int, Sprite>();
            if (spriteItemIds == null || sprites == null || spriteItemIds.Length != sprites.Length)
                throw new InvalidOperationException("Lua role item sprite catalog is invalid.");
            for (int i = 0; i < spriteItemIds.Length; i++) itemSprites[spriteItemIds[i]] = sprites[i];
            qualitySprites = sourceQualitySprites ?? Array.Empty<Sprite>();
            inventoryService = new ProjectXStandaloneMainCharacterInventoryService(
                inventorySeed, profile.money, profile.shenHun);
            Reload();
        }

        public int Revision => state.revision;
        public string SaveId => state.saveId;
        // 存档保留“-序号”处理同秒碰撞；原 Lua 人物页只接收用户确认的 Unix 秒级时间戳。
        public string RoleId => ProjectXStandaloneMainCharacterInventoryService
            .GetTimestampRoleIdForDisplay(state.roleId);
        public bool RoleIdKnown => !string.IsNullOrWhiteSpace(RoleId);
        public string PlayerName => profile.playerName;
        public int Professional => profile.professional;
        public string ProfessionalName => profile.professionalName;
        public int Level => profile.level;
        public int CombatPower => computed.combatPower;
        public int AttackType => profile.attackType;
        // Lua 5.3 number 边界使用 double；直接暴露 Int64 会被 xLua 包成 userdata，
        // 原 Lua 的大小比较和除法将失败。
        public bool CurrentHpKnown => state.currentHpInitialized;
        public double CurrentHp => state.currentHpInitialized ? state.currentHp : 0;
        public double Experience => profile.experience;
        public int Money => state.money;
        public int BindTongBao => profile.bindTongBao;
        public int TongBao => profile.tongBao;
        public int ShenHun => state.shenHun;
        public int CompeteScore => profile.competeScoreKnown ? profile.competeScore : 0;
        public int BagCapacity => state.unlockedBagCapacity;
        public uint NextOpenPackageTime => state.nextOpenPackageTime;
        public bool FactionKnown => profile.factionKnown;
        public uint FactionId => profile.factionId;
        public int FactionRank => profile.factionRank;
        public string FactionName => profile.factionKnown ? profile.factionName : "-";
        public bool ShowFactionName => profile.showFactionName;

        public void Reload()
        {
            state = inventoryService.LoadOrCreate();
            computed = calculator.Compute(profile, state);
            state = inventoryService.EnsureCurrentHpInitialized(computed.values[3]);
        }

        public double GetBaseAttribute(int oneBasedIndex)
        {
            if (oneBasedIndex < 1 || oneBasedIndex > computed.values.Length)
                throw new ArgumentOutOfRangeException(nameof(oneBasedIndex));
            return computed.values[oneBasedIndex - 1];
        }

        public int GetAdvancedBasisPoints(int oneBasedIndex)
        {
            if (oneBasedIndex < 1 || oneBasedIndex > (profile.advancedBasisPoints?.Length ?? 0)) return 0;
            return profile.advancedBasisPoints[oneBasedIndex - 1];
        }

        public int GetEquipItemId(int slot) => state.equip.FirstOrDefault(value => value.slot == slot)?.id ?? 0;
        public int GetEquipType(int slot) => state.equip.FirstOrDefault(value => value.slot == slot)?.type ?? 0;
        public int GetBagItemCount() => state.bag.Length;
        public int GetBagItemId(int zeroBasedIndex) => state.bag[zeroBasedIndex].id;
        public int GetBagItemType(int zeroBasedIndex) => state.bag[zeroBasedIndex].type;
        public int GetBagItemNum(int zeroBasedIndex) => state.bag[zeroBasedIndex].num;
        public int GetBagItemPosition(int zeroBasedIndex) => state.bag[zeroBasedIndex].pos;
        public bool GetBagItemIsEquip(int zeroBasedIndex) => state.bag[zeroBasedIndex].isEquip == 1;

        public int GetItemType(int itemId) => Definition(itemId).type;
        public int GetItemQuality(int itemId) => Definition(itemId).quality;
        public int GetItemPictureId(int itemId) => Definition(itemId).pictureId;
        public int GetItemSell(int itemId) => Definition(itemId).sell;
        public int GetItemRequiredLevel(int itemId) => Definition(itemId).requiredLevel;
        public double GetItemBaseAttribute(int itemId, int oneBasedIndex)
        {
            long[] values = Definition(itemId).baseAttributes;
            return values != null && oneBasedIndex >= 1 && oneBasedIndex <= values.Length
                ? values[oneBasedIndex - 1]
                : 0;
        }
        public int GetItemBasePower(int itemId) => calculator.ComputeItemBasePower(Definition(itemId));
        public string GetItemOrigin(int itemId) => Definition(itemId).origin ?? string.Empty;
        public string GetAttributeName(int type) => calculator.AttributeName(type);
        public int GetItemCompoundTargetId(int itemId) => Definition(itemId).compoundTargetId;
        public int GetItemResolveTargetId(int itemId) => Definition(itemId).resolveTargetId;
        public bool GetItemCanUse(int itemId) => (Definition(itemId).useRewardOptions?.Length ?? 0) > 0;
        public bool GetItemIsEquipment(int itemId)
        {
            int type = Definition(itemId).type;
            return type == 1 || type == 31 || type == 41 || type == 51 ||
                   type == 61 || type == 71 || type == 81 || type == 91;
        }
        public string GetItemName(int itemId) => Definition(itemId).name;
        public string GetItemDescription(int itemId) => Definition(itemId).description;

        public int SortBag()
        {
            ApplyState(inventoryService.SortBag());
            return state.revision;
        }

        public int PutOnEquipment(int zeroBasedBagPosition)
        {
            string error = PutOnEquipment(Guid.NewGuid().ToString("N"), zeroBasedBagPosition);
            if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
            return state.revision;
        }

        public string PutOnEquipment(string transactionId, int zeroBasedBagPosition)
        {
            ProjectXInventoryTransactionResult result = inventoryService.WearFromBag(
                transactionId, zeroBasedBagPosition, profile.professional);
            CaptureTransaction(result);
            if (result.Success) ApplyState(result.state);
            return result.ErrorCode;
        }

        public int PutOffEquipment(int zeroBasedEquipPosition)
        {
            string error = PutOffEquipment(Guid.NewGuid().ToString("N"), zeroBasedEquipPosition);
            if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
            return state.revision;
        }

        public string PutOffEquipment(string transactionId, int zeroBasedEquipPosition)
        {
            ProjectXInventoryTransactionResult result = inventoryService.UnequipToBag(
                transactionId, zeroBasedEquipPosition + 1);
            CaptureTransaction(result);
            if (result.Success) ApplyState(result.state);
            return result.ErrorCode;
        }

        public string CreateTransactionId() => Guid.NewGuid().ToString("N");

        private void CaptureTransaction(ProjectXInventoryTransactionResult result)
        {
            LastTransactionReplayed = result != null && result.replayed;
            LastTransactionSlot = result?.record?.slot ?? 0;
            LastDisplacedBagPosition = result?.record?.displacedBagPosition ?? -1;
        }

        public int DiscardItem(int zeroBasedBagPosition, int amount)
        {
            ApplyState(inventoryService.ConsumeFromBag(zeroBasedBagPosition, amount));
            return state.revision;
        }

        public int SellItem(int zeroBasedBagPosition, int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            ProjectXMainCharacterBagItem item = state.bag.Single(value => value.pos == zeroBasedBagPosition);
            if (item.isEquip == 1 || item.num < amount)
                throw new InvalidOperationException("Sell item is missing or insufficient: " + zeroBasedBagPosition);
            int gain = checked(Definition(item.id).sell * amount);
            item.num -= amount;
            if (item.num == 0) state.bag = state.bag.Where(value => value != item).ToArray();
            state.money = checked(state.money + gain);
            state.revision++;
            inventoryService.Save(state);
            computed = calculator.Compute(profile, state);
            return state.revision;
        }

        public int UseItem(int zeroBasedBagPosition, int amount)
        {
            ProjectXMainCharacterBagItem item = state.bag.Single(value => value.pos == zeroBasedBagPosition);
            ProjectXRoleItemUseRewardOption[] options = Definition(item.id).useRewardOptions;
            if (options == null || options.Length == 0 || options.Any(value =>
                value.weight <= 0 || value.rewards == null || value.rewards.Length == 0))
                throw new InvalidOperationException("Item use effect is not source-complete: " + item.id);
            int roll = rewardRandom.Next(options.Sum(value => value.weight));
            ProjectXRoleItemUseRewardOption selected = options.First(value =>
            {
                if (roll < value.weight) return true;
                roll -= value.weight;
                return false;
            });
            ApplyState(inventoryService.UseFromBag(zeroBasedBagPosition, amount, selected.rewards,
                rewardId => Definition(rewardId).type));
            return state.revision;
        }

        public int SynthesizeItem(int zeroBasedBagPosition, int operation)
        {
            ProjectXMainCharacterBagItem material = state.bag.Single(value => value.pos == zeroBasedBagPosition);
            ProjectXMainCharacterItemDefinition recipe = Definition(material.id);
            ProjectXMainCharacterItemDefinition target = Definition(recipe.compoundTargetId);
            ApplyState(inventoryService.SynthesizeFromBag(zeroBasedBagPosition, recipe.compoundNeed,
                target.id, target.type, recipe.compoundTargetNum, operation == 5));
            return state.revision;
        }

        private void ApplyState(ProjectXMainCharacterInventoryState value)
        {
            state = value ?? throw new InvalidOperationException("Inventory mutation returned no state.");
            computed = calculator.Compute(profile, state);
        }

        public bool ApplyItemTexture(LuaCocosNode node, int itemId)
        {
            ItemTextureApplyAttempts++;
            LastItemTextureId = itemId;
            if (node?.GameObject == null || !itemSprites.TryGetValue(itemId, out Sprite sprite) || sprite == null)
                return false;
            // 原 ItemIconLayer 的 Icon 是运行期贴图占位节点，CSB 本身没有纹理，
            // 导入 Prefab 因而只有 RectTransform。首次加载真实道具图标时补 Image。
            Image image = node.GameObject.GetComponent<Image>() ?? node.GameObject.AddComponent<Image>();
            if (image == null) return false;
            image.sprite = sprite;
            image.preserveAspect = true;
            image.enabled = true;
            ItemTextureApplySuccesses++;
            return true;
        }

        public bool ApplyQualityTexture(LuaCocosNode node, int quality)
        {
            // 原 Lua 品质枚举从 1 开始，Unity 序列化数组从 0 开始。
            int qualityIndex = quality - 1;
            if (node?.GameObject == null || qualityIndex < 0 || qualityIndex >= qualitySprites.Length ||
                qualitySprites[qualityIndex] == null) return false;
            Image image = node.GameObject.GetComponent<Image>();
            if (image == null) return false;
            image.sprite = qualitySprites[qualityIndex];
            image.enabled = true;
            // ItemIconLayer.csb 的 ItemQuality 是不透明品质底框，Icon 必须绘制在其上方。
            // Cocos 同 ZOrder 节点的实际绘制语义与 Unity 同级 Image 的导入顺序不同，
            // 因此只在运行期恢复这两个原节点的前后关系，不改 Prefab 名称或 Lua 业务。
            Transform icon = image.transform.parent != null ? image.transform.parent.Find("Icon") : null;
            if (icon != null && image.transform.GetSiblingIndex() > icon.GetSiblingIndex())
                image.transform.SetSiblingIndex(icon.GetSiblingIndex());
            return true;
        }

        private ProjectXMainCharacterItemDefinition Definition(int itemId)
        {
            if (!definitions.TryGetValue(itemId, out ProjectXMainCharacterItemDefinition value))
                throw new InvalidOperationException("Original item definition missing: " + itemId);
            return value;
        }
    }
}
