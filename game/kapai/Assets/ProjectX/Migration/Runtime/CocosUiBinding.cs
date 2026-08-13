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
            return null;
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
