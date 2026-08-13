using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class TopCurrencyBar : MonoBehaviour
    {
        [Serializable]
        public sealed class Slot
        {
            public string key;
            public string amountPath;
            public string addButtonPath;
            public Text amountText;
            public Button addButton;
        }

        [SerializeField] private CocosUiBinding binding;
        [SerializeField] private Slot[] slots = Array.Empty<Slot>();

        public CocosUiBinding Binding => binding;
        public Slot[] Slots => slots;

        public void Initialize(CocosUiBinding value, Slot[] currencySlots)
        {
            binding = value;
            slots = currencySlots ?? Array.Empty<Slot>();
        }

        public bool SetAmount(string key, long amount)
        {
            Slot slot = FindSlot(key);
            if (slot == null || slot.amountText == null)
                return false;

            slot.amountText.text = amount.ToString();
            return true;
        }

        public Button BindAdd(string key, Action callback)
        {
            Slot slot = FindSlot(key);
            if (slot == null || slot.addButton == null)
                return null;

            slot.addButton.onClick.RemoveAllListeners();
            if (callback != null)
                slot.addButton.onClick.AddListener(() => callback());
            return slot.addButton;
        }

        private Slot FindSlot(string key)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];
                if (slot != null && slot.key == key)
                    return slot;
            }

            return null;
        }
    }
}
