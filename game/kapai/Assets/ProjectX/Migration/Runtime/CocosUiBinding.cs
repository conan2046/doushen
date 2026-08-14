using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosNodeReference
    {
        public string path;
        public string className;
        public int tag;
        public int actionTag;
        public GameObject target;
    }

    public sealed class CocosUiBinding : MonoBehaviour
    {
        [SerializeField] private string source;
        [SerializeField] private List<CocosNodeReference> nodes = new List<CocosNodeReference>();

        public string Source => source;
        public IReadOnlyList<CocosNodeReference> Nodes => nodes;

        public void Initialize(string sourcePath, List<CocosNodeReference> references)
        {
            source = sourcePath;
            nodes = references ?? new List<CocosNodeReference>();
        }

        public GameObject Find(string cocosPath)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                CocosNodeReference item = nodes[i];
                if (item.path == cocosPath && item.target != null)
                    return item.target;
            }

            // 角色页等正式界面会把多个原 CSB 节点提升到共享页面中，Unity 的
            // Transform 名称和父子层级可以调整，但 CocosNodeMetadata.path 必须保留。
            // 旧 binding 是导入时快照，页面合并后可能未包含新增节点；Lua 查找不能
            // 因此退回 Transform.Find，更不能依赖已经调整过的 Unity 节点名称。
            GameObject resolved = null;
            CocosNodeMetadata[] metadata = GetComponentsInChildren<CocosNodeMetadata>(true);
            for (int i = 0; i < metadata.Length; i++)
            {
                CocosNodeMetadata candidate = metadata[i];
                if (!string.Equals(candidate.path, cocosPath, StringComparison.Ordinal))
                    continue;
                // 合并后的页面可能同时包含两个来源相同路径（例如两种分解页）。
                // 无来源上下文时宁可返回 nil 暴露缺口，也不能静默绑定到错误页面。
                if (resolved != null && resolved != candidate.gameObject)
                    return null;
                resolved = candidate.gameObject;
            }
            return resolved;
        }

        public GameObject FindOriginalChildByName(GameObject originalParent, string childName)
        {
            if (originalParent == null || string.IsNullOrEmpty(childName))
                return null;

            CocosNodeMetadata parentMetadata = originalParent.GetComponent<CocosNodeMetadata>();
            if (parentMetadata == null || string.IsNullOrEmpty(parentMetadata.path))
                return null;

            // Query the preserved Cocos path instead of Transform children. Unity-only
            // ScrollRect/PageView helper nodes are therefore invisible to compatibility code.
            return Find(parentMetadata.path + "/" + childName);
        }

        public GameObject FindActionTag(int cocosActionTag)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                CocosNodeReference item = nodes[i];
                if (item.actionTag == cocosActionTag && item.target != null)
                    return item.target;
            }
            return null;
        }
    }
}
