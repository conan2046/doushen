using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

internal static class CocosUiNodeDocumentationBuilder
{
    private const string PrefabRoot = "Assets/ProjectX/GeneratedPrefabs/CocosUi";
    private const string MenuPath = "ProjectX/Documentation/Generate Selected Cocos UI Node Markdown";

    [MenuItem(MenuPath)]
    private static void GenerateSelected()
    {
        var projectRoot = Directory.GetParent(Application.dataPath)?.FullName
            ?? throw new InvalidOperationException("Unity project root was not found.");
        var repoRoot = Directory.GetParent(Directory.GetParent(projectRoot)?.FullName ?? string.Empty)?.FullName
            ?? throw new InvalidOperationException("Repository root was not found.");
        var outputRoot = Path.Combine(repoRoot, "MigrationSpecs", "UiNodeReference");
        var interfaceRoot = Path.Combine(outputRoot, "Interfaces");
        Directory.CreateDirectory(interfaceRoot);

        var prefabPaths = Selection.objects
            .Select(AssetDatabase.GetAssetPath)
            .Where(path => !string.IsNullOrEmpty(path))
            .Where(path => path.StartsWith(PrefabRoot + "/", StringComparison.OrdinalIgnoreCase))
            .Where(path => path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (prefabPaths.Length == 0)
        {
            Debug.LogError($"[ProjectX][UI Node Docs] Select one or more Prefabs under {PrefabRoot} before running the menu command.");
            return;
        }

        var totalNodes = 0;
        foreach (var prefabPath in prefabPaths)
        {
            var prefabName = Path.GetFileNameWithoutExtension(prefabPath);
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var transforms = root.GetComponentsInChildren<Transform>(true)
                    .OrderBy(transform => GetHierarchyPath(transform), StringComparer.Ordinal)
                    .ToArray();
                totalNodes += transforms.Length;
                var sourceDump = $"Generated/CocosUi/Dumps/ui_dump_{prefabName}_csb.json";
                var sourceExists = File.Exists(Path.Combine(repoRoot, sourceDump.Replace('/', Path.DirectorySeparatorChar)));
                var markdown = BuildInterfaceDocument(prefabName, prefabPath, sourceExists ? sourceDump : "无对应 Cocos dump（Unity 专用界面）", transforms);
                File.WriteAllText(Path.Combine(interfaceRoot, prefabName + ".md"), markdown, new UTF8Encoding(false));
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        WriteIndex(outputRoot, interfaceRoot);
        Debug.Log($"[ProjectX][UI Node Docs] Generated {prefabPaths.Length} selected interface document(s) and {totalNodes} node records at MigrationSpecs/UiNodeReference.");
    }

    private static void WriteIndex(string outputRoot, string interfaceRoot)
    {
        var files = Directory.GetFiles(interfaceRoot, "*.md", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var builder = new StringBuilder();
        builder.AppendLine("# ProjectX UI 节点调整索引");
        builder.AppendLine();
        builder.AppendLine("> 按界面迁移，不一次性生成全部资料。迁移前在 Project 窗口选中目标 Prefab，再运行 Unity 菜单 `ProjectX/Documentation/Generate Selected Cocos UI Node Markdown`。");
        builder.AppendLine();
        builder.AppendLine("## 使用规则");
        builder.AppendLine();
        builder.AppendLine("1. 每个界面迁移前生成该界面文档，并随迁移审计交用户确认。");
        builder.AppendLine("2. 用户负责视觉细化；Codex 处理用户无法完成的调试和明确指定的操作。");
        builder.AppendLine("3. Prefab 结构或关键节点属性变化后，只重生成对应界面文档。");
        builder.AppendLine("4. `GeneratedPrefabs/CocosUi` 可能被重新导入覆盖；重导入前先保护用户人工改动。");
        builder.AppendLine("5. 默认仅做目标界面的模块级验证；除非用户在当前任务明确要求，否则不运行 696 截图验收。");
        builder.AppendLine();
        builder.AppendLine("## 已准备界面");
        builder.AppendLine();
        if (files.Length == 0)
        {
            builder.AppendLine("当前无已生成界面文档；在下一个界面迁移前按上述流程生成。");
        }
        else
        {
            foreach (var file in files)
            {
                var name = Path.GetFileNameWithoutExtension(file);
                var nodeLine = File.ReadLines(file).FirstOrDefault(line => line.StartsWith("- 节点数：**", StringComparison.Ordinal));
                var nodeCount = nodeLine == null ? "?" : new string(nodeLine.Where(char.IsDigit).ToArray());
                builder.AppendLine($"- [{Escape(name)}](Interfaces/{name}.md)：{nodeCount} 个节点");
            }
        }

        File.WriteAllText(Path.Combine(outputRoot, "README.md"), builder.ToString(), new UTF8Encoding(false));
    }

    private static string BuildInterfaceDocument(string prefabName, string prefabPath, string sourceDump, IReadOnlyList<Transform> transforms)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"# {Escape(prefabName)} 节点调整文档");
        builder.AppendLine();
        builder.AppendLine("> 自动生成的当前 Prefab 结构快照。用于人工细化定位，不代表业务行为已验证。");
        builder.AppendLine();
        builder.AppendLine("## 基本信息");
        builder.AppendLine();
        builder.AppendLine($"- Unity Prefab：`{Escape(prefabPath)}`");
        builder.AppendLine($"- Cocos 来源：`{Escape(sourceDump)}`");
        builder.AppendLine($"- Prefab GUID：`{AssetDatabase.AssetPathToGUID(prefabPath)}`");
        builder.AppendLine($"- 节点数：**{transforms.Count}**");
        builder.AppendLine();
        builder.AppendLine("## 调整注意");
        builder.AppendLine();
        builder.AppendLine("- 优先改目标节点，不重排无关子节点；动态生成、滚动和业务数据节点在行为未证明前保持冻结。");
        builder.AppendLine("- 修改图片时同时检查 `Image Type`、九宫格 Border、颜色和 Raycast Target。");
        builder.AppendLine("- 修改文字时同时检查字体、字号、对齐、行距、溢出和本地化长度。");
        builder.AppendLine("- 修改交互区时检查 Button/Toggle/ScrollRect 与 EventSystem，避免透明节点拦截点击。");
        builder.AppendLine("- 此目录可能被 Cocos UI 重新导入覆盖；人工细化前建议保留独立提交。");
        builder.AppendLine();
        builder.AppendLine("## 节点快速索引");
        builder.AppendLine();
        builder.AppendLine("| # | 完整路径 | 激活 | 组件 |");
        builder.AppendLine("|---:|---|:---:|---|");
        for (var index = 0; index < transforms.Count; index++)
        {
            var transform = transforms[index];
            var componentNames = transform.GetComponents<Component>()
                .Where(component => component != null && !(component is Transform))
                .Select(component => component.GetType().Name);
            builder.AppendLine($"| {index + 1} | `{Escape(GetHierarchyPath(transform))}` | {(transform.gameObject.activeSelf ? "是" : "否")} | {Escape(string.Join(", ", componentNames))} |");
        }

        builder.AppendLine();
        builder.AppendLine("## 节点明细");
        for (var index = 0; index < transforms.Count; index++)
        {
            AppendNode(builder, index + 1, transforms[index]);
        }

        return builder.ToString();
    }

    private static void AppendNode(StringBuilder builder, int index, Transform transform)
    {
        var gameObject = transform.gameObject;
        builder.AppendLine();
        builder.AppendLine($"### {index}. `{Escape(GetHierarchyPath(transform))}`");
        builder.AppendLine();
        builder.AppendLine("| 字段 | 当前值 |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| 名称 | `{Escape(gameObject.name)}` |");
        builder.AppendLine($"| Active | `{gameObject.activeSelf}` |");
        builder.AppendLine($"| Layer / Tag | `{LayerMask.LayerToName(gameObject.layer)} / {Escape(gameObject.tag)}` |");
        builder.AppendLine($"| 同级序号 | `{transform.GetSiblingIndex()}` |");
        if (transform is RectTransform rect)
        {
            builder.AppendLine($"| Anchor Min / Max | `{V2(rect.anchorMin)} / {V2(rect.anchorMax)}` |");
            builder.AppendLine($"| Pivot | `{V2(rect.pivot)}` |");
            builder.AppendLine($"| Anchored Position | `{V2(rect.anchoredPosition)}` |");
            builder.AppendLine($"| Size Delta | `{V2(rect.sizeDelta)}` |");
            builder.AppendLine($"| Offset Min / Max | `{V2(rect.offsetMin)} / {V2(rect.offsetMax)}` |");
        }
        builder.AppendLine($"| Local Position | `{V3(transform.localPosition)}` |");
        builder.AppendLine($"| Local Rotation | `{V3(transform.localEulerAngles)}` |");
        builder.AppendLine($"| Local Scale | `{V3(transform.localScale)}` |");
        builder.AppendLine();
        builder.AppendLine("#### 组件");
        builder.AppendLine();
        builder.AppendLine("| 组件 | 关键属性 |");
        builder.AppendLine("|---|---|");
        foreach (var component in gameObject.GetComponents<Component>())
        {
            if (component == null || component is Transform || component is CanvasRenderer)
            {
                continue;
            }
            builder.AppendLine($"| `{Escape(component.GetType().Name)}` | {Escape(DescribeComponent(component))} |");
        }
        builder.AppendLine();
        builder.AppendLine($"**人工调整入口：** {Escape(GetAdjustmentHint(gameObject))}");
    }

    private static string DescribeComponent(Component component)
    {
        switch (component)
        {
            case Image image:
                return $"Sprite={AssetPath(image.sprite)}; Type={image.type}; PreserveAspect={image.preserveAspect}; Raycast={image.raycastTarget}; Color={ColorValue(image.color)}";
            case Text text:
                return $"Text={Quote(text.text)}; Font={AssetPath(text.font)}; Size={text.fontSize}; Align={text.alignment}; Overflow={text.horizontalOverflow}/{text.verticalOverflow}; Raycast={text.raycastTarget}; Color={ColorValue(text.color)}";
            case Button button:
                return $"Interactable={button.interactable}; Transition={button.transition}; Target={ObjectPath(button.targetGraphic)}; PersistentEvents={button.onClick.GetPersistentEventCount()}";
            case Toggle toggle:
                return $"IsOn={toggle.isOn}; Interactable={toggle.interactable}; Transition={toggle.transition}; Graphic={ObjectPath(toggle.graphic)}; Target={ObjectPath(toggle.targetGraphic)}";
            case ScrollRect scroll:
                return $"Content={ObjectPath(scroll.content)}; Viewport={ObjectPath(scroll.viewport)}; Horizontal={scroll.horizontal}; Vertical={scroll.vertical}; Inertia={scroll.inertia}; Deceleration={F(scroll.decelerationRate)}";
            case CanvasGroup canvasGroup:
                return $"Alpha={F(canvasGroup.alpha)}; Interactable={canvasGroup.interactable}; BlocksRaycasts={canvasGroup.blocksRaycasts}; IgnoreParentGroups={canvasGroup.ignoreParentGroups}";
            case Mask mask:
                return $"ShowMaskGraphic={mask.showMaskGraphic}";
            case RectMask2D _:
                return "Rect 裁剪区域";
            case HorizontalLayoutGroup horizontal:
                return DescribeLayout(horizontal, $"Spacing={F(horizontal.spacing)}; ChildControl={horizontal.childControlWidth}/{horizontal.childControlHeight}; ChildForceExpand={horizontal.childForceExpandWidth}/{horizontal.childForceExpandHeight}");
            case VerticalLayoutGroup vertical:
                return DescribeLayout(vertical, $"Spacing={F(vertical.spacing)}; ChildControl={vertical.childControlWidth}/{vertical.childControlHeight}; ChildForceExpand={vertical.childForceExpandWidth}/{vertical.childForceExpandHeight}");
            case GridLayoutGroup grid:
                return DescribeLayout(grid, $"CellSize={V2(grid.cellSize)}; Spacing={V2(grid.spacing)}; Constraint={grid.constraint}/{grid.constraintCount}");
        }

        var type = component.GetType();
        if (type.FullName != null && type.FullName.Contains("TMPro", StringComparison.Ordinal))
        {
            return DescribeTmp(component);
        }

        return DescribeSerializedFields(component);
    }

    private static string DescribeLayout(LayoutGroup layout, string details)
    {
        var padding = layout.padding;
        return $"Padding={padding.left},{padding.right},{padding.top},{padding.bottom}; Alignment={layout.childAlignment}; {details}";
    }

    private static string DescribeTmp(Component component)
    {
        var type = component.GetType();
        var values = new List<string>();
        AddReflected(values, component, type, "text", true);
        AddReflected(values, component, type, "fontSize", false);
        AddReflected(values, component, type, "alignment", false);
        AddReflected(values, component, type, "raycastTarget", false);
        return string.Join("; ", values);
    }

    private static void AddReflected(ICollection<string> values, object target, Type type, string propertyName, bool quote)
    {
        var property = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
        if (property == null)
        {
            return;
        }
        var value = property.GetValue(target);
        values.Add($"{propertyName}={(quote ? Quote(value?.ToString()) : value)}");
    }

    private static string DescribeSerializedFields(Component component)
    {
        var values = new List<string>();
        try
        {
            var serialized = new SerializedObject(component);
            var iterator = serialized.GetIterator();
            var enterChildren = true;
            while (iterator.NextVisible(enterChildren) && values.Count < 16)
            {
                enterChildren = false;
                if (iterator.depth != 0 || iterator.name is "m_Script" or "m_GameObject" or "m_Enabled")
                {
                    continue;
                }
                values.Add($"{iterator.displayName}={SerializedValue(iterator)}");
            }
        }
        catch (Exception exception)
        {
            return $"属性读取失败：{exception.GetType().Name}";
        }
        return values.Count == 0 ? "无可编辑序列化字段" : string.Join("; ", values);
    }

    private static string SerializedValue(SerializedProperty property)
    {
        switch (property.propertyType)
        {
            case SerializedPropertyType.Integer: return property.intValue.ToString(CultureInfo.InvariantCulture);
            case SerializedPropertyType.Boolean: return property.boolValue.ToString();
            case SerializedPropertyType.Float: return F(property.floatValue);
            case SerializedPropertyType.String: return Quote(property.stringValue);
            case SerializedPropertyType.Color: return ColorValue(property.colorValue);
            case SerializedPropertyType.ObjectReference: return AssetPath(property.objectReferenceValue);
            case SerializedPropertyType.Enum: return property.enumDisplayNames.ElementAtOrDefault(property.enumValueIndex) ?? property.enumValueIndex.ToString(CultureInfo.InvariantCulture);
            case SerializedPropertyType.Vector2: return V2(property.vector2Value);
            case SerializedPropertyType.Vector3: return V3(property.vector3Value);
            case SerializedPropertyType.Rect: return property.rectValue.ToString();
            case SerializedPropertyType.Bounds: return property.boundsValue.ToString();
            case SerializedPropertyType.ArraySize: return property.intValue.ToString(CultureInfo.InvariantCulture);
            default: return property.propertyType.ToString();
        }
    }

    private static string GetAdjustmentHint(GameObject gameObject)
    {
        var hints = new List<string> { "布局改 `Rect Transform`" };
        if (gameObject.GetComponent<Image>() != null) hints.Add("图片改 `Image`（Sprite/Type/Color）");
        if (gameObject.GetComponent<Text>() != null || gameObject.GetComponents<Component>().Any(component => component != null && component.GetType().FullName?.Contains("TMPro", StringComparison.Ordinal) == true)) hints.Add("文字改文本组件（字体/字号/对齐/溢出）");
        if (gameObject.GetComponent<Selectable>() != null) hints.Add("交互改 `Selectable` 并做 EventSystem 局部验证");
        if (gameObject.GetComponent<ScrollRect>() != null) hints.Add("滚动改 `ScrollRect` 的 Content/Viewport/方向/惯性");
        if (gameObject.GetComponent<Mask>() != null || gameObject.GetComponent<RectMask2D>() != null) hints.Add("裁剪改 Mask/RectMask2D，确认子节点未越界");
        return string.Join("；", hints) + "。";
    }

    private static string GetHierarchyPath(Transform transform)
    {
        var names = new Stack<string>();
        for (var current = transform; current != null; current = current.parent)
        {
            names.Push(current.name);
        }
        return string.Join("/", names);
    }

    private static string ObjectPath(UnityEngine.Object value)
    {
        switch (value)
        {
            case Component component: return GetHierarchyPath(component.transform);
            case GameObject gameObject: return GetHierarchyPath(gameObject.transform);
            default: return AssetPath(value);
        }
    }

    private static string AssetPath(UnityEngine.Object value)
    {
        if (value == null) return "None";
        var path = AssetDatabase.GetAssetPath(value);
        return string.IsNullOrEmpty(path) ? value.name : path;
    }

    private static string Quote(string value)
    {
        if (string.IsNullOrEmpty(value)) return "\"\"";
        return "\"" + value.Replace("\r", "\\r").Replace("\n", "\\n") + "\"";
    }

    private static string Escape(string value)
    {
        return (value ?? string.Empty).Replace("|", "\\|").Replace("\r", "").Replace("\n", "<br>");
    }

    private static string V2(Vector2 value) => $"({F(value.x)}, {F(value.y)})";
    private static string V3(Vector3 value) => $"({F(value.x)}, {F(value.y)}, {F(value.z)})";
    private static string ColorValue(Color value) => $"RGBA({F(value.r)}, {F(value.g)}, {F(value.b)}, {F(value.a)})";
    private static string F(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
