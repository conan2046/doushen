# Cocos To Unity UI Transform Rules

## Coordinate Baseline

All migrated prefabs use a Cocos-compatible local coordinate space.

- Root size: Cocos runtime root content size, currently `1334 x 750` for the first five samples.
- Parent origin: bottom-left.
- Unity `RectTransform.anchorMin = (0, 0)`.
- Unity `RectTransform.anchorMax = (0, 0)`.
- Unity `RectTransform.pivot = Cocos anchor`.
- Unity `RectTransform.anchoredPosition = Cocos position`.
- Unity `RectTransform.sizeDelta = Cocos contentSize`.
- Unity `RectTransform.localScale = (scaleX, scaleY, 1)`.
- Unity `RectTransform.localRotation.z = -Cocos rotation`.

## HTML Preview Formula

The validation page renders the same node in CSS top-left coordinates:

```text
left   = cocos.x - anchor.x * width
bottom = cocos.y - anchor.y * height
top    = parent.height - bottom - height
```

The pivot marker in the web preview is:

```text
pivotX = anchor.x * width
pivotY = (1 - anchor.y) * height
```

## Layer Order

Sibling nodes are sorted by:

```text
localZOrder asc, original child index asc
```

This matches Cocos draw ordering closely enough for the first validation pass. Unity prefab generation must create children in this sorted order.

## Known Limits Before Unity Visual Pass

- Rotation and scale are recorded, but the web preview is mainly for layout boxes.
- Image sprites are not drawn yet; atlas slicing is the next step.
- Widget percent layout has already been resolved by the Cocos runtime dump when `ccui.Helper:doLayout` is applied by the original UI flow. Raw CSB-only percent rules are not trusted.
- Zero-size nodes are shown as small markers in the web preview only.
