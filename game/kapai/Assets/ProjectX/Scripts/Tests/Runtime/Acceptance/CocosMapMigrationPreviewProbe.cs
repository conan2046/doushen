using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosMapMigrationPreviewProbe : MonoBehaviour
    {
        [SerializeField] private CocosMapCollisionGrid collisionGrid;
        [SerializeField] private int expectedGridWidth;
        [SerializeField] private int expectedGridHeight;
        [SerializeField] private int expectedSliceCount;

        public void Configure(CocosMapCollisionGrid grid, int width, int height, int slices)
        {
            collisionGrid = grid;
            expectedGridWidth = width;
            expectedGridHeight = height;
            expectedSliceCount = slices;
        }

        private void Start()
        {
            int slices = GetComponentsInChildren<SpriteRenderer>(true).Length;
            if (collisionGrid == null || !collisionGrid.IsLoaded)
            {
                Debug.LogError("Cocos Map Preview: collision grid failed to load.");
                return;
            }
            if (collisionGrid.GridWidth != expectedGridWidth || collisionGrid.GridHeight != expectedGridHeight)
            {
                Debug.LogError(
                    "Cocos Map Preview: collision grid mismatch " + collisionGrid.GridWidth + "x" + collisionGrid.GridHeight +
                    " != " + expectedGridWidth + "x" + expectedGridHeight);
                return;
            }
            if (slices != expectedSliceCount)
            {
                Debug.LogError("Cocos Map Preview: slice count mismatch " + slices + " != " + expectedSliceCount);
                return;
            }
            Debug.Log(
                "Cocos Map Preview PASS: slices=" + slices +
                ", grid=" + collisionGrid.GridWidth + "x" + collisionGrid.GridHeight +
                ", walkable=" + collisionGrid.CountWalkableTiles());
        }
    }
}
