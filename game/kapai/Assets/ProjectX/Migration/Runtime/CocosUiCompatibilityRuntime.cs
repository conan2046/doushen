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
            if (defaultHost != null)
                instance.transform.SetParent(defaultHost, false);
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
            return binding != null ? binding.FindOriginalChildByName(originalParent, childName) : null;
        }

        public GameObject CloneOriginalTemplate(GameObject originalTemplate)
        {
            if (originalTemplate == null || originalTemplate.GetComponent<CocosNodeMetadata>() == null)
                return null;
            GameObject clone = Instantiate(originalTemplate);
            clone.name = originalTemplate.name + "__CocosClone";
            clone.transform.SetParent(null, false);
            return clone;
        }

        public GameObject CreateTransientContainer(string cocosTypeName, Transform host = null)
        {
            if (string.IsNullOrEmpty(cocosTypeName))
                return null;
            GameObject container = new GameObject("__CocosTransient__" + cocosTypeName.Replace('.', '_'));
            CocosUiTransientContainer marker = container.AddComponent<CocosUiTransientContainer>();
            marker.Initialize(this, cocosTypeName);
            Transform parent = host != null ? host : defaultHost;
            if (parent != null)
                container.transform.SetParent(parent, false);
            return container;
        }

        public bool AddOriginalChild(GameObject originalParent, GameObject originalChild)
        {
            if (originalParent == null || originalChild == null || originalParent == originalChild)
                return false;
            CocosUiTransientContainer transient = originalParent.GetComponent<CocosUiTransientContainer>();
            bool validParent = originalParent.GetComponent<CocosNodeMetadata>() != null || (transient != null && transient.IsOwnedBy(this));
            if (!validParent || originalChild.GetComponent<CocosNodeMetadata>() == null)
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
}
