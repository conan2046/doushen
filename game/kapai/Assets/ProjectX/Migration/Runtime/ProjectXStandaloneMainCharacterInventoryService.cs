using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class ProjectXMainCharacterBagItem
    {
        public int pos;
        public int id;
        public int num;
        public int type;
        public int isEquip;
    }

    [Serializable]
    public sealed class ProjectXMainCharacterEquippedItem
    {
        public int slot;
        public int id;
        public int type;
    }

    [Serializable]
    public sealed class ProjectXMainCharacterInventoryState
    {
        public int schemaVersion = 1;
        // Seed 版本只用于开发期可控地刷新测试数据；正常穿戴、整理不会改变它。
        public int seedRevision;
        public string logicalId = "standalone.main_character_inventory.state";
        public string protocolContract = ProjectXStandaloneMainCharacterInventoryService.ProtocolContract;
        // 单机版角色身份使用建档时的 UTC 时间戳（距 Unix 纪元的100纳秒数）。
        // 字符串保存可避免 Lua number/JSON number 对17位整数的精度损失。
        public string roleId;
        // 原服角色快照把当前生命与生命上限分开保存。单机新档首次按当时的真实
        // 计算上限初始化为满血，之后只读写此字段，打开人物页不会再次补满。
        public bool currentHpInitialized;
        public long currentHp;
        public int revision;
        public int bagCapacity = 200;
        public int unlockedBagCapacity = 200;
        public uint nextOpenPackageTime;
        public int money;
        public int shenHun;
        public ProjectXMainCharacterBagItem[] bag = Array.Empty<ProjectXMainCharacterBagItem>();
        public ProjectXMainCharacterEquippedItem[] equip = Array.Empty<ProjectXMainCharacterEquippedItem>();
        public string sourceSnapshotSha256;
    }

    /// <summary>
    /// Unity-owned equivalent of the original protagonist inventory boundary:
    /// protocol 7 (eight equipped slots), protocol 8 (200-slot bag), protocol 17
    /// (wear/take-off swap), and protocol 15 op=6 (compact bag).
    /// This service is deliberately separate from ProjectXStandalonePetEquipmentService;
    /// pet equipment belongs to deployable companion heroes, not the protagonist.
    /// </summary>
    public sealed class ProjectXStandaloneMainCharacterInventoryService
    {
        public const string ProtocolContract = "projectx.standalone.main-character-inventory.v1";
        public const int EquipSlotCount = 8;
        public const int BagCapacity = 200;
        private const long UnixEpochTicks = 621355968000000000L;
        private static long lastIssuedRoleTimestamp;

        private readonly TextAsset seedAsset;
        private readonly IProjectXSaveStore saveStore;
        private readonly ProjectXMainCharacterInventoryState seedState;

        public ProjectXStandaloneMainCharacterInventoryService(TextAsset sourceSeed, int initialMoney, int initialShenHun,
            string statePath = null)
        {
            seedAsset = sourceSeed != null ? sourceSeed : throw new ArgumentNullException(nameof(sourceSeed));
            StatePath = string.IsNullOrWhiteSpace(statePath)
                ? Path.Combine(Application.persistentDataPath, "ProjectX", "Profiles", "main_character_inventory.json")
                : statePath;
            saveStore = new ProjectXJsonFileSaveStore(StatePath);
            seedState = Parse(seedAsset.text, initialMoney, initialShenHun);
            Validate(seedState, true);
        }

        public string StatePath { get; }

        public ProjectXMainCharacterInventoryState LoadOrCreate()
        {
            if (saveStore.Exists)
            {
                ProjectXMainCharacterInventoryState existing = Load();
                // 正式玩家存档一旦存在，种子版本永远不能覆盖它。开发期需要换测试样本时，
                // 必须走显式 fixture/reset 命令并先备份；普通登录只读取玩家上次落盘状态。
                return existing;
            }

            // seed 只负责首次建档。建档后即切换为 state logicalId，后续所有数量变化、
            // 穿脱与整理都在同一持久文件上增加 revision 并原子替换。
            ProjectXMainCharacterInventoryState seed = Parse(seedAsset.text, seedState.money, seedState.shenHun);
            seed.logicalId = "standalone.main_character_inventory.state";
            seed.roleId = CreateTimestampRoleId();
            Save(seed);
            return seed;
        }

        public ProjectXMainCharacterInventoryState Load()
        {
            string json = saveStore.Read();
            ProjectXMainCharacterInventoryState state = Parse(json, seedState.money, seedState.shenHun);
            if (string.IsNullOrWhiteSpace(state.roleId))
            {
                // v1旧存档没有本地角色ID。只在首次迁移时生成并原子落盘；以后打开人物页
                // 始终读取同一个值，不能按窗口打开时间重算。
                state.roleId = CreateTimestampRoleId();
                Save(state);
                return state;
            }
            Validate(state, false);
            return state;
        }

        /// <summary>
        /// 为新建本地角色档生成时间戳ID。Interlocked保证同一进程即使同一时钟刻度
        /// 连续建档也严格递增；未来多存档槽只需为服务传入不同statePath。
        /// </summary>
        public static string CreateTimestampRoleId()
        {
            long timestamp = DateTime.UtcNow.Ticks - UnixEpochTicks;
            while (true)
            {
                long previous = Interlocked.Read(ref lastIssuedRoleTimestamp);
                long candidate = Math.Max(timestamp, previous + 1L);
                if (Interlocked.CompareExchange(ref lastIssuedRoleTimestamp, candidate, previous) == previous)
                    return candidate.ToString(CultureInfo.InvariantCulture);
            }
        }

        public ProjectXMainCharacterInventoryState WearFromBag(int bagPosition)
        {
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXMainCharacterBagItem incoming = state.bag.SingleOrDefault(value => value.pos == bagPosition);
            if (incoming == null || incoming.id <= 0 || incoming.isEquip != 1)
                throw new InvalidOperationException("Bag position does not contain protagonist equipment: " + bagPosition);

            int slot = SlotForType(incoming.type);
            if (slot == 0)
                throw new InvalidOperationException("Item type has no protagonist equipment slot: " + incoming.type);

            ProjectXMainCharacterEquippedItem previous = state.equip.SingleOrDefault(value => value.slot == slot);
            state.equip = state.equip.Where(value => value.slot != slot).Concat(new[]
            {
                new ProjectXMainCharacterEquippedItem { slot = slot, id = incoming.id, type = incoming.type }
            }).OrderBy(value => value.slot).ToArray();

            if (previous == null)
                state.bag = state.bag.Where(value => value != incoming).ToArray();
            else
            {
                incoming.id = previous.id;
                incoming.type = previous.type;
                incoming.num = 1;
                incoming.isEquip = 1;
            }
            state.revision++;
            Save(state);
            return state;
        }

        public ProjectXMainCharacterInventoryState UnequipToBag(int slot)
        {
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXMainCharacterEquippedItem equipped = state.equip.SingleOrDefault(value => value.slot == slot);
            if (equipped == null)
                throw new InvalidOperationException("Protagonist equipment slot is empty: " + slot);

            int free = -1;
            for (int pos = 0; pos < state.unlockedBagCapacity; pos++)
                if (state.bag.All(value => value.pos != pos)) { free = pos; break; }
            if (free < 0)
                throw new InvalidOperationException("Protagonist bag is full.");

            state.equip = state.equip.Where(value => value != equipped).ToArray();
            state.bag = state.bag.Concat(new[]
            {
                new ProjectXMainCharacterBagItem
                {
                    pos = free, id = equipped.id, num = 1, type = equipped.type, isEquip = 1
                }
            }).OrderBy(value => value.pos).ToArray();
            state.revision++;
            Save(state);
            return state;
        }

        public ProjectXMainCharacterInventoryState SortBag()
        {
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXMainCharacterBagItem[] ordered = state.bag.OrderBy(value => value.pos).ToArray();
            for (int i = 0; i < ordered.Length; i++) ordered[i].pos = i;
            state.bag = ordered;
            state.revision++;
            Save(state);
            return state;
        }

        /// <summary>
        /// 为新档或尚未拥有本地生命字段的旧档补一次初始满血。该迁移只执行一次；
        /// 后续装备改变生命上限、窗口重复打开都不会覆盖已经持久化的当前生命。
        /// </summary>
        public ProjectXMainCharacterInventoryState EnsureCurrentHpInitialized(long computedMaxHp)
        {
            if (computedMaxHp <= 0) throw new ArgumentOutOfRangeException(nameof(computedMaxHp));
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            if (state.currentHpInitialized) return state;
            state.currentHp = computedMaxHp;
            state.currentHpInitialized = true;
            state.revision++;
            Save(state);
            return state;
        }

        /// <summary>供后续战斗/治疗本地事务写回当前生命；人物页只读取，不调用。</summary>
        public ProjectXMainCharacterInventoryState SetCurrentHp(long currentHp, long computedMaxHp)
        {
            if (computedMaxHp <= 0) throw new ArgumentOutOfRangeException(nameof(computedMaxHp));
            if (currentHp < 0 || currentHp > computedMaxHp) throw new ArgumentOutOfRangeException(nameof(currentHp));
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            state.currentHp = currentHp;
            state.currentHpInitialized = true;
            state.revision++;
            Save(state);
            return state;
        }

        /// <summary>
        /// 等价于原协议 15 的背包数量扣减边界。使用与丢弃最终都通过同一原子操作落盘，
        /// 数量归零时删除格子；调用方仍须分别负责“使用效果”和确认弹窗，不能在这里混写业务。
        /// </summary>
        public ProjectXMainCharacterInventoryState ConsumeFromBag(int bagPosition, int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXMainCharacterBagItem item = state.bag.SingleOrDefault(value => value.pos == bagPosition);
            if (item == null) throw new InvalidOperationException("Bag position is empty: " + bagPosition);
            if (item.isEquip == 1) throw new InvalidOperationException("Equipment cannot be consumed: " + bagPosition);
            if (item.num < amount) throw new InvalidOperationException("Bag item count is insufficient: " + bagPosition);

            item.num -= amount;
            if (item.num == 0) state.bag = state.bag.Where(value => value != item).ToArray();
            state.revision++;
            Save(state);
            return state;
        }

        /// <summary>
        /// 原 QuerySynthesisItem op=4/5 的本地等价事务：按配方整组扣除材料，并把产物
        /// 合并到同 ID 普通堆叠或首个空格。材料不足、格满时整个事务不落盘。
        /// </summary>
        public ProjectXMainCharacterInventoryState SynthesizeFromBag(int bagPosition, int materialPerCraft,
            int targetItemId, int targetType, int targetPerCraft, bool craftAll)
        {
            if (materialPerCraft <= 0 || targetItemId <= 0 || targetPerCraft <= 0)
                throw new ArgumentOutOfRangeException(nameof(materialPerCraft));
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXMainCharacterBagItem material = state.bag.SingleOrDefault(value => value.pos == bagPosition);
            if (material == null || material.isEquip == 1)
                throw new InvalidOperationException("Synthesis material is missing: " + bagPosition);
            int crafts = craftAll ? material.num / materialPerCraft : 1;
            if (crafts < 1 || material.num < crafts * materialPerCraft)
                throw new InvalidOperationException("Synthesis material count is insufficient: " + bagPosition);

            int produced = checked(crafts * targetPerCraft);
            ProjectXMainCharacterBagItem existingTarget = state.bag.FirstOrDefault(value =>
                value.id == targetItemId && value.isEquip == 0);
            bool materialRemoved = material.num == crafts * materialPerCraft;
            int targetPosition = existingTarget?.pos ?? (materialRemoved ? material.pos : FirstFreePosition(state));
            if (targetPosition < 0) throw new InvalidOperationException("Protagonist bag is full.");

            material.num -= crafts * materialPerCraft;
            if (material.num == 0) state.bag = state.bag.Where(value => value != material).ToArray();
            if (existingTarget != null) existingTarget.num = checked(existingTarget.num + produced);
            else state.bag = state.bag.Concat(new[]
            {
                new ProjectXMainCharacterBagItem
                {
                    pos = targetPosition, id = targetItemId, num = produced, type = targetType, isEquip = 0
                }
            }).OrderBy(value => value.pos).ToArray();
            state.revision++;
            Save(state);
            return state;
        }

        /// <summary>一个事务内扣除使用物品、增加真实掉落物/货币并保存，防止只扣道具未发奖励。</summary>
        public ProjectXMainCharacterInventoryState UseFromBag(int bagPosition, int amount,
            ProjectXRoleItemUseReward[] rewards, Func<int, int> itemTypeResolver)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (rewards == null || rewards.Length == 0)
                throw new InvalidOperationException("Item use has no authoritative reward rule.");
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXMainCharacterBagItem item = state.bag.SingleOrDefault(value => value.pos == bagPosition);
            if (item == null || item.isEquip == 1 || item.num < amount)
                throw new InvalidOperationException("Usable bag item is missing or insufficient: " + bagPosition);

            // 先在副本状态上完成容量检查与全部奖励合并，再进行一次原子保存。
            item.num -= amount;
            if (item.num == 0) state.bag = state.bag.Where(value => value != item).ToArray();
            foreach (ProjectXRoleItemUseReward reward in rewards)
            {
                int total = checked(reward.num * amount);
                if (reward.type == 60000) state.money = checked(state.money + total);
                else if (reward.type == 60014) state.shenHun = checked(state.shenHun + total);
                else
                {
                    ProjectXMainCharacterBagItem stack = state.bag.FirstOrDefault(value =>
                        value.id == reward.type && value.isEquip == 0);
                    if (stack != null) stack.num = checked(stack.num + total);
                    else
                    {
                        int free = FirstFreePosition(state);
                        if (free < 0) throw new InvalidOperationException("Protagonist bag is full.");
                        state.bag = state.bag.Concat(new[]
                        {
                            new ProjectXMainCharacterBagItem
                            {
                                pos = free, id = reward.type, num = total,
                                type = itemTypeResolver(reward.type), isEquip = 0
                            }
                        }).OrderBy(value => value.pos).ToArray();
                    }
                }
            }
            state.revision++;
            Save(state);
            return state;
        }

        private static int FirstFreePosition(ProjectXMainCharacterInventoryState state)
        {
            for (int pos = 0; pos < state.unlockedBagCapacity; pos++)
                if (state.bag.All(value => value.pos != pos)) return pos;
            return -1;
        }

        public void Save(ProjectXMainCharacterInventoryState state)
        {
            Validate(state, false);
            saveStore.Write(JsonUtility.ToJson(state, true) + "\n");
        }

        public static int SlotForType(int type)
        {
            int[] bases = { 1, 31, 41, 51, 61, 71, 81, 91 };
            int[] slots = { 5, 1, 2, 3, 4, 6, 8, 7 };
            for (int i = 0; i < bases.Length; i++)
                if (type >= bases[i] && type <= bases[i] + 5) return slots[i];
            return 0;
        }

        private static ProjectXMainCharacterInventoryState Parse(string json, int defaultMoney, int defaultShenHun)
        {
            ProjectXMainCharacterInventoryState state = JsonUtility.FromJson<ProjectXMainCharacterInventoryState>(json);
            if (state == null) throw new InvalidDataException("Main-character inventory JSON could not be parsed.");
            if (state.bag == null) state.bag = Array.Empty<ProjectXMainCharacterBagItem>();
            if (state.equip == null) state.equip = Array.Empty<ProjectXMainCharacterEquippedItem>();
            // Additive v1 migration: older saves implicitly used the frozen
            // player snapshot's fully opened 200-slot package.
            if (state.unlockedBagCapacity <= 0) state.unlockedBagCapacity = BagCapacity;
            // v1 旧存档没有钱包字段；从同版本首次种子补一次，绝不覆盖已写入的新值。
            if (!json.Contains("\"money\"")) state.money = defaultMoney;
            if (!json.Contains("\"shenHun\"")) state.shenHun = defaultShenHun;
            return state;
        }

        private static void Validate(ProjectXMainCharacterInventoryState state, bool seed)
        {
            if (state.schemaVersion != 1 || state.protocolContract != ProtocolContract || state.bagCapacity != BagCapacity)
                throw new InvalidDataException("Main-character inventory contract is invalid.");
            if (state.unlockedBagCapacity < 1 || state.unlockedBagCapacity > BagCapacity)
                throw new InvalidDataException("Main-character unlocked bag capacity is invalid.");
            if (state.money < 0 || state.shenHun < 0)
                throw new InvalidDataException("Main-character wallet state is invalid.");
            if (state.currentHp < 0)
                throw new InvalidDataException("Main-character current HP is invalid.");
            if (seed && state.logicalId != "standalone.main_character_inventory.seed")
                throw new InvalidDataException("Main-character inventory seed logical id is invalid.");
            if (!seed && (!long.TryParse(state.roleId, NumberStyles.None, CultureInfo.InvariantCulture,
                    out long roleTimestamp) || roleTimestamp <= 0))
                throw new InvalidDataException("Main-character timestamp role id is invalid.");
            if (state.bag.Any(value => value == null || value.pos < 0 || value.pos >= BagCapacity || value.id <= 0 || value.num <= 0) ||
                state.bag.GroupBy(value => value.pos).Any(group => group.Count() != 1))
                throw new InvalidDataException("Main-character bag state is invalid.");
            if (state.equip.Any(value => value == null || value.slot < 1 || value.slot > EquipSlotCount || value.id <= 0 || SlotForType(value.type) != value.slot) ||
                state.equip.GroupBy(value => value.slot).Any(group => group.Count() != 1))
                throw new InvalidDataException("Main-character equipped state is invalid.");
        }
    }
}
