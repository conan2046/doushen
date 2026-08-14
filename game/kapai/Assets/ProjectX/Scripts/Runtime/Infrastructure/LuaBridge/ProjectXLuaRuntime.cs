using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace ProjectX.Migration
{
    public sealed class ProjectXLuaRuntime : MonoBehaviour
    {
        private static readonly HashSet<string> AuditedModules = new HashSet<string>(StringComparer.Ordinal)
        {
            "View.WelfareActivity.ReceiveTiliUI",
            "View.FuBenMap.DailyFuBenUI",
            "View.KaPaiPet.PetBagFragmentSubUI",
            "View.Social.MasterUI",
            "View.tmp.CultivateJiBanUI",
            "View.Activity.LunDaoTaskDelegate",
            "View.TouchUI",
            "View.Pet.PetUIDef",
            "View.Pet.PetEquipSubUI",
            "View.Role.RoleMainUI",
            "View.Role.RoleAttrUI",
            "View.Role.RoleBagUI",
            "View.Role.GaiMingUI",
            "View.Role.RoleSynthesisUI",
            "View.Role.RoleResolve",
            "View.Role.PetEquipResolveUI",
            "View.Common.ItemInfoUI",
            "View.Common.InputNumUI",
            "View.Shop.ShopDef",
        };

        private static readonly string[] RoleBackpackModules =
        {
            "View.Role.RoleMainUI",
            "View.Role.RoleAttrUI",
            "View.Role.RoleBagUI",
            "View.Role.GaiMingUI",
            "View.Role.RoleSynthesisUI",
            "View.Role.RoleResolve",
            "View.Role.PetEquipResolveUI",
            "View.Common.ItemInfoUI",
            "View.Common.InputNumUI",
        };

        private LuaEnv luaEnv;
        private CocosUiCompatibilityRuntime compatibilityRuntime;
        private ProjectXLuaBridge bridge;
        private ProjectXStandaloneAcceptanceBridge standaloneBridge;
        private ProjectXLuaRoleBackpackBridge roleBackpackBridge;
        private readonly List<LuaTable> liveRoleBackpackViews = new List<LuaTable>();
        private LuaTable liveRoleMain;
        private LuaTable liveRoleOverlay;
        private Transform liveRoleHost;
        private LuaCocosNode liveRoleModelProxy;
        private ProjectXRoleModelController liveRoleModelController;
        private LuaFunction liveRoleCloseCallback;
        private LuaFunction liveRoleTabCallback;
        private int liveRoleCallbackDepth;
        private bool releaseLiveRoleCallbacksPending;
        [SerializeField] private TextAsset roleBackpackProfile;
        [SerializeField] private TextAsset roleBackpackInventorySeed;
        [SerializeField] private ProjectXMainCharacterItemDefinition[] roleBackpackItemDefinitions;
        [SerializeField] private ProjectXRoleAttributeRule[] roleBackpackAttributeRules;
        [SerializeField] private int[] roleBackpackSpriteItemIds;
        [SerializeField] private Sprite[] roleBackpackItemSprites;
        [SerializeField] private Sprite[] roleBackpackQualitySprites;
        [SerializeField] private string roleBackpackSaveId = ProjectXStandaloneMainCharacterInventoryService.DefaultSaveId;

        public bool IsInitialized => luaEnv != null;
        public int NodeLookupCount => bridge?.NodeLookupCount ?? 0;
        public int VisibleSetCount => bridge?.VisibleSetCount ?? 0;
        public int TouchEnabledSetCount => bridge?.TouchEnabledSetCount ?? 0;
        public int SwallowTouchesSetCount => bridge?.SwallowTouchesSetCount ?? 0;
        public int InteractiveMarkCount => bridge?.InteractiveMarkCount ?? 0;
        public int MessageDispatchCount => bridge?.MessageDispatchCount ?? 0;
        public string LastError { get; private set; }
        public string LocalLogPath { get; private set; }
        public string StandaloneCatalogSha256 => standaloneBridge?.CatalogSha256;
        public string StandaloneProfilePath => standaloneBridge?.ProfilePath;
        public int StandaloneDataLoads => standaloneBridge?.DataLoads ?? 0;
        public int StandaloneSaves => standaloneBridge?.Saves ?? 0;
        public int StandaloneReloads => standaloneBridge?.Reloads ?? 0;
        public int RoleItemTextureAttempts => roleBackpackBridge?.ItemTextureApplyAttempts ?? 0;
        public int RoleItemTextureSuccesses => roleBackpackBridge?.ItemTextureApplySuccesses ?? 0;
        public int RoleLastItemTextureId => roleBackpackBridge?.LastItemTextureId ?? 0;

        public void Initialize(CocosUiCompatibilityRuntime compatibility)
        {
            DisposeEnvironment();
            LastError = null;
            LocalLogPath = Path.Combine(Application.persistentDataPath, "ProjectX", "Logs", "xlua_runtime.log");
            try
            {
                compatibilityRuntime = compatibility;
                bridge = new ProjectXLuaBridge(compatibility, DispatchRoleBackpackMessage, CreateLiveRoleModelProxy);
                luaEnv = new LuaEnv();
                luaEnv.AddLoader(LoadAuditedModule);
                luaEnv.Global.Set("__unityBridge", bridge);
                standaloneBridge = new ProjectXStandaloneAcceptanceBridge();
                luaEnv.Global.Set("__standaloneData", standaloneBridge);
                ExecuteResource("ProjectXLua/Compatibility/bootstrap.lua", "@Compatibility/bootstrap.lua");
                if (roleBackpackProfile != null)
                {
                    roleBackpackBridge = new ProjectXLuaRoleBackpackBridge(
                        roleBackpackProfile, roleBackpackInventorySeed, roleBackpackItemDefinitions,
                        roleBackpackAttributeRules, roleBackpackSpriteItemIds, roleBackpackItemSprites,
                        roleBackpackQualitySprites, ResolveRoleBackpackSaveId());
                    luaEnv.Global.Set("__roleBackpackData", roleBackpackBridge);
                    ExecuteResource("ProjectXLua/Compatibility/role_backpack.lua", "@Compatibility/role_backpack.lua");
                    ExecuteResource("ProjectXLua/View/Global/ItemCellUI.lua", "@View/Global/ItemCellUI.lua");
                }
                ExecuteResource("ProjectXLua/Acceptance/receive_tili_acceptance.lua", "@Acceptance/receive_tili_acceptance.lua");
                ExecuteResource("ProjectXLua/Acceptance/frontend_batch_acceptance.lua", "@Acceptance/frontend_batch_acceptance.lua");
                ExecuteResource("ProjectXLua/Acceptance/node_init_acceptance.lua", "@Acceptance/node_init_acceptance.lua");
                ExecuteResource("ProjectXLua/Acceptance/literal_property_acceptance.lua", "@Acceptance/literal_property_acceptance.lua");
                ExecuteResource("ProjectXLua/Acceptance/standalone_profile_acceptance.lua", "@Acceptance/standalone_profile_acceptance.lua");
                ExecuteResource("ProjectXLua/Acceptance/standalone_player_acceptance.lua", "@Acceptance/standalone_player_acceptance.lua");
                ExecuteResource("ProjectXLua/Acceptance/standalone_bot_login_profile.lua", "@Acceptance/standalone_bot_login_profile.lua");
                WriteLocalLog("INFO", "LuaEnv initialized with audited module loader.");
            }
            catch (Exception exception)
            {
                RecordFailure("Initialize", exception);
                DisposeEnvironment();
                throw;
            }
        }

        public ProjectXLuaAcceptanceResult RunReceiveTili(LuaCocosNode previewParent, LuaCocosNode testParent)
        {
            if (luaEnv == null)
                throw new InvalidOperationException("xLua environment is not initialized.");
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunReceiveTiliAcceptance");
            if (function == null)
                throw new InvalidOperationException("RunReceiveTiliAcceptance was not loaded.");
            try
            {
                object[] values = function.Call(previewParent, testParent);
                if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                    throw new InvalidOperationException("Acceptance Lua did not return one result table.");
                try
                {
                    return ProjectXLuaAcceptanceResult.From(table);
                }
                finally
                {
                    table.Dispose();
                }
            }
            catch (Exception exception)
            {
                RecordFailure("RunReceiveTili", exception);
                throw;
            }
            finally
            {
                function.Dispose();
            }
        }

        public LuaCocosNode CreateContainer(string cocosTypeName, Transform host)
        {
            if (bridge == null)
                throw new InvalidOperationException("xLua environment is not initialized.");
            return bridge.CreateContainer(cocosTypeName, host);
        }

        public void ConfigureRoleBackpack(TextAsset profile, TextAsset inventorySeed,
            ProjectXMainCharacterItemDefinition[] itemDefinitions, ProjectXRoleAttributeRule[] attributeRules,
            int[] spriteItemIds, Sprite[] itemSprites, Sprite[] qualitySprites, string saveId = null)
        {
            if (luaEnv != null) throw new InvalidOperationException("Configure role/backpack before Lua initialization.");
            roleBackpackProfile = profile;
            roleBackpackInventorySeed = inventorySeed;
            roleBackpackItemDefinitions = itemDefinitions;
            roleBackpackAttributeRules = attributeRules;
            roleBackpackSpriteItemIds = spriteItemIds;
            roleBackpackItemSprites = itemSprites;
            roleBackpackQualitySprites = qualitySprites;
            roleBackpackSaveId = string.IsNullOrWhiteSpace(saveId)
                ? ProjectXStandaloneMainCharacterInventoryService.DefaultSaveId
                : saveId;
        }

        private string ResolveRoleBackpackSaveId()
        {
            const string prefix = "--projectx-role-save-id=";
            string commandLine = Environment.GetCommandLineArgs()
                .FirstOrDefault(value => value.StartsWith(prefix, StringComparison.Ordinal));
            return commandLine != null ? commandLine.Substring(prefix.Length) : roleBackpackSaveId;
        }

        public LuaCocosNode OpenOriginalRoleSubView(string module, Transform host)
        {
            if (luaEnv == null || roleBackpackBridge == null)
                throw new InvalidOperationException("Role/backpack Lua runtime is not configured.");
            if (Array.IndexOf(RoleBackpackModules, module) < 0 || module == "View.Role.RoleMainUI")
                throw new InvalidOperationException("Unsupported role subview module: " + module);
            object[] values = luaEnv.DoString("local view=require('" + module + "'):New(); return view",
                "@RoleBackpackOpen/" + module.Replace('.', '/'));
            if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                throw new InvalidOperationException("Original Lua role view was not created: " + module);
            LuaCocosNode layer = table.Get<LuaCocosNode>("m_pUILayer");
            if (layer?.GameObject == null)
            {
                table.Dispose();
                throw new InvalidOperationException("Original Lua role view has no Unity layer: " + module);
            }
            if (host != null && !layer.IsPrefabBound) AttachRoleLayer(layer.GameObject, host, false);
            liveRoleBackpackViews.Add(table);
            return layer;
        }

        /// <summary>
        /// 把原 Lua 使用的 CSB 路径绑定到当前正式 Prefab 实例。绑定仅存在于本次
        /// 窗口生命周期，不修改 Prefab 资产，也不会创建旧 CSB 的视觉副本。
        /// </summary>
        public void BindOriginalRolePrefab(GameObject characterPage, GameObject itemInfo, GameObject quantityInput)
        {
            if (bridge == null) throw new InvalidOperationException("xLua environment is not initialized.");
            bridge.BindExistingRolePrefab(characterPage, itemInfo, quantityInput);
        }

        public void UnbindOriginalRolePrefab()
        {
            bridge?.ClearExistingPrefabBindings();
        }

        public LuaCocosNode OpenOriginalRoleMain(int openTab, Transform host)
        {
            if (luaEnv == null || roleBackpackBridge == null)
                throw new InvalidOperationException("Role/backpack Lua runtime is not configured.");
            if (liveRoleMain != null) throw new InvalidOperationException("Original RoleMainUI is already open.");
            liveRoleHost = host;
            liveRoleModelController = host != null
                ? host.GetComponentInChildren<ProjectXRoleModelController>(true)
                : null;
            object[] values;
            try
            {
                values = luaEnv.DoString(
                    "local attr=require('View.Role.RoleAttrUI'); " +
                    "if ProjectXApplyRoleAttrCompatibility then ProjectXApplyRoleAttrCompatibility(attr) end; " +
                    "local bag=require('View.Role.RoleBagUI'); " +
                    "if ProjectXApplyRoleBagCompatibility then ProjectXApplyRoleBagCompatibility(bag) end; " +
                    "local view=require('View.Role.RoleMainUI'):New(" + Mathf.Clamp(openTab, 1, 5) + "); return view",
                    "@RoleBackpackOpen/View/Role/RoleMainUI");
            }
            catch
            {
                ReleaseLiveRoleModel();
                liveRoleHost = null;
                ReleaseLiveRoleCallbacks();
                throw;
            }
            if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
            {
                ReleaseLiveRoleModel();
                liveRoleHost = null;
                ReleaseLiveRoleCallbacks();
                throw new InvalidOperationException("Original Lua RoleMainUI was not created.");
            }
            LuaCocosNode layer = table.Get<LuaCocosNode>("m_pUILayer");
            if (layer?.GameObject == null)
            {
                table.Dispose();
                ReleaseLiveRoleModel();
                liveRoleHost = null;
                ReleaseLiveRoleCallbacks();
                throw new InvalidOperationException("Original Lua RoleMainUI has no Unity layer.");
            }
            if (host != null) AttachRoleLayer(layer.GameObject, host, true);
            liveRoleMain = table;
            liveRoleBackpackViews.Add(table);
            return layer;
        }

        public void SelectOriginalRoleTab(int tab)
        {
            if (liveRoleMain == null) throw new InvalidOperationException("Original RoleMainUI is not open.");
            LuaFunction function = liveRoleMain.Get<LuaFunction>("TabClicked");
            if (function == null) throw new InvalidOperationException("RoleMainUI.TabClicked is missing.");
            try { function.Call(liveRoleMain, Mathf.Clamp(tab, 1, 5)); }
            finally { function.Dispose(); }
        }

        public void InvokeOriginalRoleTabCallback(int tab)
        {
            if (liveRoleTabCallback == null)
            {
                SelectOriginalRoleTab(tab);
                return;
            }
            InvokeLiveRoleCallback(liveRoleTabCallback, tab);
        }

        public bool InvokeOriginalRoleCloseCallback()
        {
            if (liveRoleCloseCallback == null) return false;
            InvokeLiveRoleCallback(liveRoleCloseCallback);
            return true;
        }

        public void CloseOriginalRoleMain()
        {
            if (liveRoleMain == null)
            {
                ReleaseLiveRoleCallbacks();
                return;
            }
            CloseOriginalRoleOverlay();
            LuaTable table = liveRoleMain;
            liveRoleMain = null;
            liveRoleBackpackViews.Remove(table);
            LuaCocosNode layer = table.Get<LuaCocosNode>("m_pUILayer");
            if (layer != null && layer.IsAlive) layer.destroy();
            table.Dispose();
            ReleaseLiveRoleModel();
            liveRoleHost = null;
            ReleaseLiveRoleCallbacks();
        }

        private void ReleaseLiveRoleModel()
        {
            LuaCocosNode proxy = liveRoleModelProxy;
            liveRoleModelProxy = null;
            if (proxy != null && proxy.IsAlive) proxy.destroy();
            else liveRoleModelController?.DestroyModel();
            liveRoleModelController = null;
        }

        private LuaCocosNode CreateLiveRoleModelProxy(ProjectXLuaBridge owner, object[] arguments)
        {
            if (liveRoleHost == null || liveRoleModelController == null || compatibilityRuntime == null)
                throw new InvalidOperationException("Original Lua role-model host is unavailable.");
            if (liveRoleModelProxy != null && liveRoleModelProxy.IsAlive)
            {
                // 原 RoleMainUI 切页只隐藏旧子页；RoleAttrUI 与 RoleBagUI 会各自创建
                // ModelAniNode。Unity 窗口必须保持唯一展示模型，因此让新子页接管代理，
                // 同步销毁旧代理及其模型，再由本次原 Lua 参数重建唯一实例。
                LuaCocosNode previousProxy = liveRoleModelProxy;
                liveRoleModelProxy = null;
                previousProxy.destroy();
            }
            GameObject proxy = compatibilityRuntime.CreateTransientContainer("cc.Node", null);
            proxy.transform.SetParent(null, false);
            proxy.name = "__LuaRoleModelProxy";
            proxy.hideFlags = HideFlags.HideInHierarchy;
            liveRoleModelController.CreateFromLuaArguments(arguments);
            liveRoleModelProxy = LuaCocosNode.WrapRoleModelProxy(
                compatibilityRuntime, proxy, owner, liveRoleModelController);
            return liveRoleModelProxy;
        }

        private void DispatchRoleBackpackMessage(object messageObject)
        {
            if (!(messageObject is LuaTable message) || luaEnv == null || liveRoleHost == null) return;
            object msgIdValue = message.Get<object>("msgId");
            if (msgIdValue == null) return;
            int msgId = Convert.ToInt32(msgIdValue);
            object payload = message.Get<object>("value");
            if (msgId == 131)
            {
                if (!(payload is LuaTable arguments) ||
                    !string.Equals(arguments.Get<string>(1), "Role.GaiMingUI", StringComparison.Ordinal))
                    throw new InvalidOperationException("Unsupported original role overlay request.");
                OpenOriginalRoleOverlay("View.Role.GaiMingUI", arguments.Get<object>(2));
            }
            else if (msgId == 132)
            {
                string module = FirstLuaString(payload);
                if (string.Equals(module, "Role.RoleMainUI", StringComparison.Ordinal))
                    LiveRoleWindow()?.CloseFromLua();
                else
                    CloseOriginalRoleOverlay();
            }
            else if (msgId == 133) OpenOriginalRoleOverlay("View.Common.ItemInfoUI", payload);
            else if (msgId == 134) OpenOriginalRoleOverlay("View.Common.InputNumUI", payload);
            else if (msgId == 140) LiveRoleWindow()?.ApplyLuaTitle(payload as string);
            else if (msgId == 141)
            {
                ReplaceLiveRoleCallback(ref liveRoleCloseCallback, payload as LuaFunction);
                LiveRoleWindow()?.ConfigureLuaCloseCallback();
            }
            else if (msgId == 142) ConfigureLiveRoleTabs(payload as LuaTable);
            else if (msgId == 143 && payload != null)
                LiveRoleWindow()?.ApplyLuaSelectedTab(Convert.ToInt32(payload));
        }

        private ProjectXLuaRoleWindowController LiveRoleWindow() =>
            liveRoleHost != null ? liveRoleHost.GetComponent<ProjectXLuaRoleWindowController>() : null;

        private void ConfigureLiveRoleTabs(LuaTable values)
        {
            if (values == null) throw new InvalidOperationException("Original RoleMainUI tab payload is missing.");
            LuaTable titles = values.Get<LuaTable>(1);
            LuaFunction callback = values.Get<LuaFunction>(2);
            if (titles == null || callback == null)
            {
                titles?.Dispose();
                callback?.Dispose();
                throw new InvalidOperationException("Original RoleMainUI tab payload is invalid.");
            }
            try
            {
                int count = Math.Min(5, titles.Length);
                string[] names = new string[count];
                for (int i = 0; i < count; i++) names[i] = titles.Get<string>(i + 1);
                ReplaceLiveRoleCallback(ref liveRoleTabCallback, callback);
                callback = null;
                LiveRoleWindow()?.ConfigureLuaTabs(names);
            }
            finally
            {
                callback?.Dispose();
                titles.Dispose();
            }
        }

        private static string FirstLuaString(object payload)
        {
            if (payload is string value) return value;
            return payload is LuaTable values ? values.Get<string>(1) : null;
        }

        private static void ReplaceLiveRoleCallback(ref LuaFunction target, LuaFunction value)
        {
            target?.Dispose();
            target = value;
        }

        private void InvokeLiveRoleCallback(LuaFunction callback, params object[] arguments)
        {
            liveRoleCallbackDepth++;
            try { callback.Call(arguments); }
            finally
            {
                liveRoleCallbackDepth--;
                if (liveRoleCallbackDepth == 0 && releaseLiveRoleCallbacksPending)
                    ReleaseLiveRoleCallbacks();
            }
        }

        private void ReleaseLiveRoleCallbacks()
        {
            if (liveRoleCallbackDepth > 0)
            {
                releaseLiveRoleCallbacksPending = true;
                return;
            }
            releaseLiveRoleCallbacksPending = false;
            liveRoleCloseCallback?.Dispose();
            liveRoleCloseCallback = null;
            liveRoleTabCallback?.Dispose();
            liveRoleTabCallback = null;
        }

        private void OpenOriginalRoleOverlay(string module, object payload)
        {
            CloseOriginalRoleOverlay();
            object[] moduleValues = luaEnv.DoString("return require('" + module + "')",
                "@RoleBackpackOverlay/" + module.Replace('.', '/'));
            if (moduleValues == null || moduleValues.Length != 1 || !(moduleValues[0] is LuaTable moduleTable))
                throw new InvalidOperationException("Original Lua overlay module was not loaded: " + module);
            LuaFunction constructor = moduleTable.Get<LuaFunction>("New");
            if (constructor == null)
            {
                moduleTable.Dispose();
                throw new InvalidOperationException("Original Lua overlay constructor missing: " + module);
            }
            try
            {
                object[] values = constructor.Call(moduleTable, payload);
                if (values == null || values.Length != 1 || !(values[0] is LuaTable view))
                    throw new InvalidOperationException("Original Lua overlay was not created: " + module);
                LuaCocosNode layer = view.Get<LuaCocosNode>("m_pUILayer");
                if (layer?.GameObject == null)
                {
                    view.Dispose();
                    throw new InvalidOperationException("Original Lua overlay has no Unity layer: " + module);
                }
                AttachRoleLayer(layer.GameObject, liveRoleHost, true);
                liveRoleOverlay = view;
                liveRoleBackpackViews.Add(view);
            }
            finally
            {
                constructor.Dispose();
                moduleTable.Dispose();
            }
        }

        private void CloseOriginalRoleOverlay()
        {
            if (liveRoleOverlay == null) return;
            LuaTable view = liveRoleOverlay;
            liveRoleOverlay = null;
            liveRoleBackpackViews.Remove(view);
            LuaCocosNode layer = view.Get<LuaCocosNode>("m_pUILayer");
            GameObject overlayRoot = layer != null && layer.IsAlive ? layer.GameObject : null;
            bool transientRuntimeRoot = overlayRoot != null &&
                                        overlayRoot.name.EndsWith("__CocosRuntime", StringComparison.Ordinal);
            if (layer != null && layer.IsAlive) layer.destroy();
            // CSLoader运行实例也带Prefab绑定标记，LuaCocosNode.destroy会保护最终Prefab而
            // 不销毁它；NameLayer等真正的运行弹窗必须按运行根命名显式回收。
            if (transientRuntimeRoot && overlayRoot != null)
                compatibilityRuntime?.DestroyOriginalView(overlayRoot);
            view.Dispose();
        }

        private static void AttachRoleLayer(GameObject layer, Transform host, bool stretch)
        {
            layer.transform.SetParent(host, false);
            RectTransform rect = layer.GetComponent<RectTransform>();
            if (rect == null) return;
            if (stretch)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
            else
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = Vector2.zero;
                rect.anchoredPosition = Vector2.zero;
            }
        }

        /// <summary>
        /// 第一阶段只证明角色/背包原 Lua 文件由当前 xLua 环境真实执行。
        /// 这不是界面或业务通过证明；实例化仍需逐项补齐 Cocos、消息和数据适配层。
        /// </summary>
        public IReadOnlyList<string> RequireRoleBackpackModules()
        {
            if (luaEnv == null)
                throw new InvalidOperationException("xLua environment is not initialized.");

            List<string> loaded = new List<string>();
            try
            {
                for (int i = 0; i < RoleBackpackModules.Length; i++)
                {
                    string module = RoleBackpackModules[i];
                    object[] values = luaEnv.DoString(
                        "return require('" + module + "')",
                        "@RoleBackpackLoad/" + module.Replace('.', '/'));
                    if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                        throw new InvalidOperationException("Original Lua module did not return a table: " + module);
                    table.Dispose();
                    loaded.Add(module);
                }
                WriteLocalLog("LOAD_GATE", "Role/backpack original modules loaded: " + string.Join(",", loaded));
                return loaded;
            }
            catch (Exception exception)
            {
                RecordFailure("RequireRoleBackpackModules", exception);
                throw;
            }
        }

        public ProjectXLuaFrontendBatchResult RunFrontendBatch(
            LuaCocosNode firstPreviewParent,
            LuaCocosNode secondPreviewParent,
            LuaCocosNode thirdPreviewParent,
            LuaCocosNode testParent)
        {
            if (luaEnv == null)
                throw new InvalidOperationException("xLua environment is not initialized.");
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunFrontendBatchAcceptance");
            if (function == null)
                throw new InvalidOperationException("RunFrontendBatchAcceptance was not loaded.");
            try
            {
                object[] values = function.Call(firstPreviewParent, secondPreviewParent, thirdPreviewParent, testParent);
                if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                    throw new InvalidOperationException("Frontend batch Lua did not return one result table.");
                try
                {
                    return ProjectXLuaFrontendBatchResult.From(table);
                }
                finally
                {
                    table.Dispose();
                }
            }
            catch (Exception exception)
            {
                RecordFailure("RunFrontendBatch", exception);
                throw;
            }
            finally
            {
                function.Dispose();
            }
        }

        public ProjectXLuaNodeInitResult RunNodeInit(
            LuaCocosNode firstPreviewParent,
            LuaCocosNode testParent)
        {
            if (luaEnv == null)
                throw new InvalidOperationException("xLua environment is not initialized.");
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunNodeInitAcceptance");
            if (function == null)
                throw new InvalidOperationException("RunNodeInitAcceptance was not loaded.");
            try
            {
                object[] values = function.Call(firstPreviewParent, testParent);
                if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                    throw new InvalidOperationException("Node Init Lua did not return one result table.");
                try
                {
                    return ProjectXLuaNodeInitResult.From(table);
                }
                finally
                {
                    table.Dispose();
                }
            }
            catch (Exception exception)
            {
                RecordFailure("RunNodeInit", exception);
                throw;
            }
            finally
            {
                function.Dispose();
            }
        }

        public ProjectXLuaLiteralPropertyResult RunLiteralProperties(LuaCocosNode previewParent, LuaCocosNode testParent)
        {
            if (luaEnv == null)
                throw new InvalidOperationException("xLua environment is not initialized.");
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunLiteralPropertyAcceptance");
            if (function == null)
                throw new InvalidOperationException("RunLiteralPropertyAcceptance was not loaded.");
            try
            {
                object[] values = function.Call(previewParent, testParent);
                if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                    throw new InvalidOperationException("Literal property Lua did not return one result table.");
                try { return ProjectXLuaLiteralPropertyResult.From(table); }
                finally { table.Dispose(); }
            }
            catch (Exception exception)
            {
                RecordFailure("RunLiteralProperties", exception);
                throw;
            }
            finally { function.Dispose(); }
        }

        public ProjectXStandaloneProfileResult RunStandaloneProfile()
        {
            if (luaEnv == null) throw new InvalidOperationException("xLua environment is not initialized.");
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunStandaloneProfileAcceptance");
            if (function == null) throw new InvalidOperationException("Standalone profile acceptance Lua was not loaded.");
            try
            {
                object[] values = function.Call();
                if (values == null || values.Length != 1 || !(values[0] is LuaTable table))
                    throw new InvalidOperationException("Standalone profile Lua did not return one result table.");
                try { return ProjectXStandaloneProfileResult.From(table); }
                finally { table.Dispose(); }
            }
            catch (Exception exception)
            {
                RecordFailure("RunStandaloneProfile", exception);
                throw;
            }
            finally { function.Dispose(); }
        }

        public bool RunStandalonePlayerPhase(string phase, ProjectXStandalonePlayerAcceptanceBridge playerBridge)
        {
            if (luaEnv == null) throw new InvalidOperationException("xLua environment is not initialized.");
            if (playerBridge == null) throw new ArgumentNullException(nameof(playerBridge));
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunStandalonePlayerAcceptance");
            if (function == null) throw new InvalidOperationException("Standalone Player acceptance Lua was not loaded.");
            luaEnv.Global.Set("__standalonePlayer", playerBridge);
            try
            {
                object[] values = function.Call(phase);
                return values != null && values.Length == 1 && values[0] is bool passed && passed;
            }
            catch (Exception exception)
            {
                RecordFailure("RunStandalonePlayerPhase", exception);
                throw;
            }
            finally
            {
                luaEnv.Global.Set<string, ProjectXStandalonePlayerAcceptanceBridge>("__standalonePlayer", null);
                function.Dispose();
            }
        }

        public bool RunStandaloneAcceptanceBot(string moduleId, string phase, ProjectXStandaloneAcceptanceBotBridge botBridge)
        {
            if (luaEnv == null) throw new InvalidOperationException("xLua environment is not initialized.");
            if (botBridge == null) throw new ArgumentNullException(nameof(botBridge));
            LuaFunction function = luaEnv.Global.Get<LuaFunction>("RunStandaloneAcceptanceBot");
            if (function == null) throw new InvalidOperationException("Standalone Acceptance Bot Lua was not loaded.");
            luaEnv.Global.Set("__standaloneBot", botBridge);
            try
            {
                object[] values = function.Call(moduleId, phase);
                return values != null && values.Length == 1 && values[0] is bool passed && passed;
            }
            catch (Exception exception)
            {
                RecordFailure("RunStandaloneAcceptanceBot", exception);
                throw;
            }
            finally
            {
                luaEnv.Global.Set<string, ProjectXStandaloneAcceptanceBotBridge>("__standaloneBot", null);
                function.Dispose();
            }
        }

        private byte[] LoadAuditedModule(ref string moduleName)
        {
            if (!AuditedModules.Contains(moduleName))
            {
                WriteLocalLog("DENY", "Rejected non-allowlisted require: " + moduleName);
                return null;
            }
            string resourcePath = "ProjectXLua/" + moduleName.Replace('.', '/') + ".lua";
            TextAsset asset = Resources.Load<TextAsset>(resourcePath);
            WriteLocalLog(asset != null ? "LOAD" : "ERROR", moduleName + " -> " + resourcePath);
            return asset != null ? asset.bytes : null;
        }

        private void ExecuteResource(string resourcePath, string chunkName)
        {
            TextAsset asset = Resources.Load<TextAsset>(resourcePath);
            if (asset == null)
                throw new InvalidOperationException("Audited Lua resource missing: " + resourcePath);
            luaEnv.DoString(asset.bytes, chunkName);
        }

        private void Update()
        {
            luaEnv?.Tick();
        }

        private void OnDestroy()
        {
            DisposeEnvironment();
        }

        public void Shutdown()
        {
            DisposeEnvironment();
        }

        private void RecordFailure(string operation, Exception exception)
        {
            LastError = operation + ": " + exception;
            WriteLocalLog("ERROR", LastError);
        }

        private void WriteLocalLog(string level, string message)
        {
            if (string.IsNullOrEmpty(LocalLogPath))
                return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LocalLogPath));
                File.AppendAllText(
                    LocalLogPath,
                    DateTime.UtcNow.ToString("O") + " [" + level + "] " + message + Environment.NewLine,
                    new UTF8Encoding(false));
            }
            catch
            {
                // Logging must never make Lua teardown unsafe.
            }
        }

        private void DisposeEnvironment()
        {
            LuaEnv environment = luaEnv;
            if (environment == null)
                return;
            ReleaseLiveRoleCallbacks();
            luaEnv = null;
            try
            {
                for (int i = liveRoleBackpackViews.Count - 1; i >= 0; i--)
                {
                    LuaTable view = liveRoleBackpackViews[i];
                    LuaCocosNode layer = view?.Get<LuaCocosNode>("m_pUILayer");
                    if (layer != null && layer.IsAlive) layer.destroy();
                    view?.Dispose();
                }
                liveRoleBackpackViews.Clear();
                liveRoleMain = null;
                ReleaseLiveRoleModel();
                liveRoleHost = null;
                environment.Global.Set<string, ProjectXLuaBridge>("__unityBridge", null);
                environment.Global.Set<string, ProjectXStandaloneAcceptanceBridge>("__standaloneData", null);
                environment.Global.Set<string, ProjectXLuaRoleBackpackBridge>("__roleBackpackData", null);
                environment.Dispose();
                WriteLocalLog("INFO", "LuaEnv disposed safely.");
            }
            catch (Exception exception)
            {
                RecordFailure("Dispose", exception);
            }
            finally
            {
                standaloneBridge?.Dispose();
                standaloneBridge = null;
                roleBackpackBridge = null;
                compatibilityRuntime = null;
                bridge = null;
            }
        }
    }

    [Serializable]
    public sealed class ProjectXStandaloneProfileResult
    {
        public bool tableLoaded;
        public bool accountSourceProven;
        public bool entryUiSourceProven;
        public bool profileLoaded;
        public bool saveMutated;
        public bool reloadPersisted;
        public bool fixtureRestored;
        public int initialRevision;
        public int savedRevision;
        public int reloadedRevision;

        public bool Passed => tableLoaded && accountSourceProven && entryUiSourceProven && profileLoaded &&
                              saveMutated && reloadPersisted && fixtureRestored &&
                              savedRevision == initialRevision + 1 && reloadedRevision == savedRevision;

        public static ProjectXStandaloneProfileResult From(LuaTable table)
        {
            return new ProjectXStandaloneProfileResult
            {
                tableLoaded = table.Get<bool>("tableLoaded"),
                accountSourceProven = table.Get<bool>("accountSourceProven"),
                entryUiSourceProven = table.Get<bool>("entryUiSourceProven"),
                profileLoaded = table.Get<bool>("profileLoaded"),
                saveMutated = table.Get<bool>("saveMutated"),
                reloadPersisted = table.Get<bool>("reloadPersisted"),
                fixtureRestored = table.Get<bool>("fixtureRestored"),
                initialRevision = table.Get<int>("initialRevision"),
                savedRevision = table.Get<int>("savedRevision"),
                reloadedRevision = table.Get<int>("reloadedRevision"),
            };
        }
    }

    public sealed class ProjectXLuaBridge
    {
        private sealed class ExistingPrefabBinding
        {
            public GameObject root;
            public GameObject[] visibilityTargets;
            public Dictionary<string, string> pathAliases;
        }

        private readonly CocosUiCompatibilityRuntime compatibility;
        private readonly Action<object> messageDispatcher;
        private readonly Func<ProjectXLuaBridge, object[], LuaCocosNode> roleModelFactory;
        private readonly Dictionary<int, bool> touchEnabled = new Dictionary<int, bool>();
        private readonly Dictionary<int, bool> swallowTouches = new Dictionary<int, bool>();
        private readonly Dictionary<int, LuaCocosNode> clickOwners = new Dictionary<int, LuaCocosNode>();
        private readonly Dictionary<string, ExistingPrefabBinding> existingPrefabBindings =
            new Dictionary<string, ExistingPrefabBinding>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, GameObject> transientLogicalAdapters =
            new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private readonly HashSet<int> prefabAuthoredNodes = new HashSet<int>();

        public ProjectXLuaBridge(CocosUiCompatibilityRuntime compatibilityRuntime, Action<object> dispatchMessage = null,
            Func<ProjectXLuaBridge, object[], LuaCocosNode> createRoleModel = null)
        {
            compatibility = compatibilityRuntime ?? throw new ArgumentNullException(nameof(compatibilityRuntime));
            messageDispatcher = dispatchMessage;
            roleModelFactory = createRoleModel;
        }

        public int NodeLookupCount { get; private set; }
        public int VisibleSetCount { get; private set; }
        public int TouchEnabledSetCount { get; private set; }
        public int SwallowTouchesSetCount { get; private set; }
        public int InteractiveMarkCount { get; private set; }
        public int MessageDispatchCount { get; private set; }

        internal void RecordNodeLookup()
        {
            NodeLookupCount++;
        }

        internal void RecordVisibleSet() => VisibleSetCount++;

        internal void SetTouchEnabled(GameObject target, bool enabled)
        {
            if (target == null) return;
            touchEnabled[target.GetInstanceID()] = enabled;
            TouchEnabledSetCount++;
            foreach (Graphic graphic in target.GetComponents<Graphic>()) graphic.raycastTarget = enabled;
            foreach (Selectable selectable in target.GetComponents<Selectable>()) selectable.interactable = enabled;
        }

        internal bool GetTouchEnabled(GameObject target) => target != null &&
            touchEnabled.TryGetValue(target.GetInstanceID(), out bool enabled) && enabled;

        internal void SetSwallowTouches(GameObject target, bool enabled)
        {
            if (target == null) return;
            swallowTouches[target.GetInstanceID()] = enabled;
            SwallowTouchesSetCount++;
        }

        internal bool GetSwallowTouches(GameObject target) => target != null &&
            swallowTouches.TryGetValue(target.GetInstanceID(), out bool enabled) && enabled;

        public void RecordInteractiveMark(object ignored) => InteractiveMarkCount++;
        public void RecordMessageDispatch(object message)
        {
            MessageDispatchCount++;
            messageDispatcher?.Invoke(message);
        }

        internal void TrackClickOwner(LuaCocosNode owner)
        {
            if (owner?.GameObject != null) clickOwners[owner.GameObject.GetInstanceID()] = owner;
        }

        internal void ReleaseCallbacksInHierarchy(GameObject root)
        {
            if (root == null) return;
            Transform[] descendants = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < descendants.Length; i++)
            {
                int id = descendants[i].gameObject.GetInstanceID();
                if (!clickOwners.TryGetValue(id, out LuaCocosNode owner)) continue;
                owner.releaseLuaCallbacks();
                clickOwners.Remove(id);
            }
        }

        /// <summary>
        /// 清理由原 Lua 在复用型最终 Prefab 下创建的瞬态子树。
        /// Cocos 的 ItemInfoLayer 每次打开都会新建并在关闭时销毁；Unity 为保留最终视觉 Prefab
        /// 会复用同一根节点，因此关闭时必须主动移除 __LuaListContent、ccui.Text、按钮 clone 等
        /// 非来源节点。先脱离并隐藏再延迟销毁，保证同一帧关闭后重开也看不到上一轮内容。
        /// </summary>
        internal int ReleaseTransientChildrenInHierarchy(GameObject root)
        {
            if (root == null) return 0;
            Transform[] descendants = root.GetComponentsInChildren<Transform>(true);
            var transientRoots = new List<GameObject>();
            for (int i = 0; i < descendants.Length; i++)
            {
                Transform current = descendants[i];
                if (current == null || current.gameObject == root ||
                    prefabAuthoredNodes.Contains(current.gameObject.GetInstanceID()))
                    continue;
                Transform parent = current.parent;
                if (parent != null && !prefabAuthoredNodes.Contains(parent.gameObject.GetInstanceID()))
                    continue;
                transientRoots.Add(current.gameObject);
            }

            for (int i = 0; i < transientRoots.Count; i++)
            {
                GameObject transientRoot = transientRoots[i];
                if (transientRoot == null) continue;
                foreach (Transform node in transientRoot.GetComponentsInChildren<Transform>(true))
                {
                    int id = node.gameObject.GetInstanceID();
                    touchEnabled.Remove(id);
                    swallowTouches.Remove(id);
                    clickOwners.Remove(id);
                }
                transientRoot.SetActive(false);
                transientRoot.transform.SetParent(null, false);
                UnityEngine.Object.Destroy(transientRoot);
            }
            return transientRoots.Count;
        }

        /// <summary>
        /// 原 CSB 名只作为 Lua 逻辑键；视觉与层级始终取当前 RoleCharacterPage。
        /// 节点名称是当前 Prefab 的显式适配表，缺少节点时立即失败，禁止回退旧 CSB。
        /// </summary>
        public void BindExistingRolePrefab(GameObject page, GameObject itemInfo, GameObject quantityInput)
        {
            ClearExistingPrefabBindings();
            if (page == null) throw new ArgumentNullException(nameof(page));

            GameObject roleEquip = RequiredCurrentNode(page, "RoleEquip");
            GameObject roleAttribute = RequiredCurrentNode(page, "RoleAttribute");
            GameObject roleBag = RequiredCurrentNode(page, "RoleBag");
            GameObject synthesis = RequiredCurrentNode(page, "Synthesis");
            GameObject roleResolve = RequiredCurrentNode(page, "RoleResolve");
            GameObject petEquipResolve = RequiredCurrentNode(page, "PetEquipResolve");

            RegisterExisting("csd/RoleLayer.csb", page, roleEquip, roleAttribute);
            RegisterExisting("csd/BagLayer.csb", page, roleEquip, roleBag);
            // 原 PropSynthesis.csb 同时包含 RoleBag 与 Synthesis；当前 Prefab
            // 将二者提升为共享兄弟节点，因此两个作用域都必须对该 Lua 可见。
            RegisterExisting("csd/PropSynthesis.csb", page, roleBag, synthesis);
            Dictionary<string, string> resolveAliases = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Layer/Panel/RoleBag", "Layer/Panel_12/RoleBag" },
            };
            RegisterExisting("csd/FenjieLayer.csb", page, new[] { roleBag, roleResolve }, resolveAliases);
            RegisterExisting("csd/Fenjie2Layer.csb", page, new[] { roleBag, petEquipResolve }, resolveAliases);
            if (itemInfo != null) RegisterExisting("csd/ItemInfoLayer.csb", itemInfo, itemInfo);
            if (quantityInput != null) RegisterExisting("csd/EnterNumLayer.csb", quantityInput, quantityInput);

            // 窗口打开后由首个 Lua 子页决定显隐，避免保留上次关闭时的页签状态。
            roleEquip.SetActive(false);
            roleAttribute.SetActive(false);
            roleBag.SetActive(false);
            synthesis.SetActive(false);
            roleResolve.SetActive(false);
            petEquipResolve.SetActive(false);
        }

        public void ClearExistingPrefabBindings()
        {
            foreach (GameObject adapter in transientLogicalAdapters.Values.Distinct())
                compatibility.DestroyTransientContainer(adapter);
            transientLogicalAdapters.Clear();
            existingPrefabBindings.Clear();
            prefabAuthoredNodes.Clear();
        }

        internal bool IsPrefabAuthoredNode(GameObject target) =>
            target != null && prefabAuthoredNodes.Contains(target.GetInstanceID());

        internal bool TryResolveExistingChild(GameObject current, string logicalParentPath, string childName,
            GameObject[] lookupScopes, Dictionary<string, string> pathAliases,
            out GameObject target, out string virtualPath, out bool transientAdapter)
        {
            target = null;
            virtualPath = null;
            transientAdapter = false;
            if (current == null || string.IsNullOrEmpty(childName)) return false;
            CocosUiBinding binding = current.GetComponentInParent<CocosUiBinding>(true);
            if (binding == null) return false;
            CocosNodeMetadata metadata = current.GetComponent<CocosNodeMetadata>();
            string parentPath = !string.IsNullOrEmpty(logicalParentPath)
                ? logicalParentPath
                : metadata != null ? metadata.path : null;
            if (string.IsNullOrEmpty(parentPath)) return false;
            string expected = parentPath + "/" + childName;
            string resolvedExpected = ApplyPathAlias(expected, pathAliases);

            CocosNodeMetadata[] all = binding.GetComponentsInChildren<CocosNodeMetadata>(true);
            CocosNodeMetadata[] exact = all.Where(value => string.Equals(value.path, resolvedExpected, StringComparison.Ordinal)).ToArray();
            if (exact.Length > 1 && lookupScopes != null)
                exact = exact.Where(value => lookupScopes.Any(scope => scope != null &&
                    (value.transform == scope.transform || value.transform.IsChildOf(scope.transform)))).ToArray();
            if (exact.Length == 1)
            {
                target = exact[0].gameObject;
                return true;
            }

            if (resolvedExpected.EndsWith("/RoleBag/BagCheck/BagCheck/Row", StringComparison.Ordinal) &&
                TryCreateRoleBagRowAdapter(binding.gameObject, resolvedExpected, lookupScopes, out target))
            {
                transientAdapter = true;
                return true;
            }

            // 当前最终 Prefab 已删除旧版宠物装备分解的套装/部位下拉框。
            // 原 Lua 仍以这些节点保存筛选状态和回调，因此只创建脱离 Canvas 的
            // 纯逻辑适配树；同一路径全窗口生命周期只创建一次，绝不挂到 BagViewport。
            if (TryCreatePetEquipResolveFilterAdapter(binding.gameObject, resolvedExpected, out target))
            {
                transientAdapter = true;
                return true;
            }

            // 当前 RoleCharacterPage 已主动删掉旧分解页的品质筛选条。原 Lua
            // 仍会缓存这四个 CheckBox；提供不可见、纯运行期逻辑节点即可保持
            // 选择状态与回调契约，不能把旧 Screen 视觉重新塞回最终 Prefab。
            if (resolvedExpected.EndsWith("/RoleBag/Screen", StringComparison.Ordinal))
            {
                string key = binding.gameObject.GetInstanceID() + ":" + resolvedExpected;
                if (!transientLogicalAdapters.TryGetValue(key, out target) || target == null)
                {
                    target = CreateLogicalNode("ccui.Layout", "__LuaResolveScreenAdapter", null);
                    for (int index = 1; index <= 6; index++)
                        CreateLogicalNode("ccui.CheckBox", "CheckBox_" + index, target.transform);
                    transientLogicalAdapters[key] = target;
                }
                transientAdapter = true;
                return true;
            }

            // 用户调整 Prefab 时可以删除纯容器节点。只要后代仍保留原 Cocos
            // metadata 路径，就返回一个不新增 GameObject 的虚拟逻辑节点。
            CocosNodeMetadata[] descendants = all.Where(value => value.path != null &&
                value.path.StartsWith(resolvedExpected + "/", StringComparison.Ordinal)).ToArray();
            if (descendants.Length > 0 && lookupScopes != null)
                descendants = descendants.Where(value => lookupScopes.Any(scope => scope != null &&
                    (value.transform == scope.transform || value.transform.IsChildOf(scope.transform)))).ToArray();
            if (descendants.Length == 0) return false;
            virtualPath = expected;
            target = current;
            return true;
        }

        private bool TryCreatePetEquipResolveFilterAdapter(GameObject bindingRoot, string resolvedExpected,
            out GameObject target)
        {
            target = null;
            string leaf = resolvedExpected.Substring(resolvedExpected.LastIndexOf('/') + 1);
            if (leaf != "SuitBtn" && leaf != "ChooseSuit" && leaf != "PositionBtn") return false;

            string key = bindingRoot.GetInstanceID() + ":" + resolvedExpected;
            if (transientLogicalAdapters.TryGetValue(key, out target) && target != null) return true;

            if (leaf == "ChooseSuit")
            {
                target = CreateLogicalNode("ccui.Button", "ChooseSuit", null);
                CreateLogicalNode("ccui.Text", "BtnName", target.transform, true);
            }
            else
            {
                target = CreateLogicalNode("ccui.Button", leaf, null);
                CreateLogicalNode("ccui.ImageView", "ChooseBg", target.transform);
                CreateLogicalNode("ccui.Text", "BtnName", target.transform, true);
                CreateLogicalNode("ccui.ImageView", "OpenImage", target.transform);
                CreateLogicalNode("ccui.ImageView", "CloseImage", target.transform);
                CreateLogicalNode("ccui.Button", "CloseBtn", target.transform);
                if (leaf == "SuitBtn")
                {
                    CreateLogicalNode("ccui.ListView", "List", target.transform);
                }
                else
                {
                    GameObject positions = CreateLogicalNode("ccui.Layout", "EquipPosition", target.transform);
                    for (int index = 1; index <= 6; index++)
                    {
                        GameObject position = CreateLogicalNode("ccui.Button", "ChoosePosition_" + index,
                            positions.transform);
                        CreateLogicalNode("ccui.ImageView", "ChooseBg", position.transform);
                    }
                }
            }
            transientLogicalAdapters[key] = target;
            return true;
        }

        private GameObject CreateLogicalNode(string cocosType, string runtimeName, Transform parent,
            bool addText = false)
        {
            GameObject node = compatibility.CreateTransientContainer(cocosType, parent);
            // CreateTransientContainer(null) 会采用默认显示宿主；逻辑根必须立即脱离 Canvas。
            if (parent == null)
            {
                node.transform.SetParent(null, false);
                node.hideFlags = HideFlags.HideInHierarchy;
            }
            node.name = runtimeName;
            CocosLuaRuntimeNodeState state = node.GetComponent<CocosLuaRuntimeNodeState>() ??
                                             node.AddComponent<CocosLuaRuntimeNodeState>();
            state.runtimeName = runtimeName;
            if (addText)
            {
                Text text = node.AddComponent<Text>();
                text.raycastTarget = false;
            }
            return node;
        }

        internal bool TryResolveExistingParent(GameObject current, string currentLogicalPath,
            GameObject[] lookupScopes, Dictionary<string, string> pathAliases,
            out GameObject target, out string virtualPath)
        {
            target = null;
            virtualPath = null;
            CocosNodeMetadata metadata = current != null ? current.GetComponent<CocosNodeMetadata>() : null;
            string currentPath = !string.IsNullOrEmpty(currentLogicalPath)
                ? currentLogicalPath
                : metadata != null ? metadata.path : null;
            if (string.IsNullOrEmpty(currentPath)) return false;
            int slash = currentPath.LastIndexOf('/');
            if (slash <= 0) return false;
            string expected = currentPath.Substring(0, slash);
            string resolvedExpected = ApplyPathAlias(expected, pathAliases);
            CocosUiBinding binding = current.GetComponentInParent<CocosUiBinding>(true);
            if (binding == null) return false;
            CocosNodeMetadata[] all = binding.GetComponentsInChildren<CocosNodeMetadata>(true);
            CocosNodeMetadata[] exact = all.Where(value => string.Equals(value.path, resolvedExpected, StringComparison.Ordinal)).ToArray();
            if (exact.Length > 1 && lookupScopes != null)
                exact = exact.Where(value => lookupScopes.Any(scope => scope != null &&
                    (value.transform == scope.transform || value.transform.IsChildOf(scope.transform)))).ToArray();
            if (exact.Length == 1)
            {
                target = exact[0].gameObject;
                return true;
            }
            if (!all.Any(value => value.path != null && value.path.StartsWith(resolvedExpected + "/", StringComparison.Ordinal)))
                return false;
            target = current;
            virtualPath = expected;
            return true;
        }

        private static string ApplyPathAlias(string path, Dictionary<string, string> aliases)
        {
            if (aliases == null || string.IsNullOrEmpty(path)) return path;
            foreach (KeyValuePair<string, string> alias in aliases.OrderByDescending(value => value.Key.Length))
                if (string.Equals(path, alias.Key, StringComparison.Ordinal) ||
                    path.StartsWith(alias.Key + "/", StringComparison.Ordinal))
                    return alias.Value + path.Substring(alias.Key.Length);
            return path;
        }

        private bool TryCreateRoleBagRowAdapter(GameObject bindingRoot, string rowPath,
            GameObject[] lookupScopes, out GameObject row)
        {
            row = null;
            string key = bindingRoot.GetInstanceID() + ":" + rowPath;
            if (transientLogicalAdapters.TryGetValue(key, out row) && row != null) return true;
            CocosNodeMetadata source = bindingRoot.GetComponentsInChildren<CocosNodeMetadata>(true)
                .FirstOrDefault(value => string.Equals(value.path, rowPath + "/BagIcon1", StringComparison.Ordinal) &&
                    (lookupScopes == null || lookupScopes.Any(scope => scope != null &&
                        (value.transform == scope.transform || value.transform.IsChildOf(scope.transform)))));
            if (source == null) return false;

            row = compatibility.CreateTransientContainer("ccui.Layout", null);
            row.transform.SetParent(null, false);
            row.name = "__LuaLogicalRoleBagRow";
            row.hideFlags = HideFlags.HideInHierarchy;
            CocosNodeMetadata rowMetadata = row.AddComponent<CocosNodeMetadata>();
            rowMetadata.path = rowPath;
            rowMetadata.className = "PanelObjectData";
            RectTransform rowRect = row.GetComponent<RectTransform>();
            rowRect.sizeDelta = new Vector2(420f, 80f);
            GridLayoutGroup layout = row.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(80f, 80f);
            layout.spacing = new Vector2(5f, 0f);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 5;

            for (int index = 1; index <= 5; index++)
            {
                GameObject icon = compatibility.CloneOriginalTemplate(source.gameObject);
                if (icon == null) continue;
                icon.name = "BagIcon" + index;
                icon.transform.SetParent(row.transform, false);
                foreach (CocosNodeMetadata metadata in icon.GetComponentsInChildren<CocosNodeMetadata>(true))
                    if (!string.IsNullOrEmpty(metadata.path))
                        metadata.path = metadata.path.Replace(rowPath + "/BagIcon1", rowPath + "/BagIcon" + index);
            }
            bool complete = row.transform.childCount == 5;
            if (complete) transientLogicalAdapters[key] = row;
            return complete;
        }

        private void RegisterExisting(string csbPath, GameObject root, params GameObject[] visibilityTargets)
        {
            RegisterExisting(csbPath, root, visibilityTargets, null);
        }

        private void RegisterExisting(string csbPath, GameObject root, GameObject[] visibilityTargets,
            Dictionary<string, string> pathAliases)
        {
            existingPrefabBindings[NormalizeCsb(csbPath)] = new ExistingPrefabBinding
            {
                root = root,
                visibilityTargets = visibilityTargets ?? Array.Empty<GameObject>(),
                pathAliases = pathAliases,
            };
            foreach (Transform node in root.GetComponentsInChildren<Transform>(true))
                prefabAuthoredNodes.Add(node.gameObject.GetInstanceID());
        }

        private static GameObject RequiredCurrentNode(GameObject root, string currentName)
        {
            Transform[] matches = root.GetComponentsInChildren<Transform>(true)
                .Where(value => string.Equals(value.name, currentName, StringComparison.Ordinal)).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException("Current RoleCharacterPage node must be unique: " + currentName);
            return matches[0].gameObject;
        }

        private static string NormalizeCsb(string value) =>
            (value ?? string.Empty).Replace('\\', '/').Trim().ToLowerInvariant();

        public LuaCocosNode LoadCsb(string csbPath)
        {
            if (existingPrefabBindings.TryGetValue(NormalizeCsb(csbPath), out ExistingPrefabBinding binding))
            {
                for (int i = 0; i < binding.visibilityTargets.Length; i++)
                    if (binding.visibilityTargets[i] != null) binding.visibilityTargets[i].SetActive(true);
                return LuaCocosNode.WrapPrefab(compatibility, binding.root, this, binding.visibilityTargets,
                    binding.pathAliases);
            }
            return LuaCocosNode.Wrap(compatibility, compatibility.LoadByCsbPath(csbPath), this);
        }

        public LuaCocosNode CreateContainer(string cocosTypeName, Transform host)
        {
            return LuaCocosNode.Wrap(compatibility, compatibility.CreateTransientContainer(cocosTypeName, host), this);
        }

        public LuaCocosNode CreateNode()
        {
            return CreateContainer("cc.Node", null);
        }

        /// <summary>
        /// 原 RoleAttrUI.ShowRoleModel 调用 ModelAniNode:create 时建立的表现桥。
        /// Lua 决定创建/刷新/销毁时机；C#只读取当前地图主角数据并播放既有ANI资源。
        /// </summary>
        public LuaCocosNode CreateRoleModelProxy(params object[] ignored)
        {
            return roleModelFactory != null
                ? roleModelFactory(this, ignored)
                : throw new InvalidOperationException("Original Lua role-model factory is unavailable.");
        }

        public LuaCocosNode CreateTableView()
        {
            GameObject[] roots = existingPrefabBindings.Values.Select(value => value.root)
                .Where(value => value != null).Distinct().ToArray();
            Transform[] hosts = roots.SelectMany(value => value.GetComponentsInChildren<Transform>(true))
                .Where(value => string.Equals(value.name, "MainCharacterBagRows_Runtime", StringComparison.Ordinal))
                .GroupBy(value => value.GetInstanceID()).Select(value => value.First()).ToArray();
            if (hosts.Length != 1 || hosts[0].parent == null)
                throw new InvalidOperationException("Current RoleCharacterPage table host must be unique.");
            hosts[0].gameObject.SetActive(true);
            return LuaCocosNode.WrapTableView(compatibility, hosts[0].parent.gameObject,
                hosts[0] as RectTransform, this);
        }

        public LuaCocosNode CreateText(object value)
        {
            LuaCocosNode node = CreateContainer("ccui.Text", null);
            if (node?.GameObject == null) return node;
            Text text = node.GameObject.AddComponent<Text>();
            text.text = value?.ToString() ?? string.Empty;
            text.font = UnityEngine.Object.FindObjectsOfType<Text>(true).FirstOrDefault(item => item.font != null)?.font;
            text.fontSize = 22;
            text.color = Color.white;
            text.raycastTarget = false;
            RectTransform rect = node.GameObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(Mathf.Max(40f, text.preferredWidth), Mathf.Max(28f, text.preferredHeight));
            return node;
        }

        public LuaCocosNode CreateImage()
        {
            LuaCocosNode node = CreateContainer("ccui.ImageView", null);
            if (node?.GameObject != null) node.GameObject.AddComponent<Image>();
            return node;
        }
    }

    public sealed class LuaCocosNode
    {
        private readonly CocosUiCompatibilityRuntime compatibility;
        private readonly ProjectXLuaBridge bridge;
        private readonly List<LuaFunction> retainedCallbacks = new List<LuaFunction>();
        private readonly Dictionary<int, LuaFunction> tableViewCallbacks = new Dictionary<int, LuaFunction>();
        private GameObject tableContent;
        private readonly RectTransform tableContentHost;
        private LuaFunction exitHandler;
        private LuaFunction clickHandler;
        private string clickKey;
        private Button unityButton;
        private UnityAction unityClickAction;
        private LuaFunction touchHandler;
        private string touchKey;
        private Button unityTouchButton;
        private UnityAction unityTouchAction;
        private bool destroying;
        private RectTransform listContent;
        private readonly bool prefabBound;
        private readonly GameObject[] visibilityTargets;
        private readonly string logicalPath;
        private readonly GameObject[] lookupScopes;
        private readonly Dictionary<string, string> pathAliases;
        private readonly ProjectXRoleModelController roleModelController;

        private LuaCocosNode(CocosUiCompatibilityRuntime sourceCompatibility, GameObject sourceObject,
            ProjectXLuaBridge sourceBridge, bool sourcePrefabBound = false, GameObject[] sourceVisibilityTargets = null,
            string sourceLogicalPath = null, GameObject[] sourceLookupScopes = null,
            Dictionary<string, string> sourcePathAliases = null, RectTransform sourceTableContentHost = null,
            ProjectXRoleModelController sourceRoleModelController = null)
        {
            compatibility = sourceCompatibility;
            GameObject = sourceObject;
            bridge = sourceBridge;
            prefabBound = sourcePrefabBound;
            visibilityTargets = sourceVisibilityTargets;
            logicalPath = sourceLogicalPath;
            lookupScopes = sourceLookupScopes;
            pathAliases = sourcePathAliases;
            tableContentHost = sourceTableContentHost;
            roleModelController = sourceRoleModelController;
        }

        public GameObject GameObject { get; private set; }
        public bool IsAlive => GameObject != null;
        public bool IsPrefabBound => prefabBound;
        public int userObject
        {
            get => GameObject != null ? State().userObject : 0;
            set { if (GameObject != null) State().userObject = value; }
        }

        public static LuaCocosNode Wrap(CocosUiCompatibilityRuntime compatibility, GameObject gameObject, ProjectXLuaBridge bridge)
        {
            return gameObject != null ? new LuaCocosNode(compatibility, gameObject, bridge,
                bridge != null && bridge.IsPrefabAuthoredNode(gameObject)) : null;
        }

        internal static LuaCocosNode WrapPrefab(CocosUiCompatibilityRuntime compatibility, GameObject gameObject,
            ProjectXLuaBridge bridge, GameObject[] visibilityTargets, Dictionary<string, string> pathAliases)
        {
            return gameObject != null
                ? new LuaCocosNode(compatibility, gameObject, bridge, true, visibilityTargets,
                    null, visibilityTargets, pathAliases)
                : null;
        }

        internal static LuaCocosNode WrapTableView(CocosUiCompatibilityRuntime compatibility, GameObject viewport,
            RectTransform contentHost, ProjectXLuaBridge bridge)
        {
            return viewport != null && contentHost != null
                ? new LuaCocosNode(compatibility, viewport, bridge, true, null, null, null, null, contentHost)
                : null;
        }

        internal static LuaCocosNode WrapRoleModelProxy(CocosUiCompatibilityRuntime compatibility,
            GameObject gameObject, ProjectXLuaBridge bridge, ProjectXRoleModelController modelController)
        {
            return gameObject != null && modelController != null
                ? new LuaCocosNode(compatibility, gameObject, bridge, false, null, null, null, null, null,
                    modelController)
                : null;
        }

        private static LuaCocosNode WrapExistingChild(CocosUiCompatibilityRuntime compatibility,
            GameObject gameObject, ProjectXLuaBridge bridge, string logicalPath, GameObject[] lookupScopes,
            Dictionary<string, string> pathAliases)
        {
            return gameObject != null
                ? new LuaCocosNode(compatibility, gameObject, bridge, true, null, logicalPath, lookupScopes, pathAliases)
                : null;
        }

        public LuaCocosNode getChildByName(string childName)
        {
            bridge?.RecordNodeLookup();
            if (prefabBound && bridge != null &&
                bridge.TryResolveExistingChild(GameObject, logicalPath, childName, lookupScopes,
                    pathAliases, out GameObject mapped, out string mappedVirtualPath, out bool transientAdapter))
                return transientAdapter
                    ? Wrap(compatibility, mapped, bridge)
                    : WrapExistingChild(compatibility, mapped, bridge, mappedVirtualPath, lookupScopes, pathAliases);
            GameObject original = compatibility.FindOriginalChildByName(GameObject, childName);
            if (original != null)
                return Wrap(compatibility, original, bridge);
            if (GameObject == null)
                return null;
            // 仅允许 Lua 运行期通过 setName 标记的动态子节点按名称回查；不把
            // 已调整过的 Unity Transform 名称混入原 Cocos 路径解析。
            for (int i = 0; i < GameObject.transform.childCount; i++)
            {
                Transform child = GameObject.transform.GetChild(i);
                CocosLuaRuntimeNodeState state = child.GetComponent<CocosLuaRuntimeNodeState>();
                if (state != null && string.Equals(state.runtimeName, childName, StringComparison.Ordinal))
                    return Wrap(compatibility, child.gameObject, bridge);
            }
            return null;
        }

        public LuaCocosNode clone()
        {
            return Wrap(compatibility, compatibility.CloneOriginalTemplate(GameObject), bridge);
        }

        public bool addChild(LuaCocosNode child)
        {
            if (child != null && child.IsPrefabBound) return true;
            bool added = child != null && compatibility.AddOriginalChild(GameObject, child.GameObject);
            if (added && !string.IsNullOrEmpty(logicalPath))
            {
                RectTransform rect = child.GameObject.GetComponent<RectTransform>();
                if (rect != null)
                {
                    // 被删除的逻辑父容器映射到当前 Viewport 后，子节点必须使用
                    // Viewport 左下角坐标系，不能保留 cc.Node 默认的中心锚点。
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.zero;
                    rect.anchoredPosition = Vector2.zero;
                }
            }
            if (added) child.FitRoleBagItemLayerToParent(child.GameObject.name);
            return added;
        }

        public void setContentSize(object value)
        {
            if (prefabBound) return;
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            if (rect == null || !TryVector(value, out Vector2 size)) return;
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
        }

        public LuaCocosSize getContentSize()
        {
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            Vector2 size = rect != null ? rect.rect.size : Vector2.zero;
            return new LuaCocosSize(size.x, size.y);
        }

        /// <summary>
        /// Cocos Label改字后contentSize会随内容更新；Unity导入节点若继续开启Best Fit，
        /// 相同fontSize会因旧Rect宽度不同而实际渲染成多种字号。这里关闭自动缩字并把
        /// Rect扩到当前文字的首选宽度，返回值供同一行数值节点定位。
        /// </summary>
        public float fitRuntimeTextToPreferredWidth()
        {
            Text text = GameObject != null ? GameObject.GetComponent<Text>() : null;
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            if (text == null || rect == null) return 0f;
            text.resizeTextForBestFit = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.SetLayoutDirty();
            float width = Mathf.Ceil(text.preferredWidth);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Ceil(text.preferredHeight));
            text.SetAllDirty();
            return width;
        }

        /// <summary>
        /// 原 Lua 在动态属性名写入后会移动同一行的数值。此显式接口只用于运行时文字排版，
        /// 不解除普通 setPositionX 对最终 Prefab 布局的保护。
        /// </summary>
        public void setRuntimeTextPositionX(float value)
        {
            Text text = GameObject != null ? GameObject.GetComponent<Text>() : null;
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            if (text == null || rect == null) return;
            Vector2 position = rect.anchoredPosition;
            position.x = value;
            rect.anchoredPosition = position;
        }

        /// <summary>角色属性兼容层显式校正动态文字行位置，不放开普通Prefab节点移动。</summary>
        public void offsetRuntimeLayoutPositionY(float delta)
        {
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            if (rect == null) return;
            Vector2 position = rect.anchoredPosition;
            position.y += delta;
            rect.anchoredPosition = position;
        }

        /// <summary>把字体、字号、字形、颜色与对齐方式统一为指定文字节点。</summary>
        public void copyRuntimeTextStyleFrom(LuaCocosNode source)
        {
            Text targetText = GameObject != null ? GameObject.GetComponent<Text>() : null;
            Text sourceText = source?.GameObject != null ? source.GameObject.GetComponent<Text>() : null;
            if (targetText == null || sourceText == null) return;
            targetText.font = sourceText.font;
            targetText.fontSize = sourceText.fontSize;
            targetText.fontStyle = sourceText.fontStyle;
            targetText.color = sourceText.color;
            targetText.alignment = sourceText.alignment;
            targetText.lineSpacing = sourceText.lineSpacing;
            targetText.resizeTextForBestFit = false;
        }

        /// <summary>
        /// 角色页竖排姓名兼容：按 Unicode 文本元素拆分，保证中文、拉丁字母及组合字符均一行一个。
        /// 原 Lua 仍决定姓名内容与刷新时机，C# 只适配最终 Prefab 的竖排文字容器。
        /// </summary>
        public void setRuntimeVerticalText(string value)
        {
            Text text = GameObject != null ? GameObject.GetComponent<Text>() : null;
            if (text == null) return;
            string source = value ?? string.Empty;
            int[] starts = StringInfo.ParseCombiningCharacters(source);
            StringBuilder vertical = new StringBuilder(source.Length + Math.Max(0, starts.Length - 1));
            for (int i = 0; i < starts.Length; i++)
            {
                if (i > 0) vertical.Append('\n');
                int end = i + 1 < starts.Length ? starts[i + 1] : source.Length;
                vertical.Append(source, starts[i], end - starts[i]);
            }
            text.text = vertical.ToString();
            text.resizeTextForBestFit = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.alignment = TextAnchor.MiddleCenter;
            text.SetAllDirty();
        }

        /// <summary>
        /// 对已审计的最终 Prefab 节点显式应用运行时显隐。普通 setVisible 仍保留布局保护；
        /// 此接口只由角色页兼容层用于属性页签与无业务归属的遗留装备占位。
        /// </summary>
        public void setRuntimeVisible(bool visible)
        {
            if (GameObject == null) return;
            GameObject.SetActive(visible);
        }

        public void setName(string value)
        {
            if (GameObject == null) return;
            if (prefabBound) return;
            CocosLuaRuntimeNodeState state = State();
            state.runtimeName = value ?? string.Empty;
            GameObject.name = state.runtimeName;
            FitRoleBagItemLayerToParent(state.runtimeName);
        }

        /// <summary>
        /// 原 ItemIconLayer.csb 根节点为 88x88，而最终角色背包格由 BagIcon 模板定义为 80x80。
        /// 该动态层完成命名后贴合父格四边，使运行时道具显示尺寸只受 BagIcon 控制；
        /// 不影响其他界面复用 ItemIconLayer.csb 时保留的原始 Cocos 尺寸。
        /// </summary>
        private void FitRoleBagItemLayerToParent(string runtimeName)
        {
            if (!string.Equals(runtimeName, "ItemIconLayer.csb", StringComparison.Ordinal)) return;
            Transform parent = GameObject.transform.parent;
            if (parent == null || !parent.name.StartsWith("BagIcon", StringComparison.Ordinal)) return;
            // 命名发生在原 Lua 行容器扁平化之前，不能依赖最终宿主路径；CloseIcon 是
            // 角色背包格模板的稳定结构标记，可避免影响其他界面的普通 BagIcon。
            if (parent.Find("CloseIcon") == null) return;

            RectTransform rect = GameObject.GetComponent<RectTransform>();
            if (rect == null) return;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        public string getName() => GameObject != null ? GameObject.name : string.Empty;

        public void setTag(int value) { if (GameObject != null) State().tag = value; }
        public int getTag() => GameObject != null ? State().tag : 0;

        public LuaCocosNode getChildByTag(int value)
        {
            if (GameObject == null) return null;
            for (int i = 0; i < GameObject.transform.childCount; i++)
            {
                CocosLuaRuntimeNodeState state = GameObject.transform.GetChild(i).GetComponent<CocosLuaRuntimeNodeState>();
                if (state != null && state.tag == value)
                    return Wrap(compatibility, state.gameObject, bridge);
            }
            return null;
        }

        public LuaCocosNode seekWidgetByName(string childName)
        {
            if (GameObject == null || string.IsNullOrEmpty(childName)) return null;
            LuaCocosNode resolved = null;
            CocosNodeMetadata[] descendants = GameObject.GetComponentsInChildren<CocosNodeMetadata>(true);
            for (int i = 0; i < descendants.Length; i++)
            {
                string path = descendants[i].path;
                int slash = path != null ? path.LastIndexOf('/') : -1;
                string name = slash >= 0 ? path.Substring(slash + 1) : path;
                if (!string.Equals(name, childName, StringComparison.Ordinal)) continue;
                if (resolved != null && resolved.GameObject != descendants[i].gameObject) return null;
                resolved = Wrap(compatibility, descendants[i].gameObject, bridge);
            }
            return resolved;
        }

        public LuaCocosNode getParent()
        {
            if (GameObject == null) return null;
            if (prefabBound && bridge != null &&
                bridge.TryResolveExistingParent(GameObject, logicalPath, lookupScopes, pathAliases,
                    out GameObject mappedParent,
                    out string mappedParentVirtualPath))
                return WrapExistingChild(compatibility, mappedParent, bridge, mappedParentVirtualPath,
                    lookupScopes, pathAliases);
            CocosNodeMetadata metadata = GameObject.GetComponent<CocosNodeMetadata>();
            if (metadata != null && !string.IsNullOrEmpty(metadata.path))
            {
                int slash = metadata.path.LastIndexOf('/');
                if (slash > 0)
                {
                    string parentPath = metadata.path.Substring(0, slash);
                    CocosUiBinding binding = GameObject.GetComponentInParent<CocosUiBinding>(true);
                    GameObject originalParent = binding?.Find(parentPath);
                    if (originalParent != null) return Wrap(compatibility, originalParent, bridge);
                    CocosLuaCloneRoot cloneRoot = GameObject.GetComponentInParent<CocosLuaCloneRoot>(true);
                    if (cloneRoot != null)
                    {
                        CocosNodeMetadata parentMetadata = cloneRoot.GetComponentsInChildren<CocosNodeMetadata>(true)
                            .FirstOrDefault(value => string.Equals(value.path, parentPath, StringComparison.Ordinal));
                        if (parentMetadata != null) return Wrap(compatibility, parentMetadata.gameObject, bridge);
                    }
                }
            }
            return Wrap(compatibility, GameObject.transform.parent != null
                ? GameObject.transform.parent.gameObject : null, bridge);
        }

        public void removeFromParent()
        {
            if (prefabBound) return;
            if (GameObject != null) GameObject.transform.SetParent(null, false);
        }

        public void setString(object value)
        {
            if (GameObject == null) return;
            InputField input = GameObject.GetComponent<InputField>();
            if (input != null)
            {
                input.text = value?.ToString() ?? string.Empty;
                return;
            }
            Text text = GameObject.GetComponent<Text>() ?? GameObject.GetComponentInChildren<Text>(true);
            if (text != null) text.text = value?.ToString() ?? string.Empty;
        }

        public string getString()
        {
            InputField input = GameObject != null ? GameObject.GetComponent<InputField>() : null;
            if (input != null) return input.text ?? string.Empty;
            Text text = GameObject != null ? GameObject.GetComponent<Text>() ??
                GameObject.GetComponentInChildren<Text>(true) : null;
            return text != null ? text.text : string.Empty;
        }

        public void setCursorEnabled(bool enabled)
        {
            if (GameObject == null) return;
            InputField input = GameObject.GetComponent<InputField>();
            if (input == null)
            {
                Text text = GameObject.GetComponent<Text>() ?? GameObject.AddComponent<Text>();
                Text style = GameObject.transform.root.GetComponentsInChildren<Text>(true)
                    .FirstOrDefault(value => value != text && value.font != null);
                text.font = style != null ? style.font : Resources.GetBuiltinResource<Font>("Arial.ttf");
                text.fontSize = style != null ? style.fontSize : 24;
                text.color = style != null ? style.color : Color.white;
                text.alignment = TextAnchor.MiddleCenter;
                text.supportRichText = false;
                text.raycastTarget = true;
                input = GameObject.AddComponent<InputField>();
                input.textComponent = text;
                input.targetGraphic = text;
                input.lineType = InputField.LineType.SingleLine;
            }
            input.interactable = enabled;
            if (enabled) input.ActivateInputField();
            else input.DeactivateInputField();
        }

        public void setPercent(float value)
        {
            if (GameObject == null) return;
            Slider slider = GameObject.GetComponent<Slider>();
            if (slider != null) slider.normalizedValue = Mathf.Clamp01(value / 100f);
            else
            {
                Image image = GameObject.GetComponent<Image>();
                if (image != null) image.fillAmount = Mathf.Clamp01(value / 100f);
            }
        }

        public void setEnabled(bool value)
        {
            if (GameObject == null) return;
            foreach (Selectable selectable in GameObject.GetComponents<Selectable>()) selectable.interactable = value;
            State().enabled = value;
        }

        public bool isEnabled() => GameObject != null && State().enabled;

        public void setBright(bool value)
        {
            if (GameObject == null) return;
            State().bright = value;
            // 原 Cocos Button 的 bright 负责切换 normal/disabled 贴图。导入后的
            // Unity Button 已保留 Selectable 状态，不在运行时给 Prefab 实例追加组件。
        }

        public void setScale(float value)
        {
            if (prefabBound) return;
            if (KeepsAuthoredItemIconScale()) return;
            if (GameObject != null) GameObject.transform.localScale = new Vector3(value, value, 1f);
        }

        public void setScaleX(float value)
        {
            if (prefabBound) return;
            if (KeepsAuthoredItemIconScale()) return;
            if (GameObject == null) return;
            Vector3 scale = GameObject.transform.localScale; scale.x = value; GameObject.transform.localScale = scale;
        }

        public void setScaleY(float value)
        {
            if (prefabBound) return;
            if (KeepsAuthoredItemIconScale()) return;
            if (GameObject == null) return;
            Vector3 scale = GameObject.transform.localScale; scale.y = value; GameObject.transform.localScale = scale;
        }

        /// <summary>
        /// ItemCellUI.ShowItem 会把 Icon 硬编码 setScale(1)，但最终 Unity Prefab 已由用户
        /// 重新排版。该节点的缩放以 csd_ItemIconLayer.prefab 序列化值为准，避免旧 Lua
        /// 在加载贴图时覆盖美术配置；其他动态节点仍保留原 Cocos setScale 语义。
        /// </summary>
        private bool KeepsAuthoredItemIconScale()
        {
            if (GameObject == null) return false;
            CocosNodeMetadata metadata = GameObject.GetComponent<CocosNodeMetadata>();
            if (metadata == null || !string.Equals(metadata.path, "Layer/Icon", StringComparison.Ordinal))
                return false;
            for (Transform current = GameObject.transform; current != null; current = current.parent)
            {
                CocosUiBinding binding = current.GetComponent<CocosUiBinding>();
                if (binding != null)
                    return string.Equals(binding.Source, "csd/ItemIconLayer.csb", StringComparison.Ordinal);
            }
            return false;
        }

        public void setPosition(object value)
        {
            if (prefabBound) return;
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            if (rect != null && TryVector(value, out Vector2 position)) rect.anchoredPosition = position;
        }
        public void setPositionX(float value)
        {
            if (prefabBound) return;
            if (GameObject == null) return;
            RectTransform rect = GameObject.GetComponent<RectTransform>();
            if (rect != null) { Vector2 position = rect.anchoredPosition; position.x = value; rect.anchoredPosition = position; }
        }
        public void setPositionY(float value)
        {
            if (prefabBound) return;
            if (GameObject == null) return;
            RectTransform rect = GameObject.GetComponent<RectTransform>();
            if (rect != null) { Vector2 position = rect.anchoredPosition; position.y = value; rect.anchoredPosition = position; }
        }
        public void setAnchorPoint(object value)
        {
            if (prefabBound) return;
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            if (rect != null && TryVector(value, out Vector2 anchor)) rect.pivot = anchor;
        }
        public void loadTextures(object normal, object selected, object disabled) { }
        public void loadTextures(object normal, object selected, object disabled, object textureType) { }
        public void loadTexture(object path) { }
        public void loadTexture(object path, object textureType) { }
        public void loadTextureNormal(object path) { }
        public void loadTextureNormal(object path, object textureType) { }
        public void initWithTexture(object texture) { }
        public void setTextureRect(object ignored) { }
        public void disableEffect() { }
        public void retain() { }
        public void release() { }
        public void ignoreContentAdaptWithSize(bool ignored) { }
        public void setItemsMargin(float value)
        {
            if (GameObject == null) return;
            VerticalLayoutGroup layout = GameObject.GetComponent<VerticalLayoutGroup>();
            if (layout != null) layout.spacing = value;
        }
        public int getChildrenCount() => GameObject != null ? GameObject.transform.childCount : 0;
        public LuaCocosSize getVirtualRendererSize() => getContentSize();
        public LuaCocosSize getAutoRenderSize() => getContentSize();
        public bool pushBackCustomItem(LuaCocosNode child)
        {
            if (child?.GameObject == null || GameObject == null) return false;
            EnsureSingleListContent();
            RectTransform childRect = child.GameObject.GetComponent<RectTransform>();
            if (childRect == null) return false;
            childRect.SetParent(listContent, false);
            // 最终 ItemInfo Prefab 把五个动作模板保持为隐藏态，避免旧 C# 按钮泄漏。
            // 原 Cocos ListView::pushBackCustomItem 接收的是要显示的运行期条目；克隆体
            // 进入 Lua 专属 content 后必须显式激活，来源 Prefab 模板本身仍保持隐藏。
            child.GameObject.SetActive(true);
            childRect.anchorMin = new Vector2(0f, 1f);
            childRect.anchorMax = new Vector2(0f, 1f);
            childRect.pivot = new Vector2(0f, 1f);
            float height = Mathf.Max(2f, childRect.rect.height > 0f ? childRect.rect.height : childRect.sizeDelta.y);
            childRect.anchoredPosition = new Vector2(0f, -listContent.sizeDelta.y);
            RectTransform viewport = GameObject.GetComponent<RectTransform>();
            float contentWidth = viewport != null ? Mathf.Max(0f, viewport.rect.width) : listContent.sizeDelta.x;
            listContent.sizeDelta = new Vector2(contentWidth, listContent.sizeDelta.y + height + 4f);
            return true;
        }
        public void removeAllItems() => removeAllChildren();
        public void removeAllChildren()
        {
            if (GameObject == null) return;
            for (int i = GameObject.transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = GameObject.transform.GetChild(i).gameObject;
                if (bridge != null && bridge.IsPrefabAuthoredNode(child)) continue;
                if (string.Equals(child.name, "__LuaListContent", StringComparison.Ordinal))
                {
                    child.SetActive(true);
                    for (int contentIndex = child.transform.childCount - 1; contentIndex >= 0; contentIndex--)
                    {
                        GameObject contentChild = child.transform.GetChild(contentIndex).gameObject;
                        contentChild.SetActive(false);
                        UnityEngine.Object.Destroy(contentChild);
                    }
                    listContent = child.GetComponent<RectTransform>();
                    if (listContent != null) listContent.sizeDelta = Vector2.zero;
                    continue;
                }
                child.SetActive(false);
                UnityEngine.Object.Destroy(child);
            }
        }

        private void EnsureSingleListContent()
        {
            RectTransform keep = null;
            for (int i = GameObject.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = GameObject.transform.GetChild(i);
                if (!string.Equals(child.name, "__LuaListContent", StringComparison.Ordinal)) continue;
                RectTransform candidate = child as RectTransform;
                if (keep == null) keep = candidate;
                else
                {
                    child.gameObject.SetActive(false);
                    UnityEngine.Object.Destroy(child.gameObject);
                }
            }
            if (keep == null)
            {
                GameObject contentObject = new GameObject("__LuaListContent", typeof(RectTransform));
                keep = contentObject.GetComponent<RectTransform>();
                keep.SetParent(GameObject.transform, false);
            }
            // Cocos ListView 的运行内容宽度等于原视口宽度。显式固定宽度，避免
            // ScrollRect 在 content 宽度为 0 时将其横向居中，导致按钮被 RectMask2D 裁掉一半。
            RectTransform viewport = GameObject.GetComponent<RectTransform>();
            keep.anchorMin = new Vector2(0f, 1f);
            keep.anchorMax = new Vector2(0f, 1f);
            keep.pivot = new Vector2(0f, 1f);
            keep.anchoredPosition = Vector2.zero;
            keep.sizeDelta = new Vector2(viewport != null ? Mathf.Max(0f, viewport.rect.width) : 0f,
                keep.sizeDelta.y);
            keep.gameObject.SetActive(true);
            listContent = keep;
            ScrollRect scroll = GameObject.GetComponent<ScrollRect>();
            if (scroll != null) scroll.content = listContent;
        }
        public void setTitleText(object value)
        {
            Text text = GameObject != null ? GameObject.GetComponentInChildren<Text>(true) : null;
            if (text != null) text.text = value?.ToString() ?? string.Empty;
        }
        public void setColor(object value) => ApplyColor(value);
        public void setTextColor(object value) => ApplyColor(value);
        private void ApplyColor(object value)
        {
            if (GameObject == null || !(value is LuaTable table)) return;
            try
            {
                float r = Convert.ToSingle(table.Get<object>("r") ?? 255f) / 255f;
                float g = Convert.ToSingle(table.Get<object>("g") ?? 255f) / 255f;
                float b = Convert.ToSingle(table.Get<object>("b") ?? 255f) / 255f;
                foreach (Graphic graphic in GameObject.GetComponents<Graphic>())
                    graphic.color = new Color(r, g, b, graphic.color.a);
            }
            catch { }
        }
        public void runAction(LuaFunction action) { action?.Call(); }
        public void InitAni(params object[] arguments)
        {
            roleModelController?.CreateFromLuaArguments(arguments);
        }
        public void PlayStand(params object[] ignored) { }
        public void setTouchEnabled(bool enabled) => bridge?.SetTouchEnabled(GameObject, enabled);

        public void setVisible(bool visible)
        {
            bridge?.RecordVisibleSet();
            if (!string.IsNullOrEmpty(logicalPath) && !AllowsOriginalRoleViewVisibility()) return;
            if (visibilityTargets != null)
            {
                for (int i = 0; i < visibilityTargets.Length; i++)
                    if (visibilityTargets[i] != null) visibilityTargets[i].SetActive(visible);
                return;
            }
            if (visible) compatibility.Show(GameObject);
            else compatibility.Hide(GameObject);
        }

        /// <summary>
        /// 人物与背包最终Prefab只保护布局字段；业务显隐必须继续由原View Lua决定。
        /// 这里仅开放已审计页面路径的setVisible转译，不编码基础/进阶、装备槽或锁格规则。
        /// </summary>
        private bool AllowsOriginalRoleViewVisibility()
        {
            return logicalPath.StartsWith("Layer/Panel_12/RoleAttribute/", StringComparison.Ordinal) ||
                   logicalPath.StartsWith("Layer/Panel_12/RoleEquip/", StringComparison.Ordinal) ||
                   logicalPath.StartsWith("Layer/Panel_12/RoleBag/", StringComparison.Ordinal);
        }

        public bool isVisible()
        {
            if (visibilityTargets != null)
                return visibilityTargets.All(value => value != null && value.activeSelf);
            return GameObject != null && GameObject.activeSelf;
        }

        public bool isTouchEnabled() => bridge != null && bridge.GetTouchEnabled(GameObject);
        public void setSwallowTouches(bool enabled) => bridge?.SetSwallowTouches(GameObject, enabled);
        public bool isSwallowTouches() => bridge != null && bridge.GetSwallowTouches(GameObject);

        public void registerScriptHandler(LuaFunction handler)
        {
            if (handler == null || exitHandler != null)
                return;
            exitHandler = handler;
            retainedCallbacks.Add(handler);
        }

        public void registerScriptHandler(LuaFunction handler, int eventId)
        {
            if (handler == null || tableViewCallbacks.ContainsKey(eventId)) return;
            tableViewCallbacks.Add(eventId, handler);
            retainedCallbacks.Add(handler);
        }

        public void reloadData()
        {
            // 与 role_backpack.lua 中的 cc.NUMBER_OF_CELLS_IN_TABLEVIEW/
            // cc.TABLECELL_SIZE_AT_INDEX 常量对应。只创建原 Lua 要求的可见行，
            // 格子内容、tag、点击仍由 RoleBagUI:RightTableCellAtIndex 生成。
            if (!tableViewCallbacks.TryGetValue(3, out LuaFunction countCallback) ||
                !tableViewCallbacks.TryGetValue(2, out LuaFunction cellCallback) ||
                !tableViewCallbacks.TryGetValue(1, out LuaFunction sizeCallback) ||
                GameObject == null) return;
            object[] countValues = countCallback.Call();
            int count = countValues != null && countValues.Length > 0 ? Convert.ToInt32(countValues[0]) : 0;

            object[] sizeValues = sizeCallback.Call(this, 0);
            float cellWidth = sizeValues != null && sizeValues.Length > 0 ? Convert.ToSingle(sizeValues[0]) : 0f;
            float cellHeight = sizeValues != null && sizeValues.Length > 1 ? Convert.ToSingle(sizeValues[1]) : 0f;
            if (cellWidth <= 0f || cellHeight <= 0f) return;

            RectTransform viewport = GameObject.GetComponent<RectTransform>();
            if (viewport == null) return;
            if (GameObject.GetComponent<RectMask2D>() == null) GameObject.AddComponent<RectMask2D>();
            ScrollRect scrollRect = GameObject.GetComponent<ScrollRect>() ?? GameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.viewport = viewport;

            RectTransform content;
            if (tableContentHost != null)
            {
                content = tableContentHost;
                content.gameObject.SetActive(true);
                for (int childIndex = content.childCount - 1; childIndex >= 0; childIndex--)
                {
                    GameObject oldChild = content.GetChild(childIndex).gameObject;
                    oldChild.SetActive(false);
                    if (bridge == null || !bridge.IsPrefabAuthoredNode(oldChild))
                        UnityEngine.Object.Destroy(oldChild);
                }
            }
            else
            {
                if (tableContent != null)
                {
                    tableContent.SetActive(false);
                    UnityEngine.Object.Destroy(tableContent);
                }
                tableContent = new GameObject("__TableContent", typeof(RectTransform));
                content = (RectTransform)tableContent.transform;
                content.SetParent(viewport, false);
                content.anchorMin = new Vector2(0f, 1f);
                content.anchorMax = new Vector2(1f, 1f);
                content.pivot = new Vector2(0f, 1f);
                content.anchoredPosition = Vector2.zero;
                content.sizeDelta = new Vector2(0f, Mathf.Max(viewport.rect.height, count * cellHeight));
            }
            scrollRect.content = content;

            for (int index = 0; index < count; index++)
            {
                object[] values = cellCallback.Call(this, index);
                if (values == null || values.Length == 0 || !(values[0] is LuaCocosNode cell) || cell.GameObject == null)
                    continue;
                cell.State().index = index;
                if (tableContentHost != null)
                {
                    Transform[] icons = cell.GameObject.GetComponentsInChildren<Transform>(true)
                        .Where(value => value.GetComponent<Button>() != null &&
                            value.name.StartsWith("BagIcon", StringComparison.Ordinal)).ToArray();
                    for (int iconIndex = 0; iconIndex < icons.Length; iconIndex++)
                    {
                        // 克隆发生在 Canvas 外；若对象本来已激活，单纯迁移父节点不会
                        // 可靠地重新注册 Graphic。强制经历 OnDisable/OnEnable，确保
                        // GraphicRaycaster 能收到真实 EventSystem 点击。
                        icons[iconIndex].gameObject.SetActive(false);
                        icons[iconIndex].SetParent(content, false);
                        icons[iconIndex].name = "BagIcon" + (index * icons.Length + iconIndex + 1);
                        icons[iconIndex].gameObject.SetActive(true);
                    }
                    cell.GameObject.SetActive(false);
                    UnityEngine.Object.Destroy(cell.GameObject);
                }
                else
                {
                    if (cell.GameObject.transform.parent != null) continue;
                    RectTransform cellRect = cell.GameObject.GetComponent<RectTransform>();
                    if (cellRect == null) continue;
                    cellRect.SetParent(content, false);
                    cellRect.anchorMin = new Vector2(0f, 1f);
                    cellRect.anchorMax = new Vector2(0f, 1f);
                    cellRect.pivot = Vector2.zero;
                    cellRect.sizeDelta = new Vector2(cellWidth, cellHeight);
                    cellRect.anchoredPosition = new Vector2(0f, -(index + 1) * cellHeight);
                }
            }
            scrollRect.verticalNormalizedPosition = 1f;
            Canvas.ForceUpdateCanvases();
        }

        public LuaCocosNode dequeueCell() => null;
        public int getIdx() => GameObject != null ? State().index : 0;
        public bool isDragging() => false;
        public LuaCocosPoint getAnchorPoint()
        {
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            Vector2 value = rect != null ? rect.pivot : new Vector2(0.5f, 0.5f);
            return new LuaCocosPoint(value.x, value.y);
        }
        public LuaCocosPoint getPosition()
        {
            RectTransform rect = GameObject != null ? GameObject.GetComponent<RectTransform>() : null;
            Vector2 value = rect != null ? rect.anchoredPosition : Vector2.zero;
            return new LuaCocosPoint(value.x, value.y);
        }
        public void setDirection(object ignored) { }
        public void setDelegate() { }
        public void setSwallowsTouches(bool value) => setSwallowTouches(value);
        public void setBounceable(bool ignored) { }
        public void setVerticalFillOrder(object ignored) { }

        public bool addClickEventListener(LuaFunction handler)
        {
            if (handler == null || GameObject == null)
                return false;
            string metadataPath = GameObject.GetComponent<CocosNodeMetadata>()?.path ?? GameObject.name;
            string key = "xlua-click::" + GameObject.GetInstanceID() + "::" + metadataPath;
            if (!compatibility.BindLocalCallbackOnce(key, () => handler.Call(this)))
            {
                handler.Dispose();
                return false;
            }
            clickHandler = handler;
            clickKey = key;
            retainedCallbacks.Add(handler);
            bridge?.TrackClickOwner(this);
            unityButton = GameObject.GetComponent<Button>();
            if (unityButton != null)
            {
                unityClickAction = () => compatibility.InvokeLocalCallback(key);
                unityButton.onClick.AddListener(unityClickAction);
            }
            return true;
        }

        public bool addEventListener(LuaFunction handler)
        {
            if (handler == null || GameObject == null) return false;
            retainedCallbacks.Add(handler);
            return true;
        }

        public void setSelected(bool value)
        {
            if (GameObject != null) State().selected = value;
        }

        public bool isSelected() => GameObject != null && State().selected;

        public bool addTouchEventListener(LuaFunction handler)
        {
            if (handler == null || GameObject == null) return false;
            string metadataPath = GameObject.GetComponent<CocosNodeMetadata>()?.path ?? GameObject.name;
            string key = "xlua-touch::" + GameObject.GetInstanceID() + "::" + metadataPath;
            if (!compatibility.BindLocalCallbackOnce(key, () =>
            {
                handler.Call(this, 0);
                handler.Call(this, 2);
            }))
            {
                handler.Dispose();
                return false;
            }
            touchHandler = handler;
            touchKey = key;
            retainedCallbacks.Add(handler);
            bridge?.TrackClickOwner(this);
            unityTouchButton = GameObject.GetComponent<Button>() ?? GameObject.GetComponentInChildren<Button>(true);
            if (unityTouchButton != null)
            {
                unityTouchAction = () => compatibility.InvokeLocalCallback(key);
                unityTouchButton.onClick.AddListener(unityTouchAction);
            }
            return true;
        }

        public void stopActionByTag(int ignored) { }
        public LuaCocosPoint getTouchBeganPosition() => new LuaCocosPoint(0f, 0f);
        public LuaCocosPoint getTouchMovePosition() => new LuaCocosPoint(0f, 0f);
        public LuaCocosPoint getTouchEndPosition() => new LuaCocosPoint(0f, 0f);
        public LuaCocosPoint convertToNodeSpace(object ignored) => new LuaCocosPoint(0f, 0f);

        public bool invokeClick()
        {
            if (clickHandler == null || GameObject == null || string.IsNullOrEmpty(clickKey))
                return false;
            return compatibility.InvokeLocalCallback(clickKey);
        }

        public void destroy()
        {
            if (GameObject == null || destroying)
                return;
            destroying = true;
            LuaFunction handler = exitHandler;
            exitHandler = null;
            if (handler != null)
            {
                retainedCallbacks.Remove(handler);
                try { handler.Call("exit"); }
                finally { handler.Dispose(); }
            }
            bridge?.ReleaseCallbacksInHierarchy(GameObject);
            if (prefabBound) bridge?.ReleaseTransientChildrenInHierarchy(GameObject);
            if (visibilityTargets != null)
            {
                for (int i = 0; i < visibilityTargets.Length; i++)
                    if (visibilityTargets[i] != null) visibilityTargets[i].SetActive(false);
            }
            if (!prefabBound) compatibility.DestroyOriginalView(GameObject);
            roleModelController?.DestroyModel();
            GameObject = null;
            for (int i = 0; i < retainedCallbacks.Count; i++)
                retainedCallbacks[i]?.Dispose();
            retainedCallbacks.Clear();
            tableViewCallbacks.Clear();
            exitHandler = null;
            clickHandler = null;
            clickKey = null;
            destroying = false;
        }

        public void releaseLuaCallbacks()
        {
            ReleaseClickCallback();
            ReleaseTouchCallback();
            if (exitHandler != null)
            {
                retainedCallbacks.Remove(exitHandler);
                exitHandler.Dispose();
                exitHandler = null;
            }
            for (int i = 0; i < retainedCallbacks.Count; i++)
                retainedCallbacks[i]?.Dispose();
            retainedCallbacks.Clear();
            tableViewCallbacks.Clear();
        }

        internal void ReleaseClickCallback()
        {
            if (clickHandler == null) return;
            if (unityButton != null && unityClickAction != null)
                unityButton.onClick.RemoveListener(unityClickAction);
            if (!string.IsNullOrEmpty(clickKey)) compatibility.UnbindLocalCallback(clickKey);
            retainedCallbacks.Remove(clickHandler);
            clickHandler.Dispose();
            clickHandler = null;
            clickKey = null;
            unityButton = null;
            unityClickAction = null;
        }

        private void ReleaseTouchCallback()
        {
            if (touchHandler == null) return;
            if (unityTouchButton != null && unityTouchAction != null)
                unityTouchButton.onClick.RemoveListener(unityTouchAction);
            if (!string.IsNullOrEmpty(touchKey)) compatibility.UnbindLocalCallback(touchKey);
            retainedCallbacks.Remove(touchHandler);
            touchHandler.Dispose();
            touchHandler = null;
            touchKey = null;
            unityTouchButton = null;
            unityTouchAction = null;
        }

        private CocosLuaRuntimeNodeState State()
        {
            CocosLuaRuntimeNodeState state = GameObject.GetComponent<CocosLuaRuntimeNodeState>();
            return state != null ? state : GameObject.AddComponent<CocosLuaRuntimeNodeState>();
        }

        private static bool TryVector(object value, out Vector2 result)
        {
            if (value is LuaCocosSize size) { result = new Vector2(size.width, size.height); return true; }
            if (value is LuaCocosPoint point) { result = new Vector2(point.x, point.y); return true; }
            if (value is LuaTable table)
            {
                object xValue = table.Get<object>("x");
                object yValue = table.Get<object>("y");
                object widthValue = table.Get<object>("width");
                object heightValue = table.Get<object>("height");
                float x = xValue != null ? Convert.ToSingle(xValue) :
                    (widthValue != null ? Convert.ToSingle(widthValue) : 0f);
                float y = yValue != null ? Convert.ToSingle(yValue) :
                    (heightValue != null ? Convert.ToSingle(heightValue) : 0f);
                result = new Vector2(x, y);
                return true;
            }
            result = Vector2.zero;
            return false;
        }
    }

    [Serializable]
    public sealed class LuaCocosSize
    {
        public LuaCocosSize(float sourceWidth, float sourceHeight) { width = sourceWidth; height = sourceHeight; }
        public float width;
        public float height;
    }

    [Serializable]
    public sealed class LuaCocosPoint
    {
        public LuaCocosPoint(float sourceX, float sourceY) { x = sourceX; y = sourceY; }
        public float x;
        public float y;
    }

    public sealed class CocosLuaRuntimeNodeState : MonoBehaviour
    {
        public string runtimeName;
        public int tag;
        public bool enabled = true;
        public bool bright = true;
        public bool selected;
        public int index;
        public int userObject;
    }

    [Serializable]
    public sealed class ProjectXLuaAcceptanceResult
    {
        public LuaCocosNode previewRoot;
        public LuaCocosNode testRoot;
        public bool created;
        public bool nodeFound;
        public bool hidden;
        public bool shown;
        public bool cloneCreated;
        public bool addChildPassed;
        public bool firstBinding;
        public bool duplicateBindingRejected;
        public bool callbackInvoked;
        public int callbackCalls;
        public bool destroyRequested;

        public bool Passed => created && nodeFound && hidden && shown && cloneCreated && addChildPassed &&
                              firstBinding && duplicateBindingRejected && callbackInvoked && callbackCalls == 1 &&
                              destroyRequested && previewRoot != null && previewRoot.IsAlive &&
                              testRoot != null && !testRoot.IsAlive;

        public static ProjectXLuaAcceptanceResult From(LuaTable table)
        {
            return new ProjectXLuaAcceptanceResult
            {
                previewRoot = table.Get<LuaCocosNode>("previewRoot"),
                testRoot = table.Get<LuaCocosNode>("testRoot"),
                created = table.Get<bool>("created"),
                nodeFound = table.Get<bool>("nodeFound"),
                hidden = table.Get<bool>("hidden"),
                shown = table.Get<bool>("shown"),
                cloneCreated = table.Get<bool>("cloneCreated"),
                addChildPassed = table.Get<bool>("addChildPassed"),
                firstBinding = table.Get<bool>("firstBinding"),
                duplicateBindingRejected = table.Get<bool>("duplicateBindingRejected"),
                callbackInvoked = table.Get<bool>("callbackInvoked"),
                callbackCalls = table.Get<int>("callbackCalls"),
                destroyRequested = table.Get<bool>("destroyRequested"),
            };
        }
    }

    [Serializable]
    public sealed class ProjectXLuaFrontendBatchResult
    {
        public LuaCocosNode previewRoot1;
        public LuaCocosNode previewRoot2;
        public LuaCocosNode previewRoot3;
        public int requiredModules;
        public int createdViews;
        public int attachedViews;
        public int emptyMessageRegistrations;
        public int hiddenViews;
        public int shownViews;
        public int exitCallbacks;
        public int destroyRequests;

        public bool Passed => previewRoot1 != null && previewRoot1.IsAlive &&
                              previewRoot2 != null && previewRoot2.IsAlive &&
                              previewRoot3 != null && previewRoot3.IsAlive &&
                              requiredModules == 3 && createdViews == 6 && attachedViews == 6 &&
                              emptyMessageRegistrations == 6 && hiddenViews == 3 && shownViews == 3 &&
                              exitCallbacks == 3 && destroyRequests == 3;

        public static ProjectXLuaFrontendBatchResult From(LuaTable table)
        {
            return new ProjectXLuaFrontendBatchResult
            {
                previewRoot1 = table.Get<LuaCocosNode>("previewRoot1"),
                previewRoot2 = table.Get<LuaCocosNode>("previewRoot2"),
                previewRoot3 = table.Get<LuaCocosNode>("previewRoot3"),
                requiredModules = table.Get<int>("requiredModules"),
                createdViews = table.Get<int>("createdViews"),
                attachedViews = table.Get<int>("attachedViews"),
                emptyMessageRegistrations = table.Get<int>("emptyMessageRegistrations"),
                hiddenViews = table.Get<int>("hiddenViews"),
                shownViews = table.Get<int>("shownViews"),
                exitCallbacks = table.Get<int>("exitCallbacks"),
                destroyRequests = table.Get<int>("destroyRequests"),
            };
        }
    }

    [Serializable]
    public sealed class ProjectXLuaNodeInitResult
    {
        public LuaCocosNode previewRoot1;
        public int requiredModules;
        public int createdViews;
        public int attachedViews;
        public int emptyMessageRegistrations;
        public int resolvedFields;
        public int resolvedDynamicNames;
        public int hiddenViews;
        public int shownViews;
        public int exitCallbacks;
        public int destroyRequests;

        public bool Passed => previewRoot1 != null && previewRoot1.IsAlive &&
                              requiredModules == 1 && createdViews == 2 && attachedViews == 2 &&
                              emptyMessageRegistrations == 2 && resolvedFields == 14 &&
                              resolvedDynamicNames == 8 && hiddenViews == 1 && shownViews == 1 &&
                              exitCallbacks == 1 && destroyRequests == 1;

        public static ProjectXLuaNodeInitResult From(LuaTable table)
        {
            return new ProjectXLuaNodeInitResult
            {
                previewRoot1 = table.Get<LuaCocosNode>("previewRoot1"),
                requiredModules = table.Get<int>("requiredModules"),
                createdViews = table.Get<int>("createdViews"),
                attachedViews = table.Get<int>("attachedViews"),
                emptyMessageRegistrations = table.Get<int>("emptyMessageRegistrations"),
                resolvedFields = table.Get<int>("resolvedFields"),
                resolvedDynamicNames = table.Get<int>("resolvedDynamicNames"),
                hiddenViews = table.Get<int>("hiddenViews"),
                shownViews = table.Get<int>("shownViews"),
                exitCallbacks = table.Get<int>("exitCallbacks"),
                destroyRequests = table.Get<int>("destroyRequests"),
            };
        }
    }

    [Serializable]
    public sealed class ProjectXLuaLiteralPropertyResult
    {
        public LuaCocosNode previewRoot;
        public int requiredModules;
        public int hiddenLiteralNodes;
        public bool touchEnabled;
        public bool swallowTouchesDisabled;
        public int registeredCallbacks;
        public int invokedCallbacks;
        public int destroyedTouchViews;

        public bool Passed => previewRoot != null && previewRoot.IsAlive && requiredModules == 2 &&
                              hiddenLiteralNodes == 5 && touchEnabled && swallowTouchesDisabled &&
                              registeredCallbacks == 1 && invokedCallbacks == 0 && destroyedTouchViews == 1;

        public static ProjectXLuaLiteralPropertyResult From(LuaTable table)
        {
            return new ProjectXLuaLiteralPropertyResult
            {
                previewRoot = table.Get<LuaCocosNode>("previewRoot"),
                requiredModules = table.Get<int>("requiredModules"),
                hiddenLiteralNodes = table.Get<int>("hiddenLiteralNodes"),
                touchEnabled = table.Get<bool>("touchEnabled"),
                swallowTouchesDisabled = table.Get<bool>("swallowTouchesDisabled"),
                registeredCallbacks = table.Get<int>("registeredCallbacks"),
                invokedCallbacks = table.Get<int>("invokedCallbacks"),
                destroyedTouchViews = table.Get<int>("destroyedTouchViews"),
            };
        }
    }
}
