using System.Collections.Generic;
using ProjectX.Migration;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiPrefabBuilder
    {
        public static GameObject Build(CocosUiDump dump)
        {
            GameObject root = BuildNode(dump.root, null);
            CocosUiBinding binding = root.AddComponent<CocosUiBinding>();
            var refs = new List<CocosNodeReference>();
            CollectReferences(root.transform, refs);
            binding.Initialize(dump.source, refs);
            return root;
        }

        private static GameObject BuildNode(CocosUiNode node, Transform parent)
        {
            GameObject go = new GameObject(string.IsNullOrEmpty(node.name) ? "Node" : node.name);
            if (parent != null)
                go.transform.SetParent(parent, false);

            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.sizeDelta = new Vector2(node.contentSize.w, node.contentSize.h);
            rt.pivot = new Vector2(node.anchor.x, node.anchor.y);
            rt.anchoredPosition = new Vector2(node.position.x, node.position.y);
            rt.localScale = new Vector3(node.scaleX, node.scaleY, 1f);
            rt.localRotation = Quaternion.Euler(0f, 0f, -node.rotation);
            go.SetActive(node.visible);

            CocosNodeMetadata metadata = go.AddComponent<CocosNodeMetadata>();
            metadata.path = node.path;
            metadata.className = node.className;
            metadata.tag = node.tag;

            if (!string.IsNullOrEmpty(node.stringValue) || !string.IsNullOrEmpty(node.titleText))
                AddText(go, node);

            if (node.children != null)
            {
                node.children.Sort((a, b) => a.localZOrder.CompareTo(b.localZOrder));
                foreach (CocosUiNode child in node.children)
                    BuildNode(child, go.transform);
            }

            return go;
        }

        private static void AddText(GameObject go, CocosUiNode node)
        {
            Text text = go.AddComponent<Text>();
            text.text = !string.IsNullOrEmpty(node.stringValue) ? node.stringValue : node.titleText;
            text.raycastTarget = false;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(
                node.color.r / 255f,
                node.color.g / 255f,
                node.color.b / 255f,
                node.opacity / 255f);
        }

        private static void CollectReferences(Transform t, List<CocosNodeReference> refs)
        {
            CocosNodeMetadata metadata = t.GetComponent<CocosNodeMetadata>();
            if (metadata != null)
            {
                refs.Add(new CocosNodeReference
                {
                    path = metadata.path,
                    className = metadata.className,
                    tag = metadata.tag,
                    actionTag = metadata.actionTag,
                    target = t.gameObject
                });
            }
            for (int i = 0; i < t.childCount; i++)
                CollectReferences(t.GetChild(i), refs);
        }
    }

}
