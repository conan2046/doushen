using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class CocosScrollPositionEvent : UnityEvent<Vector2> { }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform), typeof(ScrollRect))]
    public sealed class CocosUiScrollProxy : MonoBehaviour
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private RectTransform contentDriver;
        [SerializeField] private string sourceCsb;
        [SerializeField] private string sourceNodePath;
        [SerializeField] private string sourceClassName;
        [SerializeField] private int sourceDirection;
        [SerializeField] private Vector2 sourceViewportSize;
        [SerializeField] private Vector2 sourceInnerSize;
        [SerializeField] private Vector2 sourceInitialPosition;
        [SerializeField] private Vector2 sourceMinBoundary;
        [SerializeField] private Vector2 sourceMaxBoundary;
        [SerializeField] private bool sourceBounceEnabled;
        [SerializeField] private bool sourceInertiaEnabled;
        [SerializeField] private CocosScrollPositionEvent localPositionChanged = new CocosScrollPositionEvent();

        private readonly Dictionary<RectTransform, Vector2> basePositions = new Dictionary<RectTransform, Vector2>();
        private Vector2 lastAppliedPosition;
        private bool initialized;

        public ScrollRect ScrollRect => scrollRect;
        public RectTransform ContentDriver => contentDriver;
        public Vector2 CurrentPosition => contentDriver != null ? contentDriver.anchoredPosition : Vector2.zero;
        public Vector2 MinBoundary => sourceMinBoundary;
        public Vector2 MaxBoundary => sourceMaxBoundary;
        public Vector2 ViewportSize => sourceViewportSize;
        public Vector2 InnerSize => sourceInnerSize;
        public int Direction => sourceDirection;
        public string SourceCsb => sourceCsb;
        public string SourceNodePath => sourceNodePath;
        public CocosScrollPositionEvent LocalPositionChanged => localPositionChanged;

        public void Configure(
            ScrollRect targetScrollRect,
            RectTransform driver,
            string csb,
            string nodePath,
            string className,
            int direction,
            Vector2 viewportSize,
            Vector2 innerSize,
            Vector2 initialPosition,
            Vector2 minBoundary,
            Vector2 maxBoundary,
            bool bounceEnabled,
            bool inertiaEnabled)
        {
            scrollRect = targetScrollRect;
            contentDriver = driver;
            sourceCsb = csb;
            sourceNodePath = nodePath;
            sourceClassName = className;
            sourceDirection = direction;
            sourceViewportSize = viewportSize;
            sourceInnerSize = innerSize;
            sourceInitialPosition = initialPosition;
            sourceMinBoundary = minBoundary;
            sourceMaxBoundary = maxBoundary;
            sourceBounceEnabled = bounceEnabled;
            sourceInertiaEnabled = inertiaEnabled;
        }

        private void Awake()
        {
            InitializeRuntimeState();
        }

        private void OnEnable()
        {
            InitializeRuntimeState();
            if (scrollRect != null)
                scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
        }

        private void OnDisable()
        {
            if (scrollRect != null)
                scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
        }

        private void LateUpdate()
        {
            if (!initialized)
                InitializeRuntimeState();
            RefreshDirectChildren();
            ApplyDriverPosition(true);
        }

        public void SetPosition(Vector2 position, bool notify = true)
        {
            InitializeRuntimeState();
            if (contentDriver == null)
                return;

            if (!sourceBounceEnabled)
            {
                position.x = Mathf.Clamp(position.x, sourceMinBoundary.x, sourceMaxBoundary.x);
                position.y = Mathf.Clamp(position.y, sourceMinBoundary.y, sourceMaxBoundary.y);
            }
            if (!scrollRect.horizontal)
                position.x = sourceInitialPosition.x;
            if (!scrollRect.vertical)
                position.y = sourceInitialPosition.y;

            scrollRect.StopMovement();
            contentDriver.anchoredPosition = position;
            ApplyDriverPosition(notify);
        }

        private void InitializeRuntimeState()
        {
            if (initialized)
                return;
            if (scrollRect == null)
                scrollRect = GetComponent<ScrollRect>();
            if (contentDriver == null && scrollRect != null)
                contentDriver = scrollRect.content;
            if (scrollRect == null || contentDriver == null)
                return;

            scrollRect.content = contentDriver;
            contentDriver.anchoredPosition = sourceInitialPosition;
            lastAppliedPosition = sourceInitialPosition;
            CaptureDirectChildren(sourceInitialPosition);
            initialized = true;
            ApplyDriverPosition(false);
        }

        private void CaptureDirectChildren(Vector2 currentOffset)
        {
            RectTransform viewport = (RectTransform)transform;
            for (int i = 0; i < viewport.childCount; i++)
            {
                RectTransform child = viewport.GetChild(i) as RectTransform;
                if (child == null || child == contentDriver || basePositions.ContainsKey(child))
                    continue;
                basePositions.Add(child, child.anchoredPosition);
                child.anchoredPosition += currentOffset;
            }
        }

        private void RefreshDirectChildren()
        {
            if (contentDriver == null)
                return;
            RectTransform viewport = (RectTransform)transform;
            for (int i = 0; i < viewport.childCount; i++)
            {
                RectTransform child = viewport.GetChild(i) as RectTransform;
                if (child == null || child == contentDriver || basePositions.ContainsKey(child))
                    continue;
                basePositions.Add(child, child.anchoredPosition - lastAppliedPosition);
            }
        }

        private void OnScrollValueChanged(Vector2 _)
        {
            ApplyDriverPosition(true);
        }

        private void ApplyDriverPosition(bool notify)
        {
            if (contentDriver == null)
                return;
            Vector2 current = contentDriver.anchoredPosition;
            foreach (KeyValuePair<RectTransform, Vector2> pair in basePositions)
            {
                if (pair.Key != null)
                    pair.Key.anchoredPosition = pair.Value + current;
            }
            bool changed = (current - lastAppliedPosition).sqrMagnitude > 0.0001f;
            lastAppliedPosition = current;
            if (notify && changed)
                localPositionChanged.Invoke(current);
        }
    }
}
