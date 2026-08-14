using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Migration
{
    /// <summary>
    /// 原 arrt_type.dat 中的一条属性规则。名称用于 ItemInfo，powerRatio 用于
    /// LDataConstMgr:GetSingleAttrPower 等价计算；运行时不在 C# 写死中文或权重。
    /// </summary>
    [Serializable]
    public sealed class ProjectXRoleAttributeRule
    {
        public int type;
        public string name;
        public float powerRatio;
    }

    /// <summary>当前主角由基础档案与已穿戴装备合成后的九项基础属性和战力。</summary>
    public sealed class ProjectXRoleComputedAttributes
    {
        public long[] values;
        public int combatPower;
        public int equipmentPower;
    }

    /// <summary>
    /// 主角装备属性计算器。当前独立背包实例尚无强化、淬炼、洗炼字段，因此本阶段只汇总
    /// item_template.dat 的九项基础属性；以后实例字段接入时在此处追加，UI 无需改写。
    /// </summary>
    public sealed class ProjectXRoleAttributeCalculator
    {
        private readonly Dictionary<int, ProjectXMainCharacterItemDefinition> definitions;
        private readonly Dictionary<int, ProjectXRoleAttributeRule> rules;

        public ProjectXRoleAttributeCalculator(IEnumerable<ProjectXMainCharacterItemDefinition> itemDefinitions,
            IEnumerable<ProjectXRoleAttributeRule> attributeRules)
        {
            definitions = itemDefinitions.ToDictionary(value => value.id);
            rules = attributeRules.ToDictionary(value => value.type);
            for (int type = 1; type <= 9; type++)
                if (!rules.ContainsKey(type))
                    throw new InvalidOperationException("Original attribute rule missing: " + type);
        }

        public ProjectXRoleComputedAttributes Compute(ProjectXRoleWindowProfile baseProfile,
            ProjectXMainCharacterInventoryState inventory)
        {
            if (baseProfile == null) throw new ArgumentNullException(nameof(baseProfile));
            long[] values =
            {
                baseProfile.attack, baseProfile.physicalDefense, baseProfile.magicalDefense,
                baseProfile.maxHp, baseProfile.speed, baseProfile.hit, baseProfile.dodge,
                baseProfile.critical, baseProfile.criticalResistance,
            };
            int equipmentPower = 0;
            foreach (ProjectXMainCharacterEquippedItem equipped in inventory?.equip ??
                     Array.Empty<ProjectXMainCharacterEquippedItem>())
            {
                if (!definitions.TryGetValue(equipped.id, out ProjectXMainCharacterItemDefinition definition))
                    throw new InvalidOperationException("Equipped item definition missing: " + equipped.id);
                if (definition.baseAttributes == null || definition.baseAttributes.Length != 9)
                    throw new InvalidOperationException("Item base-attribute vector must contain nine values: " + equipped.id);
                for (int index = 0; index < 9; index++)
                {
                    long value = definition.baseAttributes[index];
                    values[index] += value;
                    equipmentPower += (int)Math.Floor(value * rules[index + 1].powerRatio);
                }
            }
            return new ProjectXRoleComputedAttributes
            {
                values = values,
                equipmentPower = equipmentPower,
                combatPower = checked(baseProfile.combatPower + equipmentPower),
            };
        }

        public string AttributeName(int type) => rules[type].name;

        /// <summary>等价 LItemMgr:CalcFTP 当前已接入部分：逐项 floor(基础属性×arrt_type.powerRatio)。</summary>
        public int ComputeItemBasePower(ProjectXMainCharacterItemDefinition definition)
        {
            if (definition?.baseAttributes == null || definition.baseAttributes.Length != 9) return 0;
            int power = 0;
            for (int index = 0; index < definition.baseAttributes.Length; index++)
                power = checked(power + (int)Math.Floor(definition.baseAttributes[index] *
                    rules[index + 1].powerRatio));
            return power;
        }
    }
}
