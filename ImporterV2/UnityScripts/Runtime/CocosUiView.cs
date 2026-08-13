using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosUiView
    {
        public CocosUiView(CocosUiBinding binding)
        {
            Binding = binding ?? throw new ArgumentNullException(nameof(binding));
        }

        public CocosUiBinding Binding { get; }
        public GameObject GameObject => Binding.gameObject;

        public void SetVisible(bool visible)
        {
            if (GameObject != null)
                GameObject.SetActive(visible);
        }

        public Button BindClick(string nodePath, Action callback, bool addButtonIfMissing = false)
        {
            GameObject node = Binding.Find(nodePath);
            if (node == null)
                throw new InvalidOperationException("UI node was not found: " + nodePath);

            Button button = node.GetComponent<Button>();
            if (button == null && addButtonIfMissing)
                button = node.AddComponent<Button>();
            if (button == null)
                throw new InvalidOperationException("Button component was not found: " + nodePath);

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => callback());
            return button;
        }
    }
}
