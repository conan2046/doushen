using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    /// <summary>
    /// Source-bounded compatibility surface for Cocos UI hierarchy operations.
    /// Unity-only helper objects never participate because every accepted object
    /// must carry original CocosNodeMetadata.
    /// </summary>
    public sealed class CocosUiCompatibilityRuntime : MonoBehaviour
    {
        [SerializeField] private CocosUiAuthoritativeRegistry registry;
        [SerializeField] private Transform defaultHost;
        private readonly Dictionary<string, Action> localCallbacks = new Dictionary<string, Action>(StringComparer.Ordinal);

        public CocosUiAuthoritativeRegistry Registry => registry;
        public int LocalCallbackCount => localCallbacks.Count;

        public void Initialize(CocosUiAuthoritativeRegistry sourceRegistry, Transform host = null)
        {
            registry = sourceRegistry;
            defaultHost = host;
        }

        public GameObject LoadByCsbPath(string cocosCsbPath)
        {
            if (registry == null || !registry.TryGetPrefab(cocosCsbPath, out GameObject prefab) || prefab == null)
                return null;
            GameObject instance = Instantiate(prefab);
            instance.name = prefab.name + "__CocosRuntime";
            // cc.CSLoader:createNode 只创建未挂接节点；由原 Lua 的 addChild 决定归属。
            // 直接挂到 Canvas 会导致 RoleMainUI 再 addChild 时失败并改变原生命周期。
            instance.SetActive(true);
            return instance;
        }

        public GameObject FindByCocosPath(GameObject viewRoot, string cocosPath)
        {
            if (viewRoot == null || string.IsNullOrEmpty(cocosPath))
                return null;
            CocosNodeMetadata[] nodes = viewRoot.GetComponentsInChildren<CocosNodeMetadata>(true);
            for (int i = 0; i < nodes.Length; i++)
            {
                if (string.Equals(nodes[i].path, cocosPath, StringComparison.Ordinal))
                    return nodes[i].gameObject;
            }
            return null;
        }

        public GameObject FindOriginalChildByName(GameObject originalParent, string childName)
        {
            if (originalParent == null || string.IsNullOrEmpty(childName))
                return null;
            CocosNodeMetadata parent = originalParent.GetComponent<CocosNodeMetadata>();
            if (parent == null || string.IsNullOrEmpty(parent.path))
                return null;
            CocosUiBinding binding = originalParent.GetComponentInParent<CocosUiBinding>(true);
            if (binding != null)
                return binding.FindOriginalChildByName(originalParent, childName);

            // clone() 只复制原模板子树，不携带原 Prefab 根上的 CocosUiBinding。
            // 仍按 metadata.path 解析，绝不退回已经调整过的 Transform 名称。
            string expectedPath = parent.path + "/" + childName;
            GameObject resolved = null;
            CocosNodeMetadata[] descendants = originalParent.GetComponentsInChildren<CocosNodeMetadata>(true);
            for (int i = 0; i < descendants.Length; i++)
            {
                if (!string.Equals(descendants[i].path, expectedPath, StringComparison.Ordinal)) continue;
                if (resolved != null && resolved != descendants[i].gameObject) return null;
                resolved = descendants[i].gameObject;
            }
            return resolved;
        }

        public GameObject CloneOriginalTemplate(GameObject originalTemplate)
        {
            if (originalTemplate == null)
                return null;
            CocosUiTransientContainer transient = originalTemplate.GetComponent<CocosUiTransientContainer>();
            if (originalTemplate.GetComponent<CocosNodeMetadata>() == null &&
                (transient == null || !transient.IsOwnedBy(this)))
                return null;
            GameObject clone = Instantiate(originalTemplate);
            clone.name = originalTemplate.name + "__CocosClone";
            clone.AddComponent<CocosLuaCloneRoot>();
            clone.transform.SetParent(null, false);
            return clone;
        }

        public GameObject CreateTransientContainer(string cocosTypeName, Transform host = null)
        {
            if (string.IsNullOrEmpty(cocosTypeName))
                return null;
            GameObject container = new GameObject("__CocosTransient__" + cocosTypeName.Replace('.', '_'),
                typeof(RectTransform));
            CocosUiTransientContainer marker = container.AddComponent<CocosUiTransientContainer>();
            marker.Initialize(this, cocosTypeName);
            Transform parent = host != null ? host : defaultHost;
            if (parent != null)
            {
                container.transform.SetParent(parent, false);
                RectTransform rect = (RectTransform)container.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
            return container;
        }

        public bool AddOriginalChild(GameObject originalParent, GameObject originalChild)
        {
            if (originalParent == null || originalChild == null || originalParent == originalChild)
                return false;
            CocosUiTransientContainer transient = originalParent.GetComponent<CocosUiTransientContainer>();
            bool validParent = originalParent.GetComponent<CocosNodeMetadata>() != null || (transient != null && transient.IsOwnedBy(this));
            CocosUiTransientContainer childTransient = originalChild.GetComponent<CocosUiTransientContainer>();
            bool validChild = originalChild.GetComponent<CocosNodeMetadata>() != null ||
                              (childTransient != null && childTransient.IsOwnedBy(this));
            if (!validParent || !validChild)
                return false;
            if (originalChild.transform.parent != null || originalParent.transform.IsChildOf(originalChild.transform))
                return false;
            originalChild.transform.SetParent(originalParent.transform, false);
            return originalChild.transform.parent == originalParent.transform;
        }

        public void DestroyTransientContainer(GameObject container)
        {
            if (container == null)
                return;
            CocosUiTransientContainer marker = container.GetComponent<CocosUiTransientContainer>();
            if (marker != null && marker.IsOwnedBy(this))
                Destroy(container);
        }

        public void Show(GameObject view) { if (view != null) view.SetActive(true); }
        public void Hide(GameObject view) { if (view != null) view.SetActive(false); }

        public void DestroyOriginalView(GameObject view)
        {
            if (view != null)
                Destroy(view);
        }

        public bool BindLocalCallbackOnce(string key, Action callback)
        {
            if (string.IsNullOrEmpty(key) || callback == null || localCallbacks.ContainsKey(key))
                return false;
            localCallbacks.Add(key, callback);
            return true;
        }

        public bool InvokeLocalCallback(string key)
        {
            if (!localCallbacks.TryGetValue(key, out Action callback))
                return false;
            callback();
            return true;
        }

        public bool UnbindLocalCallback(string key)
        {
            return !string.IsNullOrEmpty(key) && localCallbacks.Remove(key);
        }

        public void ClearLocalCallbacks()
        {
            localCallbacks.Clear();
        }
    }

    public sealed class CocosLuaCloneRoot : MonoBehaviour { }
}
