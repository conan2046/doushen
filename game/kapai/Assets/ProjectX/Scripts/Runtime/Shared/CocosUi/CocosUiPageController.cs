using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosPageChangedEvent : UnityEvent<int> { }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(CocosUiScrollProxy))]
    public sealed class CocosUiPageController : MonoBehaviour, IEndDragHandler
    {
        [SerializeField] private CocosUiScrollProxy scrollProxy;
        [SerializeField] private int sourceCurrentPageIndex;
        [SerializeField] private int sourcePageCount;
        [SerializeField] private int sourceDirection;
        [SerializeField] private float snapDuration = 0.2f;
        [SerializeField] private CocosPageChangedEvent localPageChanged = new CocosPageChangedEvent();

        private Coroutine snapRoutine;

        public int CurrentPageIndex { get; private set; }
        public int PageCount => sourcePageCount;
        public CocosPageChangedEvent LocalPageChanged => localPageChanged;

        public void Configure(CocosUiScrollProxy proxy, int currentPageIndex, int pageCount, int direction)
        {
            scrollProxy = proxy;
            sourceCurrentPageIndex = currentPageIndex;
            sourcePageCount = Mathf.Max(0, pageCount);
            sourceDirection = direction;
            CurrentPageIndex = sourcePageCount == 0 ? -1 : Mathf.Clamp(sourceCurrentPageIndex, 0, sourcePageCount - 1);
        }

        private void Awake()
        {
            if (scrollProxy == null)
                scrollProxy = GetComponent<CocosUiScrollProxy>();
            CurrentPageIndex = sourcePageCount == 0 ? -1 : Mathf.Clamp(sourceCurrentPageIndex, 0, sourcePageCount - 1);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (sourcePageCount <= 0 || scrollProxy == null)
                return;
            Vector2 size = scrollProxy.ViewportSize;
            Vector2 position = scrollProxy.CurrentPosition;
            int index = sourceDirection == 1
                ? Mathf.RoundToInt(-position.y / Mathf.Max(1f, size.y))
                : Mathf.RoundToInt(-position.x / Mathf.Max(1f, size.x));
            SetPage(index, true);
        }

        public void SetPage(int index, bool animate)
        {
            if (sourcePageCount <= 0 || scrollProxy == null)
                return;
            index = Mathf.Clamp(index, 0, sourcePageCount - 1);
            Vector2 target = scrollProxy.CurrentPosition;
            if (sourceDirection == 1)
                target.y = -index * scrollProxy.ViewportSize.y;
            else
                target.x = -index * scrollProxy.ViewportSize.x;

            if (snapRoutine != null)
                StopCoroutine(snapRoutine);
            if (animate && isActiveAndEnabled && snapDuration > 0f)
                snapRoutine = StartCoroutine(SnapTo(index, target));
            else
                CompletePageChange(index, target);
        }

        private IEnumerator SnapTo(int index, Vector2 target)
        {
            Vector2 start = scrollProxy.CurrentPosition;
            float elapsed = 0f;
            while (elapsed < snapDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / snapDuration);
                t = t * t * (3f - 2f * t);
                scrollProxy.SetPosition(Vector2.LerpUnclamped(start, target, t), false);
                yield return null;
            }
            CompletePageChange(index, target);
            snapRoutine = null;
        }

        private void CompletePageChange(int index, Vector2 target)
        {
            bool changed = CurrentPageIndex != index;
            scrollProxy.SetPosition(target, true);
            CurrentPageIndex = index;
            if (changed)
                localPageChanged.Invoke(index);
        }
    }
}
