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

        public GameObject Find(string nodePath)
        {
            return Binding.Find(nodePath);
        }

        public void SetVisible(bool visible)
        {
            if (GameObject != null)
                GameObject.SetActive(visible);
        }

        public bool TrySetText(string nodePath, string value)
        {
            GameObject node = Binding.Find(nodePath);
            if (node == null)
                return false;

            Text text = node.GetComponent<Text>();
            if (text == null)
                return false;

            text.text = value ?? string.Empty;
            return true;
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
