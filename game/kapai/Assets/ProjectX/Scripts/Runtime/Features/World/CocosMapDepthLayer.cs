using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosMapDepthLayer : MonoBehaviour
    {
        private readonly List<CocosMapDepthItem> items = new List<CocosMapDepthItem>();

        private void LateUpdate() => SortNow();

        public void SortNow()
        {
            items.Clear();
            for (int i = 0; i < transform.childCount; i++)
            {
                CocosMapDepthItem item = transform.GetChild(i).GetComponent<CocosMapDepthItem>();
                if (item != null) items.Add(item);
            }
            items.Sort((left, right) => left.CocosY.CompareTo(right.CocosY));
            foreach (CocosMapDepthItem item in items) item.transform.SetAsLastSibling();
        }
    }
}
