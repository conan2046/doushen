using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    /// <summary>
    /// 原 Common.InputNumUI 的 Unity 等价控制器。数字键、退格、确定和关闭都绑定
    /// csd_EnterNumLayer 原节点；只负责取得 1..max 的数量，不直接修改背包。
    /// </summary>
    public sealed class ProjectXRoleQuantityInputController : MonoBehaviour
    {
        [SerializeField] private GameObject popup;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button deleteButton;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button[] digitButtons;
        [SerializeField] private Text valueText;

        private int maximum;
        private int value;
        private Action<int> confirmed;

        public bool IsOpen => popup != null && popup.activeSelf;
        public int Value => value;
        public int Maximum => maximum;

        public void Configure(GameObject targetPopup, Button targetClose, Button targetDelete,
            Button targetConfirm, Button[] targetDigits, Text targetValue)
        {
            popup = targetPopup;
            closeButton = targetClose;
            deleteButton = targetDelete;
            confirmButton = targetConfirm;
            digitButtons = targetDigits;
            valueText = targetValue;
            Bind();
            Close();
        }

        private void Awake() => Bind();

        private void Bind()
        {
            if (digitButtons != null)
                for (int digit = 0; digit < digitButtons.Length; digit++)
                {
                    int captured = digit;
                    digitButtons[digit].onClick.RemoveAllListeners();
                    digitButtons[digit].onClick.AddListener(() => Append(captured));
                }
            if (deleteButton != null)
            {
                deleteButton.onClick.RemoveAllListeners();
                deleteButton.onClick.AddListener(DeleteLast);
            }
            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveAllListeners();
                confirmButton.onClick.AddListener(Confirm);
            }
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(Close);
            }
        }

        public void Open(int maxValue, Action<int> callback)
        {
            if (maxValue < 1) throw new ArgumentOutOfRangeException(nameof(maxValue));
            maximum = maxValue;
            value = 0;
            confirmed = callback ?? throw new ArgumentNullException(nameof(callback));
            RefreshText();
            popup.SetActive(true);
            popup.transform.SetAsLastSibling();
        }

        private void Append(int digit)
        {
            long next = (long)value * 10 + digit;
            value = (int)Math.Min(maximum, next);
            RefreshText();
        }

        private void DeleteLast()
        {
            value /= 10;
            RefreshText();
        }

        private void Confirm()
        {
            Action<int> callback = confirmed;
            int result = value;
            Close();
            if (result > 0) callback?.Invoke(result);
        }

        public void Close()
        {
            confirmed = null;
            value = 0;
            maximum = 0;
            if (popup != null) popup.SetActive(false);
        }

        private void RefreshText()
        {
            if (valueText != null) valueText.text = value.ToString();
        }
    }
}
