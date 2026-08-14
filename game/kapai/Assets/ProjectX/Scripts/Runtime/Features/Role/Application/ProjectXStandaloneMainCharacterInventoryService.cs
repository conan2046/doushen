using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class ProjectXEquipmentAttribute
    {
        public int type;
        public long value;
        public int star;
        public long cost;
    }

    [Serializable]
    public class ProjectXMainCharacterItemInstance
    {
        public int id;
        public int num = 1;
        public int type;
        public int strengthenLevel;
        public ProjectXEquipmentAttribute[] cuilian = Array.Empty<ProjectXEquipmentAttribute>();
        public ProjectXEquipmentAttribute[] xilian = Array.Empty<ProjectXEquipmentAttribute>();
        public ProjectXEquipmentAttribute[] savedXilian = Array.Empty<ProjectXEquipmentAttribute>();
        public string customName = string.Empty;
    }

    [Serializable]
    public sealed class ProjectXMainCharacterBagItem : ProjectXMainCharacterItemInstance
    {
        public int pos;
        public int isEquip;
    }

    [Serializable]
    public sealed class ProjectXMainCharacterEquippedItem : ProjectXMainCharacterItemInstance
    {
        public int slot;
    }

    [Serializable]
    public sealed class ProjectXInventoryTransactionRecord
    {
        public string transactionId;
        public string operation;
        public bool success;
        public string errorCode;
        public int revision;
        public int slot;
        public int bagPosition;
        public int displacedBagPosition = -1;
    }

    public sealed class ProjectXInventoryTransactionResult
    {
        public ProjectXMainCharacterInventoryState state;
        public ProjectXInventoryTransactionRecord record;
        public bool replayed;
        public bool Success => record != null && record.success;
        public string ErrorCode => record?.errorCode ?? "INTERNAL_ERROR";
    }

    [Serializable]
    public sealed class ProjectXMainCharacterInventoryState
    {
        public int schemaVersion = 2;
        // Seed 版本只用于开发期可控地刷新测试数据；正常穿戴、整理不会改变它。
        public int seedRevision;
        public string logicalId = "standalone.main_character_inventory.state";
        public string protocolContract = ProjectXStandaloneMainCharacterInventoryService.ProtocolContract;
        public string saveId;
        // 单机版角色身份使用建档时的 Unix 秒级时间戳；防碰撞序号只用于存档身份，
        // 界面按用户确认只显示连字符前的时间戳部分。全链路保持字符串避免精度损失。
        public string roleId;
        // 单机角色名与背包、装备共用同一saveId存档，保证改名和改名卡扣除可原子提交。
        public string playerName;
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
        public ProjectXInventoryTransactionRecord[] transactions = Array.Empty<ProjectXInventoryTransactionRecord>();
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
        public const string ProtocolContract = "projectx.standalone.main-character-inventory.v2";
        public const string LegacyProtocolContract = "projectx.standalone.main-character-inventory.v1";
        public const string DefaultSaveId = "default";
        public const int EquipSlotCount = 8;
        public const int BagCapacity = 200;
        public const int RenameCardItemId = 2503;
        public const int RenameCardItemType = 22;
        private static readonly object RoleIdLock = new object();
        private static long lastIssuedRoleUnixSeconds = -1;
        private static int lastIssuedRoleSequence = -1;

        private readonly TextAsset seedAsset;
        private readonly IProjectXSaveStore saveStore;
        private readonly IProjectXSaveStore legacySaveStore;
        private readonly ProjectXMainCharacterInventoryState seedState;
        private readonly string defaultPlayerName;
        private readonly string[] forbiddenPlayerNameWords;
        private readonly Dictionary<string, ProjectXInventoryTransactionRecord> transientFailures =
            new Dictionary<string, ProjectXInventoryTransactionRecord>(StringComparer.Ordinal);

        public ProjectXStandaloneMainCharacterInventoryService(TextAsset sourceSeed, int initialMoney, int initialShenHun,
            string statePath = null, string saveId = null, IProjectXSaveStore store = null,
            IProjectXSaveStore legacyStore = null, string initialPlayerName = "Player",
            IEnumerable<string> forbiddenNameWords = null)
        {
            seedAsset = sourceSeed != null ? sourceSeed : throw new ArgumentNullException(nameof(sourceSeed));
            SaveId = ValidateSaveId(string.IsNullOrWhiteSpace(saveId) ? DefaultSaveId : saveId);
            string profilesRoot = Path.Combine(Application.persistentDataPath, "ProjectX", "Profiles");
            LegacyStatePath = Path.Combine(profilesRoot, "main_character_inventory.json");
            StatePath = string.IsNullOrWhiteSpace(statePath)
                ? Path.Combine(profilesRoot, "Saves", SaveId, "main_character_inventory.v2.json")
                : statePath;
            saveStore = store ?? new ProjectXJsonFileSaveStore(StatePath);
            legacySaveStore = legacyStore ?? (statePath == null && SaveId == DefaultSaveId
                ? new ProjectXJsonFileSaveStore(LegacyStatePath)
                : null);
            defaultPlayerName = NormalizeAndValidateDefaultPlayerName(initialPlayerName);
            forbiddenPlayerNameWords = (forbiddenNameWords ?? Array.Empty<string>())
                .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.Ordinal).ToArray();
            seedState = Parse(seedAsset.text, initialMoney, initialShenHun, SaveId, true);
            seedState.playerName = defaultPlayerName;
            Validate(seedState, true);
        }

        public string StatePath { get; }
        public string LegacyStatePath { get; }
        public string SaveId { get; }

        public ProjectXMainCharacterInventoryState LoadOrCreate()
        {
            if (saveStore.Exists)
            {
                ProjectXMainCharacterInventoryState existing = Load();
                // 正式玩家存档一旦存在，种子版本永远不能覆盖它。开发期需要换测试样本时，
                // 必须走显式 fixture/reset 命令并先备份；普通登录只读取玩家上次落盘状态。
                return existing;
            }

            if (legacySaveStore != null && legacySaveStore.Exists)
            {
                // 加法迁移：只读 v1 单文件并写入新的 saveId 目录；原文件绝不覆盖或删除。
                ProjectXMainCharacterInventoryState migrated = Parse(legacySaveStore.Read(),
                    seedState.money, seedState.shenHun, SaveId, false);
                migrated.logicalId = "standalone.main_character_inventory.state";
                if (string.IsNullOrWhiteSpace(migrated.playerName)) migrated.playerName = defaultPlayerName;
                if (string.IsNullOrWhiteSpace(migrated.roleId))
                    migrated.roleId = CreateTimestampRoleId(Path.GetDirectoryName(Path.GetDirectoryName(StatePath)));
                Save(migrated);
                return migrated;
            }

            // seed 只负责首次建档。建档后即切换为 state logicalId，后续所有数量变化、
            // 穿脱与整理都在同一持久文件上增加 revision 并原子替换。
            ProjectXMainCharacterInventoryState seed = Parse(seedAsset.text, seedState.money, seedState.shenHun,
                SaveId, true);
            seed.logicalId = "standalone.main_character_inventory.state";
            seed.roleId = CreateTimestampRoleId(Path.GetDirectoryName(Path.GetDirectoryName(StatePath)));
            seed.playerName = defaultPlayerName;
            Save(seed);
            return seed;
        }

        public ProjectXMainCharacterInventoryState Load()
        {
            string json = saveStore.Read();
            Match storedRoleIdMatch = Regex.Match(json,
                "\\\"roleId\\\"\\s*:\\s*\\\"(?<id>[^\\\"]*)\\\"");
            string storedRoleId = storedRoleIdMatch.Success ? storedRoleIdMatch.Groups["id"].Value : string.Empty;
            ProjectXMainCharacterInventoryState state = Parse(json, seedState.money, seedState.shenHun, SaveId, false);
            bool playerNameMissing = string.IsNullOrWhiteSpace(state.playerName);
            if (playerNameMissing) state.playerName = defaultPlayerName;
            if (string.IsNullOrWhiteSpace(state.roleId))
            {
                // v1旧存档没有本地角色ID。只在首次迁移时生成并原子落盘；以后打开人物页
                // 始终读取同一个值，不能按窗口打开时间重算。
                state.roleId = CreateTimestampRoleId(Path.GetDirectoryName(Path.GetDirectoryName(StatePath)));
                Save(state);
                return state;
            }
            if (!string.Equals(storedRoleId, state.roleId, StringComparison.Ordinal))
            {
                // 加法迁移：旧日期明文/Unix 100ns ID 只转换身份字段，
                // 其余玩家状态原样保留并通过同一原子存档接口落盘。
                Save(state);
                return state;
            }
            if (playerNameMissing)
            {
                // 加法迁移不算玩家业务事务，因此不推进revision；只把静态档案名落入当前saveId。
                Save(state);
                return state;
            }
            Validate(state, false);
            return state;
        }

        /// <summary>
        /// 单机改名事务：校验姓名并在同一状态副本中扣除一张2503改名卡；
        /// Commit只进行一次原子写入，成功revision恰好加一，失败不落盘。
        /// </summary>
        public ProjectXInventoryTransactionResult RenamePlayer(string transactionId, string requestedName)
        {
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXInventoryTransactionResult replay = Replay(state, transactionId);
            if (replay != null) return replay;

            string normalized = (requestedName ?? string.Empty).Trim();
            string validationError = ValidatePlayerName(normalized, state.playerName, forbiddenPlayerNameWords);
            if (!string.IsNullOrEmpty(validationError))
                return Fail(state, transactionId, "rename", validationError);

            ProjectXMainCharacterBagItem card = state.bag.FirstOrDefault(value =>
                value.id == RenameCardItemId && value.type == RenameCardItemType && value.isEquip == 0);
            if (card == null || card.num < 1)
                return Fail(state, transactionId, "rename", "RENAME_CARD_MISSING");

            card.num--;
            int cardPosition = card.pos;
            if (card.num == 0) state.bag = state.bag.Where(value => value != card).ToArray();
            state.playerName = normalized;
            return Commit(state, transactionId, "rename", 0, cardPosition, -1);
        }

        public static string ValidatePlayerName(string requestedName, string currentName,
            IEnumerable<string> forbiddenNameWords = null)
        {
            if (string.IsNullOrWhiteSpace(requestedName)) return "EMPTY_NAME";
            string normalized = requestedName.Trim();
            if (string.Equals(normalized, currentName, StringComparison.Ordinal)) return "NAME_UNCHANGED";
            int length = new StringInfo(normalized).LengthInTextElements;
            if (length < 1 || length > 6) return "INVALID_LENGTH";
            if (Regex.IsMatch(normalized, "[&'\"\\\\/|\\[\\]#,;@%\\s]") ||
                normalized.IndexOf("gm", StringComparison.OrdinalIgnoreCase) >= 0)
                return "ILLEGAL_NAME";
            if ((forbiddenNameWords ?? Array.Empty<string>()).Any(value =>
                    !string.IsNullOrEmpty(value) && normalized.Contains(value)))
                return "ILLEGAL_NAME";
            return string.Empty;
        }

        private static string NormalizeAndValidateDefaultPlayerName(string value)
        {
            string normalized = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(normalized)) throw new ArgumentException("Default player name is empty.", nameof(value));
            return normalized;
        }

        /// <summary>
        /// 为新建本地角色档生成 Unix 秒级时间戳ID。存档始终保留四位以上序号以处理
        /// 同秒建档、进程重启与时钟回拨；界面只显示秒级时间戳主体。
        /// </summary>
        public static string CreateTimestampRoleId(string savesRoot = null)
        {
            lock (RoleIdLock)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                long maxUnixSeconds = lastIssuedRoleUnixSeconds;
                int maxSequence = lastIssuedRoleSequence;
                if (!string.IsNullOrWhiteSpace(savesRoot) && Directory.Exists(savesRoot))
                {
                    foreach (string path in Directory.GetFiles(savesRoot, "main_character_inventory.v2.json",
                                 SearchOption.AllDirectories))
                    {
                        Match match = Regex.Match(File.ReadAllText(path, Encoding.UTF8),
                            "\\\"roleId\\\"\\s*:\\s*\\\"(?<id>[^\\\"]+)\\\"");
                        if (!match.Success) continue;
                        string normalized = NormalizeTimestampRoleId(match.Groups["id"].Value);
                        Match normalizedMatch = Regex.Match(normalized ?? string.Empty,
                            "^(?<seconds>[0-9]{10,12})-(?<seq>[0-9]{4,})$");
                        if (!normalizedMatch.Success) continue;
                        long seconds = long.Parse(normalizedMatch.Groups["seconds"].Value,
                            CultureInfo.InvariantCulture);
                        int seq = int.Parse(normalizedMatch.Groups["seq"].Value, CultureInfo.InvariantCulture);
                        if (seconds > maxUnixSeconds || (seconds == maxUnixSeconds && seq > maxSequence))
                        {
                            maxUnixSeconds = seconds;
                            maxSequence = seq;
                        }
                    }
                }

                long issuedUnixSeconds = Math.Max(now, maxUnixSeconds);
                int issuedSequence = issuedUnixSeconds == maxUnixSeconds ? checked(maxSequence + 1) : 0;
                lastIssuedRoleUnixSeconds = issuedUnixSeconds;
                lastIssuedRoleSequence = issuedSequence;
                return issuedUnixSeconds.ToString(CultureInfo.InvariantCulture) + "-" +
                       issuedSequence.ToString("D4", CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// 角色页按用户确认只显示截图中的 Unix 秒级时间戳，不显示内部防碰撞序号。
        /// </summary>
        public static string GetTimestampRoleIdForDisplay(string roleId)
        {
            string normalized = NormalizeTimestampRoleId(roleId);
            Match match = Regex.Match(normalized ?? string.Empty, "^(?<seconds>[0-9]{10,12})-[0-9]{4,}$");
            return match.Success ? match.Groups["seconds"].Value : string.Empty;
        }

        public ProjectXMainCharacterInventoryState WearFromBag(int bagPosition)
        {
            ProjectXMainCharacterInventoryState current = LoadOrCreate();
            ProjectXMainCharacterBagItem incoming = current.bag.SingleOrDefault(value => value.pos == bagPosition);
            int profession = incoming == null ? 0 : ProfessionForType(incoming.type);
            ProjectXInventoryTransactionResult result = WearFromBag(
                Guid.NewGuid().ToString("N"), bagPosition, profession);
            if (!result.Success) throw new InvalidOperationException(result.ErrorCode);
            return result.state;
        }

        public ProjectXInventoryTransactionResult WearFromBag(string transactionId, int bagPosition, int profession)
        {
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXInventoryTransactionResult replay = Replay(state, transactionId);
            if (replay != null) return replay;

            if (bagPosition < 0 || bagPosition >= state.unlockedBagCapacity)
                return Fail(state, transactionId, "wear", "INVALID_BAG_POSITION", bagPosition: bagPosition);
            ProjectXMainCharacterBagItem incoming = state.bag.SingleOrDefault(value => value.pos == bagPosition);
            if (incoming == null || incoming.id <= 0 || incoming.isEquip != 1)
                return Fail(state, transactionId, "wear", "NOT_EQUIPMENT", bagPosition: bagPosition);
            int slot = SlotForType(incoming.type);
            if (slot == 0)
                return Fail(state, transactionId, "wear", "INVALID_EQUIPMENT_TYPE", bagPosition: bagPosition);
            if (profession < 1 || profession > 6 || ProfessionForType(incoming.type) != profession)
                return Fail(state, transactionId, "wear", "WRONG_PROFESSION", slot, bagPosition);

            ProjectXMainCharacterEquippedItem previous = state.equip.SingleOrDefault(value => value.slot == slot);
            int displacedPosition = -1;
            state.equip = state.equip.Where(value => value.slot != slot)
                .Concat(new[] { ToEquipped(incoming, slot) }).OrderBy(value => value.slot).ToArray();
            if (previous == null)
                state.bag = state.bag.Where(value => value != incoming).ToArray();
            else
            {
                // 原服规则：存在“除来件格以外”的空格时，旧装备去首空格；只有满包时原格直换。
                int free = FirstFreePosition(state, bagPosition);
                displacedPosition = free >= 0 ? free : bagPosition;
                state.bag = state.bag.Where(value => value != incoming)
                    .Concat(new[] { ToBag(previous, displacedPosition) }).OrderBy(value => value.pos).ToArray();
            }

            return Commit(state, transactionId, "wear", slot, bagPosition, displacedPosition);
        }

        public ProjectXMainCharacterInventoryState UnequipToBag(int slot)
        {
            ProjectXInventoryTransactionResult result = UnequipToBag(Guid.NewGuid().ToString("N"), slot);
            if (!result.Success) throw new InvalidOperationException(result.ErrorCode);
            return result.state;
        }

        public ProjectXInventoryTransactionResult UnequipToBag(string transactionId, int slot)
        {
            ProjectXMainCharacterInventoryState state = LoadOrCreate();
            ProjectXInventoryTransactionResult replay = Replay(state, transactionId);
            if (replay != null) return replay;
            if (slot < 1 || slot > EquipSlotCount)
                return Fail(state, transactionId, "unequip", "INVALID_EQUIPMENT_SLOT", slot);
            ProjectXMainCharacterEquippedItem equipped = state.equip.SingleOrDefault(value => value.slot == slot);
            if (equipped == null)
                return Fail(state, transactionId, "unequip", "EMPTY_EQUIPMENT_SLOT", slot);
            int free = FirstFreePosition(state);
            if (free < 0)
                return Fail(state, transactionId, "unequip", "BAG_FULL", slot);

            state.equip = state.equip.Where(value => value != equipped).ToArray();
            state.bag = state.bag.Concat(new[] { ToBag(equipped, free) })
                .OrderBy(value => value.pos).ToArray();
            return Commit(state, transactionId, "unequip", slot, -1, free);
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

        private static int FirstFreePosition(ProjectXMainCharacterInventoryState state, int positionTreatedAsOccupied = -1)
        {
            for (int pos = 0; pos < state.unlockedBagCapacity; pos++)
                if (pos != positionTreatedAsOccupied && state.bag.All(value => value.pos != pos)) return pos;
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

        public static int ProfessionForType(int type)
        {
            if (SlotForType(type) == 0) return 0;
            int profession = type % 10;
            return profession >= 1 && profession <= 6 ? profession : 0;
        }

        private static string NormalizeTimestampRoleId(string roleId)
        {
            if (string.IsNullOrWhiteSpace(roleId)) return null;
            Match current = Regex.Match(roleId, "^(?<seconds>[0-9]{10,12})-(?<seq>[0-9]{4,})$");
            if (current.Success) return roleId;

            Match displayOnly = Regex.Match(roleId, "^(?<seconds>[0-9]{10,12})$");
            if (displayOnly.Success) return displayOnly.Groups["seconds"].Value + "-0000";

            Match dateText = Regex.Match(roleId, "^(?<date>[0-9]{17})-(?<seq>[0-9]+)$");
            if (dateText.Success && DateTime.TryParseExact(dateText.Groups["date"].Value,
                    "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime utc))
            {
                long seconds = new DateTimeOffset(utc).ToUnixTimeSeconds();
                int sequence = int.Parse(dateText.Groups["seq"].Value, CultureInfo.InvariantCulture);
                return seconds.ToString(CultureInfo.InvariantCulture) + "-" +
                       sequence.ToString("D4", CultureInfo.InvariantCulture);
            }

            // v1 曾使用“距 Unix 纪元100纳秒数”的十进制字符串。
            if (Regex.IsMatch(roleId, "^[0-9]{16,19}$") &&
                long.TryParse(roleId, NumberStyles.None, CultureInfo.InvariantCulture, out long unixHundredNanoseconds))
                return (unixHundredNanoseconds / 10000000L).ToString(CultureInfo.InvariantCulture) + "-0000";
            return null;
        }

        private static ProjectXMainCharacterInventoryState Parse(string json, int defaultMoney, int defaultShenHun,
            string saveId, bool seed)
        {
            ProjectXMainCharacterInventoryState state = JsonUtility.FromJson<ProjectXMainCharacterInventoryState>(json);
            if (state == null) throw new InvalidDataException("Main-character inventory JSON could not be parsed.");
            bool legacy = state.schemaVersion == 1 &&
                          (string.IsNullOrWhiteSpace(state.protocolContract) ||
                           state.protocolContract == LegacyProtocolContract);
            if (!legacy && (state.schemaVersion != 2 || state.protocolContract != ProtocolContract))
                throw new InvalidDataException("Main-character inventory schema is unsupported.");
            state.schemaVersion = 2;
            state.protocolContract = ProtocolContract;
            state.saveId = saveId;
            state.roleId = NormalizeTimestampRoleId(state.roleId);
            if (state.bag == null) state.bag = Array.Empty<ProjectXMainCharacterBagItem>();
            if (state.equip == null) state.equip = Array.Empty<ProjectXMainCharacterEquippedItem>();
            if (state.transactions == null) state.transactions = Array.Empty<ProjectXInventoryTransactionRecord>();
            foreach (ProjectXMainCharacterBagItem item in state.bag) Normalize(item);
            foreach (ProjectXMainCharacterEquippedItem item in state.equip) Normalize(item);
            // Additive v1 migration: older saves implicitly used the frozen
            // player snapshot's fully opened 200-slot package.
            if (state.unlockedBagCapacity <= 0) state.unlockedBagCapacity = BagCapacity;
            // v1 旧存档没有钱包字段；从同版本首次种子补一次，绝不覆盖已写入的新值。
            if (!json.Contains("\"money\"")) state.money = defaultMoney;
            if (!json.Contains("\"shenHun\"")) state.shenHun = defaultShenHun;
            if (seed) state.roleId = null;
            return state;
        }

        private static void Validate(ProjectXMainCharacterInventoryState state, bool seed)
        {
            if (state.schemaVersion != 2 || state.protocolContract != ProtocolContract ||
                state.saveId != ValidateSaveId(state.saveId) || state.bagCapacity != BagCapacity)
                throw new InvalidDataException("Main-character inventory contract is invalid.");
            if (state.unlockedBagCapacity < 1 || state.unlockedBagCapacity > BagCapacity)
                throw new InvalidDataException("Main-character unlocked bag capacity is invalid.");
            if (state.money < 0 || state.shenHun < 0)
                throw new InvalidDataException("Main-character wallet state is invalid.");
            if (state.currentHp < 0)
                throw new InvalidDataException("Main-character current HP is invalid.");
            if (string.IsNullOrWhiteSpace(state.playerName))
                throw new InvalidDataException("Main-character player name is invalid.");
            if (seed && state.logicalId != "standalone.main_character_inventory.seed")
                throw new InvalidDataException("Main-character inventory seed logical id is invalid.");
            if (!seed && !Regex.IsMatch(state.roleId ?? string.Empty, "^[0-9]{10,12}-[0-9]{4,}$"))
                throw new InvalidDataException("Main-character timestamp role id is invalid.");
            if (state.bag.Any(value => !ValidItem(value) || value.pos < 0 || value.pos >= BagCapacity) ||
                state.bag.GroupBy(value => value.pos).Any(group => group.Count() != 1))
                throw new InvalidDataException("Main-character bag state is invalid.");
            if (state.equip.Any(value => !ValidItem(value) || value.slot < 1 || value.slot > EquipSlotCount ||
                                         SlotForType(value.type) != value.slot) ||
                state.equip.GroupBy(value => value.slot).Any(group => group.Count() != 1))
                throw new InvalidDataException("Main-character equipped state is invalid.");
            if (state.transactions.Any(value => value == null || !value.success ||
                                                string.IsNullOrWhiteSpace(value.transactionId)) ||
                state.transactions.GroupBy(value => value.transactionId).Any(group => group.Count() != 1))
                throw new InvalidDataException("Main-character transaction ledger is invalid.");
        }

        private static void Normalize(ProjectXMainCharacterItemInstance item)
        {
            if (item == null) return;
            if (item.num <= 0) item.num = 1;
            if (item.cuilian == null) item.cuilian = Array.Empty<ProjectXEquipmentAttribute>();
            if (item.xilian == null) item.xilian = Array.Empty<ProjectXEquipmentAttribute>();
            if (item.savedXilian == null) item.savedXilian = Array.Empty<ProjectXEquipmentAttribute>();
            if (item.customName == null) item.customName = string.Empty;
        }

        private static bool ValidItem(ProjectXMainCharacterItemInstance item)
        {
            return item != null && item.id > 0 && item.num > 0 && item.strengthenLevel >= 0 &&
                   item.cuilian != null && item.cuilian.Length <= 5 &&
                   item.xilian != null && item.xilian.Length <= 4 &&
                   item.savedXilian != null && item.savedXilian.Length <= 4 &&
                   item.cuilian.All(ValidAttribute) && item.xilian.All(ValidAttribute) &&
                   item.savedXilian.All(ValidAttribute);
        }

        private static bool ValidAttribute(ProjectXEquipmentAttribute value) =>
            value != null && value.type >= 0 && value.value >= 0 && value.star >= 0 && value.cost >= 0;

        private static string ValidateSaveId(string saveId)
        {
            if (string.IsNullOrWhiteSpace(saveId) || !Regex.IsMatch(saveId, "^[A-Za-z0-9._-]{1,64}$"))
                throw new InvalidDataException("Standalone saveId is invalid.");
            return saveId;
        }

        private ProjectXInventoryTransactionResult Replay(ProjectXMainCharacterInventoryState state,
            string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
                return Fail(state, transactionId, "unknown", "INVALID_TRANSACTION_ID");
            ProjectXInventoryTransactionRecord persisted = state.transactions
                .FirstOrDefault(value => value.transactionId == transactionId);
            if (persisted != null) return new ProjectXInventoryTransactionResult
                { state = state, record = persisted, replayed = true };
            return transientFailures.TryGetValue(transactionId, out ProjectXInventoryTransactionRecord failed)
                ? new ProjectXInventoryTransactionResult { state = state, record = failed, replayed = true }
                : null;
        }

        private ProjectXInventoryTransactionResult Fail(ProjectXMainCharacterInventoryState state,
            string transactionId, string operation, string errorCode, int slot = 0, int bagPosition = -1)
        {
            var record = new ProjectXInventoryTransactionRecord
            {
                transactionId = transactionId ?? string.Empty,
                operation = operation,
                success = false,
                errorCode = errorCode,
                revision = state.revision,
                slot = slot,
                bagPosition = bagPosition
            };
            if (!string.IsNullOrWhiteSpace(transactionId)) transientFailures[transactionId] = record;
            return new ProjectXInventoryTransactionResult { state = state, record = record };
        }

        private ProjectXInventoryTransactionResult Commit(ProjectXMainCharacterInventoryState state,
            string transactionId, string operation, int slot, int bagPosition, int displacedBagPosition)
        {
            state.revision++;
            var record = new ProjectXInventoryTransactionRecord
            {
                transactionId = transactionId,
                operation = operation,
                success = true,
                errorCode = string.Empty,
                revision = state.revision,
                slot = slot,
                bagPosition = bagPosition,
                displacedBagPosition = displacedBagPosition
            };
            state.transactions = state.transactions.Concat(new[] { record }).ToArray();
            try
            {
                Save(state);
                transientFailures.Remove(transactionId);
                return new ProjectXInventoryTransactionResult { state = state, record = record };
            }
            catch
            {
                ProjectXMainCharacterInventoryState persisted = LoadOrCreate();
                return Fail(persisted, transactionId, operation, "SAVE_FAILED", slot, bagPosition);
            }
        }

        private static ProjectXMainCharacterEquippedItem ToEquipped(ProjectXMainCharacterBagItem source, int slot)
        {
            var target = new ProjectXMainCharacterEquippedItem { slot = slot };
            CopyInstance(source, target);
            return target;
        }

        private static ProjectXMainCharacterBagItem ToBag(ProjectXMainCharacterEquippedItem source, int position)
        {
            var target = new ProjectXMainCharacterBagItem { pos = position, isEquip = 1 };
            CopyInstance(source, target);
            return target;
        }

        private static void CopyInstance(ProjectXMainCharacterItemInstance source,
            ProjectXMainCharacterItemInstance target)
        {
            target.id = source.id;
            target.num = source.num;
            target.type = source.type;
            target.strengthenLevel = source.strengthenLevel;
            target.cuilian = source.cuilian ?? Array.Empty<ProjectXEquipmentAttribute>();
            target.xilian = source.xilian ?? Array.Empty<ProjectXEquipmentAttribute>();
            target.savedXilian = source.savedXilian ?? Array.Empty<ProjectXEquipmentAttribute>();
            target.customName = source.customName ?? string.Empty;
        }
    }
}
