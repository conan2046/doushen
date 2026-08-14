using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXStandaloneAcceptanceBotAction : MonoBehaviour
    {
        public string actionId;
        public Button button;
        public int CallbackCount { get; private set; }
        public Exception LastException { get; private set; }
        private Action handler;

        public void Bind(Action callback)
        {
            if (button == null) button = GetComponent<Button>();
            if (button == null) throw new InvalidOperationException("Bot action requires a Unity Button: " + actionId);
            handler = callback ?? throw new ArgumentNullException(nameof(callback));
            CallbackCount = 0;
            LastException = null;
            button.onClick.RemoveListener(InvokeBoundHandler);
            button.onClick.AddListener(InvokeBoundHandler);
        }

        private void InvokeBoundHandler()
        {
            CallbackCount++;
            LastException = null;
            try { handler(); }
            catch (Exception exception)
            {
                LastException = exception;
                throw;
            }
        }

        public string HierarchyPath()
        {
            string value = name;
            Transform current = transform.parent;
            while (current != null)
            {
                value = current.name + "/" + value;
                current = current.parent;
            }
            return value;
        }
    }
}
