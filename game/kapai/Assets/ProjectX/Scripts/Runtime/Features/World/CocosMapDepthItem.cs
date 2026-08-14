using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosMapDepthItem : MonoBehaviour
    {
        [SerializeField] private CocosMapCollisionGrid collisionGrid;

        public float CocosY
        {
            get
            {
                RectTransform rect = transform as RectTransform;
                return rect != null && collisionGrid != null
                    ? collisionGrid.VisualToCocos(rect.anchoredPosition).y
                    : -transform.localPosition.y;
            }
        }

        public void Configure(CocosMapCollisionGrid value) => collisionGrid = value;
    }
}
