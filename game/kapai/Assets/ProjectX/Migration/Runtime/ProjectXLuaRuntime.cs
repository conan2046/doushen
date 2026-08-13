using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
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
        };

        private LuaEnv luaEnv;
        private ProjectXLuaBridge bridge;
        private ProjectXStandaloneAcceptanceBridge standaloneBridge;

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

        public void Initialize(CocosUiCompatibilityRuntime compatibility)
        {
            DisposeEnvironment();
            LastError = null;
            LocalLogPath = Path.Combine(Application.persistentDataPath, "ProjectX", "Logs", "xlua_runtime.log");
            try
            {
                bridge = new ProjectXLuaBridge(compatibility);
                luaEnv = new LuaEnv();
                luaEnv.AddLoader(LoadAuditedModule);
                luaEnv.Global.Set("__unityBridge", bridge);
                standaloneBridge = new ProjectXStandaloneAcceptanceBridge();
                luaEnv.Global.Set("__standaloneData", standaloneBridge);
                ExecuteResource("ProjectXLua/Compatibility/bootstrap.lua", "@Compatibility/bootstrap.lua");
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
            luaEnv = null;
            try
            {
                environment.Global.Set<string, ProjectXLuaBridge>("__unityBridge", null);
                environment.Global.Set<string, ProjectXStandaloneAcceptanceBridge>("__standaloneData", null);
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
        private readonly CocosUiCompatibilityRuntime compatibility;
        private readonly Dictionary<int, bool> touchEnabled = new Dictionary<int, bool>();
        private readonly Dictionary<int, bool> swallowTouches = new Dictionary<int, bool>();
        private readonly Dictionary<int, LuaCocosNode> clickOwners = new Dictionary<int, LuaCocosNode>();

        public ProjectXLuaBridge(CocosUiCompatibilityRuntime compatibilityRuntime)
        {
            compatibility = compatibilityRuntime ?? throw new ArgumentNullException(nameof(compatibilityRuntime));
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
        public void RecordMessageDispatch(object ignored) => MessageDispatchCount++;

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
                owner.ReleaseClickCallback();
                clickOwners.Remove(id);
            }
        }

        public LuaCocosNode LoadCsb(string csbPath)
        {
            return LuaCocosNode.Wrap(compatibility, compatibility.LoadByCsbPath(csbPath), this);
        }

        public LuaCocosNode CreateContainer(string cocosTypeName, Transform host)
        {
            return LuaCocosNode.Wrap(compatibility, compatibility.CreateTransientContainer(cocosTypeName, host), this);
        }
    }

    public sealed class LuaCocosNode
    {
        private readonly CocosUiCompatibilityRuntime compatibility;
        private readonly ProjectXLuaBridge bridge;
        private readonly List<LuaFunction> retainedCallbacks = new List<LuaFunction>();
        private LuaFunction exitHandler;
        private LuaFunction clickHandler;
        private string clickKey;

        private LuaCocosNode(CocosUiCompatibilityRuntime sourceCompatibility, GameObject sourceObject, ProjectXLuaBridge sourceBridge)
        {
            compatibility = sourceCompatibility;
            GameObject = sourceObject;
            bridge = sourceBridge;
        }

        public GameObject GameObject { get; private set; }
        public bool IsAlive => GameObject != null;

        public static LuaCocosNode Wrap(CocosUiCompatibilityRuntime compatibility, GameObject gameObject, ProjectXLuaBridge bridge)
        {
            return gameObject != null ? new LuaCocosNode(compatibility, gameObject, bridge) : null;
        }

        public LuaCocosNode getChildByName(string childName)
        {
            bridge?.RecordNodeLookup();
            return Wrap(compatibility, compatibility.FindOriginalChildByName(GameObject, childName), bridge);
        }

        public LuaCocosNode clone()
        {
            return Wrap(compatibility, compatibility.CloneOriginalTemplate(GameObject), bridge);
        }

        public bool addChild(LuaCocosNode child)
        {
            return child != null && compatibility.AddOriginalChild(GameObject, child.GameObject);
        }

        public void setContentSize(object ignored) { }

        public void setVisible(bool visible)
        {
            bridge?.RecordVisibleSet();
            if (visible) compatibility.Show(GameObject);
            else compatibility.Hide(GameObject);
        }

        public bool isVisible()
        {
            return GameObject != null && GameObject.activeSelf;
        }

        public void setTouchEnabled(bool enabled) => bridge?.SetTouchEnabled(GameObject, enabled);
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
            return true;
        }

        public bool invokeClick()
        {
            if (clickHandler == null || GameObject == null || string.IsNullOrEmpty(clickKey))
                return false;
            return compatibility.InvokeLocalCallback(clickKey);
        }

        public void destroy()
        {
            if (GameObject == null)
                return;
            if (exitHandler != null)
                exitHandler.Call("exit");
            bridge?.ReleaseCallbacksInHierarchy(GameObject);
            compatibility.DestroyOriginalView(GameObject);
            GameObject = null;
            for (int i = 0; i < retainedCallbacks.Count; i++)
                retainedCallbacks[i]?.Dispose();
            retainedCallbacks.Clear();
            exitHandler = null;
            clickHandler = null;
            clickKey = null;
        }

        public void releaseLuaCallbacks()
        {
            ReleaseClickCallback();
            if (exitHandler != null)
            {
                retainedCallbacks.Remove(exitHandler);
                exitHandler.Dispose();
                exitHandler = null;
            }
            for (int i = 0; i < retainedCallbacks.Count; i++)
                retainedCallbacks[i]?.Dispose();
            retainedCallbacks.Clear();
        }

        internal void ReleaseClickCallback()
        {
            if (clickHandler == null) return;
            if (!string.IsNullOrEmpty(clickKey)) compatibility.UnbindLocalCallback(clickKey);
            retainedCallbacks.Remove(clickHandler);
            clickHandler.Dispose();
            clickHandler = null;
            clickKey = null;
        }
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
