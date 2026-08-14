using System;
using System.Linq;

namespace ProjectX.Migration
{
    /// <summary>
    /// 普通道具“使用”业务服务。奖励候选由构建器从原 drop_matching/level_reward/reward
    /// 三表序列化；这里只执行原权重抽取并把完整事务交给背包存储服务。
    /// </summary>
    public sealed class ProjectXRoleItemUseService
    {
        private readonly ProjectXStandaloneMainCharacterInventoryService inventory;
        private readonly ProjectXRoleItemViewCatalog catalog;
        private readonly Random random;

        public ProjectXRoleItemUseService(ProjectXStandaloneMainCharacterInventoryService inventoryService,
            ProjectXRoleItemViewCatalog itemCatalog, Random randomSource = null)
        {
            inventory = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
            catalog = itemCatalog ?? throw new ArgumentNullException(nameof(itemCatalog));
            random = randomSource ?? new Random();
        }

        public bool HasAuthoritativeEffect(int itemId)
        {
            ProjectXRoleItemUseRewardOption[] options = catalog.Definition(itemId).useRewardOptions;
            return options != null && options.Length > 0 && options.All(value =>
                value.weight > 0 && value.rewards != null && value.rewards.Length > 0);
        }

        public ProjectXMainCharacterInventoryState Use(int bagPosition, int amount,
            ProjectXMainCharacterInventoryState current)
        {
            ProjectXMainCharacterBagItem item = current.bag.Single(value => value.pos == bagPosition);
            ProjectXRoleItemUseRewardOption[] options = catalog.Definition(item.id).useRewardOptions;
            if (!HasAuthoritativeEffect(item.id))
                throw new InvalidOperationException("Item use effect is not source-complete: " + item.id);
            int totalWeight = options.Sum(value => value.weight);
            int roll = random.Next(totalWeight);
            ProjectXRoleItemUseRewardOption selected = options.First(value =>
            {
                if (roll < value.weight) return true;
                roll -= value.weight;
                return false;
            });
            return inventory.UseFromBag(bagPosition, amount, selected.rewards,
                rewardId => catalog.Definition(rewardId).type);
        }
    }
}
