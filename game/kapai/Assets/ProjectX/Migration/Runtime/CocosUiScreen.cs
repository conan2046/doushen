using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public class CocosUiScreen : MonoBehaviour
    {
        [SerializeField] private CocosUiBinding[] bindings = Array.Empty<CocosUiBinding>();

        public event Action Opened;
        public event Action Closed;

        public CocosUiBinding[] Bindings => bindings;
        public bool IsOpen => gameObject.activeSelf;

        public void InitializeBindings(params CocosUiBinding[] value)
        {
            bindings = value ?? Array.Empty<CocosUiBinding>();
        }

        public virtual void Open()
        {
            gameObject.SetActive(true);
            Opened?.Invoke();
        }

        public virtual void Close()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        public GameObject Find(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;

            for (int i = 0; i < bindings.Length; i++)
            {
                CocosUiBinding binding = bindings[i];
                if (binding == null)
                    continue;

                GameObject found = binding.Find(path);
                if (found != null)
                    return found;
            }

            return null;
        }

        public bool TrySetText(string path, string value)
        {
            GameObject node = Find(path);
            if (node == null)
                return false;

            Text text = node.GetComponent<Text>();
            if (text == null)
                return false;

            text.text = value ?? string.Empty;
            return true;
        }

        public Button BindClick(string path, Action callback, bool addButtonIfMissing = false)
        {
            GameObject node = Find(path);
            if (node == null)
                throw new InvalidOperationException("UI node was not found: " + path);

            Button button = node.GetComponent<Button>();
            if (button == null && addButtonIfMissing)
                button = node.AddComponent<Button>();
            if (button == null)
                throw new InvalidOperationException("Button component was not found: " + path);

            button.onClick.RemoveAllListeners();
            if (callback != null)
                button.onClick.AddListener(() => callback());
            return button;
        }
    }
}
