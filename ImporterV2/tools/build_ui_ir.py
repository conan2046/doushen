#!/usr/bin/env python3
import argparse
import json
from pathlib import Path


CLASS_COLORS = {
    "ccui.Button": "#e8684a",
    "ccui.ImageView": "#4f8cff",
    "ccui.Text": "#28a36a",
    "ccui.TextAtlas": "#8e69d8",
    "ccui.Layout": "#d6a23a",
    "ccui.ListView": "#c455a0",
    "ccui.ScrollView": "#c455a0",
    "cc.Sprite": "#4f8cff",
    "cc.Node": "#78818f",
}


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def write_json(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")


def safe_id(value):
    out = []
    for ch in value:
        if ch.isalnum():
            out.append(ch)
        else:
            out.append("_")
    return "".join(out).strip("_")


def class_color(class_name):
    if class_name in CLASS_COLORS:
        return CLASS_COLORS[class_name]
    for key, value in CLASS_COLORS.items():
        if key in class_name:
            return value
    return "#78818f"


def get_size(node):
    size = node.get("contentSize") or {}
    return float(size.get("w") or 0), float(size.get("h") or 0)


def get_vec(node, key):
    value = node.get(key) or {}
    return float(value.get("x") or 0), float(value.get("y") or 0)


def convert_node(node, parent_size, depth=0, index=0):
    w, h = get_size(node)
    x, y = get_vec(node, "position")
    ax, ay = get_vec(node, "anchor")
    parent_w, parent_h = parent_size

    left = x - ax * w
    bottom = y - ay * h
    top = parent_h - bottom - h

    converted = {
        "id": "",
        "name": node.get("name") or "",
        "path": node.get("path") or "",
        "className": node.get("className") or "cc.Node",
        "tag": int(node.get("tag") or -1),
        "localZOrder": int(node.get("localZOrder") or 0),
        "visible": bool(node.get("visible", True)),
        "depth": depth,
        "sourceIndex": index,
        "cocos": {
            "position": {"x": x, "y": y},
            "anchor": {"x": ax, "y": ay},
            "size": {"w": w, "h": h},
            "scale": {
                "x": float(node.get("scaleX") or 1),
                "y": float(node.get("scaleY") or 1),
            },
            "rotation": float(node.get("rotation") or 0),
            "opacity": int(node.get("opacity") if node.get("opacity") is not None else 255),
            "color": node.get("color") or {"r": 255, "g": 255, "b": 255},
        },
        "unityRect": {
            "anchorMin": {"x": 0, "y": 0},
            "anchorMax": {"x": 0, "y": 0},
            "pivot": {"x": ax, "y": ay},
            "anchoredPosition": {"x": x, "y": y},
            "sizeDelta": {"x": w, "y": h},
            "localScale": {
                "x": float(node.get("scaleX") or 1),
                "y": float(node.get("scaleY") or 1),
                "z": 1,
            },
            "localRotationEuler": {"x": 0, "y": 0, "z": -float(node.get("rotation") or 0)},
        },
        "htmlRect": {
            "left": left,
            "top": top,
            "bottom": bottom,
            "width": w,
            "height": h,
            "pivotX": ax * w,
            "pivotY": (1 - ay) * h,
        },
        "text": node.get("stringValue") or node.get("titleText") or "",
        "color": class_color(node.get("className") or ""),
        "children": [],
    }
    converted["id"] = safe_id(converted["path"]) or ("node_" + str(depth) + "_" + str(index))

    child_parent_size = (w if w > 0 else parent_w, h if h > 0 else parent_h)
    raw_children = node.get("children") or []
    ordered = sorted(enumerate(raw_children), key=lambda item: (int(item[1].get("localZOrder") or 0), item[0]))
    for child_index, child in ordered:
        converted["children"].append(convert_node(child, child_parent_size, depth + 1, child_index))
    return converted


def flatten(node, out):
    out.append(node)
    for child in node.get("children") or []:
        flatten(child, out)


def convert_dump(path):
    dump = read_json(path)
    root = dump["root"]
    root_w, root_h = get_size(root)
    converted_root = convert_node(root, (root_w, root_h))
    flat = []
    flatten(converted_root, flat)
    class_counts = {}
    zero_size = 0
    for node in flat:
        class_counts[node["className"]] = class_counts.get(node["className"], 0) + 1
        size = node["cocos"]["size"]
        if size["w"] == 0 or size["h"] == 0:
            zero_size += 1
    return {
        "source": dump.get("source"),
        "dumpFile": path.name,
        "rootSize": {"w": root_w, "h": root_h},
        "nodeCount": len(flat),
        "zeroSizeNodeCount": zero_size,
        "classCounts": class_counts,
        "root": converted_root,
    }


def build_html(documents):
    data = json.dumps(documents, ensure_ascii=False, separators=(",", ":"))
    return f"""<!doctype html>
<html lang=\"zh-CN\">
<head>
  <meta charset=\"utf-8\">
  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">
  <title>Cocos UI Layout Validation</title>
  <style>
    :root {{
      --bg: #111827;
      --panel: #182131;
      --panel2: #101722;
      --text: #ecf2ff;
      --muted: #9aa8bd;
      --line: #334155;
      --accent: #60a5fa;
      --warn: #f59e0b;
    }}
    * {{ box-sizing: border-box; }}
    body {{
      margin: 0;
      background: var(--bg);
      color: var(--text);
      font-family: "Microsoft YaHei", "Segoe UI", Arial, sans-serif;
    }}
    .app {{
      display: grid;
      grid-template-columns: minmax(260px, 320px) minmax(0, 1fr);
      min-height: 100vh;
    }}
    aside {{
      background: var(--panel);
      border-right: 1px solid var(--line);
      padding: 16px;
      overflow: auto;
    }}
    main {{
      padding: 16px;
      overflow: auto;
    }}
    h1 {{
      font-size: 18px;
      line-height: 1.3;
      margin: 0 0 14px;
      font-weight: 600;
    }}
    label, .label {{
      display: block;
      font-size: 12px;
      color: var(--muted);
      margin: 10px 0 6px;
    }}
    select, button {{
      width: 100%;
      background: var(--panel2);
      color: var(--text);
      border: 1px solid var(--line);
      padding: 8px 10px;
      border-radius: 6px;
    }}
    button {{
      cursor: pointer;
      margin-top: 8px;
    }}
    button.active {{
      border-color: var(--accent);
      color: var(--accent);
    }}
    .stats {{
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 8px;
      margin: 12px 0;
    }}
    .stat {{
      background: var(--panel2);
      border: 1px solid var(--line);
      padding: 8px;
      border-radius: 6px;
    }}
    .stat b {{
      display: block;
      font-size: 18px;
      font-weight: 600;
    }}
    .legend {{
      display: grid;
      gap: 6px;
      margin-top: 10px;
    }}
    .legend div {{
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 12px;
      color: var(--muted);
    }}
    .swatch {{
      width: 12px;
      height: 12px;
      border-radius: 3px;
      flex: 0 0 auto;
    }}
    .viewport-wrap {{
      width: 100%;
      overflow: auto;
      border: 1px solid var(--line);
      background:
        linear-gradient(90deg, rgba(255,255,255,.05) 1px, transparent 1px),
        linear-gradient(rgba(255,255,255,.05) 1px, transparent 1px),
        #07111f;
      background-size: 50px 50px;
      padding: 12px;
    }}
    .viewport {{
      position: relative;
      width: 1334px;
      height: 750px;
      transform-origin: top left;
      background: rgba(96, 165, 250, .04);
      border: 1px solid rgba(96, 165, 250, .55);
      overflow: visible;
    }}
    .node {{
      position: absolute;
      border: 1px solid currentColor;
      color: #78818f;
      background: color-mix(in srgb, currentColor 10%, transparent);
      overflow: visible;
      min-width: 3px;
      min-height: 3px;
    }}
    .node.hidden-node {{
      opacity: .32;
      border-style: dashed;
    }}
    .node.zero-node {{
      width: 8px !important;
      height: 8px !important;
      border-radius: 8px;
      background: var(--warn);
      color: var(--warn);
      z-index: 9999;
    }}
    .node.selected {{
      outline: 2px solid #facc15;
      outline-offset: 1px;
      z-index: 10000;
    }}
    .pivot {{
      position: absolute;
      width: 6px;
      height: 6px;
      margin-left: -3px;
      margin-top: -3px;
      border-radius: 6px;
      background: #facc15;
      pointer-events: none;
    }}
    .node-label {{
      position: absolute;
      left: 2px;
      top: -15px;
      max-width: 220px;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
      font-size: 11px;
      line-height: 13px;
      color: var(--text);
      background: rgba(15,23,42,.82);
      padding: 0 3px;
      pointer-events: none;
    }}
    .detail {{
      margin-top: 12px;
      background: var(--panel2);
      border: 1px solid var(--line);
      border-radius: 6px;
      padding: 10px;
      font-size: 12px;
      color: var(--muted);
      overflow-wrap: anywhere;
    }}
    .detail code {{
      color: var(--text);
    }}
    .tree {{
      max-height: 280px;
      overflow: auto;
      border: 1px solid var(--line);
      background: var(--panel2);
      border-radius: 6px;
      padding: 6px;
    }}
    .tree button {{
      text-align: left;
      border: 0;
      border-radius: 3px;
      padding: 3px 4px;
      margin: 0;
      background: transparent;
      color: var(--muted);
      font-size: 12px;
    }}
    .tree button:hover, .tree button.active {{
      color: var(--text);
      background: rgba(96,165,250,.14);
    }}
    @media (max-width: 900px) {{
      .app {{ grid-template-columns: 1fr; }}
      aside {{ border-right: 0; border-bottom: 1px solid var(--line); }}
    }}
  </style>
</head>
<body>
  <div class=\"app\">
    <aside>
      <h1>Cocos UI Layout Validation</h1>
      <label for=\"docSelect\">CSB</label>
      <select id=\"docSelect\"></select>
      <div class=\"stats\">
        <div class=\"stat\"><span class=\"label\">nodes</span><b id=\"nodeCount\">0</b></div>
        <div class=\"stat\"><span class=\"label\">zero size</span><b id=\"zeroCount\">0</b></div>
      </div>
      <button id=\"toggleLabel\" class=\"active\" type=\"button\">Show labels</button>
      <button id=\"toggleHidden\" class=\"active\" type=\"button\">Show hidden nodes</button>
      <div class=\"label\">Node tree</div>
      <div id=\"tree\" class=\"tree\"></div>
      <div class=\"label\">Class color</div>
      <div id=\"legend\" class=\"legend\"></div>
      <div id=\"detail\" class=\"detail\">Select a node.</div>
    </aside>
    <main>
      <div class=\"viewport-wrap\">
        <div id=\"viewport\" class=\"viewport\"></div>
      </div>
    </main>
  </div>
  <script>
    const docs = {data};
    const state = {{ index: 0, labels: true, hidden: true, selected: null }};
    const select = document.getElementById('docSelect');
    const viewport = document.getElementById('viewport');
    const tree = document.getElementById('tree');
    const detail = document.getElementById('detail');
    const legend = document.getElementById('legend');
    const nodeCount = document.getElementById('nodeCount');
    const zeroCount = document.getElementById('zeroCount');
    const btnLabel = document.getElementById('toggleLabel');
    const btnHidden = document.getElementById('toggleHidden');

    docs.forEach((doc, i) => {{
      const opt = document.createElement('option');
      opt.value = String(i);
      opt.textContent = doc.source;
      select.appendChild(opt);
    }});

    function flat(node, out = []) {{
      out.push(node);
      (node.children || []).forEach(child => flat(child, out));
      return out;
    }}

    function px(n) {{
      return (Math.round(n * 100) / 100) + 'px';
    }}

    function renderNode(node, parentEl) {{
      const r = node.htmlRect;
      const el = document.createElement('div');
      el.className = 'node';
      el.dataset.id = node.id;
      el.style.left = px(r.left);
      el.style.top = px(r.top);
      el.style.width = px(Math.max(r.width, 0));
      el.style.height = px(Math.max(r.height, 0));
      el.style.color = node.color;
      el.style.zIndex = String(node.localZOrder + 1000);
      if (!node.visible) el.classList.add('hidden-node');
      if (r.width === 0 || r.height === 0) el.classList.add('zero-node');
      if (!state.hidden && !node.visible) el.style.display = 'none';
      if (state.selected === node.id) el.classList.add('selected');
      el.addEventListener('click', ev => {{
        ev.stopPropagation();
        state.selected = node.id;
        render();
        showDetail(node);
      }});
      const pivot = document.createElement('div');
      pivot.className = 'pivot';
      pivot.style.left = px(r.pivotX);
      pivot.style.top = px(r.pivotY);
      el.appendChild(pivot);
      if (state.labels) {{
        const lab = document.createElement('div');
        lab.className = 'node-label';
        lab.textContent = node.name + ' · ' + node.className;
        el.appendChild(lab);
      }}
      parentEl.appendChild(el);
      (node.children || []).forEach(child => renderNode(child, el));
    }}

    function renderTreeNode(node, wrap) {{
      const btn = document.createElement('button');
      btn.type = 'button';
      btn.style.paddingLeft = (node.depth * 12 + 4) + 'px';
      btn.textContent = node.name + ' · z' + node.localZOrder;
      if (state.selected === node.id) btn.classList.add('active');
      btn.addEventListener('click', () => {{
        state.selected = node.id;
        showDetail(node);
        render();
      }});
      wrap.appendChild(btn);
      (node.children || []).forEach(child => renderTreeNode(child, wrap));
    }}

    function showDetail(node) {{
      const c = node.cocos;
      const u = node.unityRect;
      detail.innerHTML =
        '<div><code>' + node.path + '</code></div>' +
        '<div>class: <code>' + node.className + '</code> tag: <code>' + node.tag + '</code> z: <code>' + node.localZOrder + '</code></div>' +
        '<div>cocos pos: <code>(' + c.position.x + ', ' + c.position.y + ')</code> anchor: <code>(' + c.anchor.x + ', ' + c.anchor.y + ')</code> size: <code>(' + c.size.w + ', ' + c.size.h + ')</code></div>' +
        '<div>unity anchoredPosition: <code>(' + u.anchoredPosition.x + ', ' + u.anchoredPosition.y + ')</code> pivot: <code>(' + u.pivot.x + ', ' + u.pivot.y + ')</code> sizeDelta: <code>(' + u.sizeDelta.x + ', ' + u.sizeDelta.y + ')</code></div>';
    }}

    function renderLegend(doc) {{
      legend.innerHTML = '';
      Object.entries(doc.classCounts).sort((a, b) => b[1] - a[1]).forEach(([cls, count]) => {{
        const row = document.createElement('div');
        const sw = document.createElement('span');
        sw.className = 'swatch';
        const sample = flat(doc.root).find(n => n.className === cls);
        sw.style.background = sample ? sample.color : '#78818f';
        row.appendChild(sw);
        row.append(cls + ' × ' + count);
        legend.appendChild(row);
      }});
    }}

    function render() {{
      const doc = docs[state.index];
      viewport.style.width = px(doc.rootSize.w);
      viewport.style.height = px(doc.rootSize.h);
      viewport.innerHTML = '';
      tree.innerHTML = '';
      nodeCount.textContent = doc.nodeCount;
      zeroCount.textContent = doc.zeroSizeNodeCount;
      renderNode(doc.root, viewport);
      renderTreeNode(doc.root, tree);
      renderLegend(doc);
      if (!state.selected) showDetail(doc.root);
    }}

    select.addEventListener('change', () => {{
      state.index = Number(select.value);
      state.selected = null;
      render();
    }});
    btnLabel.addEventListener('click', () => {{
      state.labels = !state.labels;
      btnLabel.classList.toggle('active', state.labels);
      render();
    }});
    btnHidden.addEventListener('click', () => {{
      state.hidden = !state.hidden;
      btnHidden.classList.toggle('active', state.hidden);
      render();
    }});
    viewport.addEventListener('click', () => {{
      state.selected = null;
      render();
    }});
    render();
  </script>
</body>
</html>
"""


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dump-dir", default="unity_game/Generated/CocosUi/Dumps")
    ap.add_argument("--out-ir", default="unity_game/Generated/CocosUi/Ir")
    ap.add_argument("--out-html", default="unity_game/Generated/CocosUi/preview/ui_layout_validation.html")
    args = ap.parse_args()

    cwd = Path.cwd()
    dump_dir = (cwd / args.dump_dir).resolve()
    out_ir = (cwd / args.out_ir).resolve()
    out_html = (cwd / args.out_html).resolve()

    documents = []
    out_ir.mkdir(parents=True, exist_ok=True)
    for old_ir in out_ir.glob("*.ir.json"):
        old_ir.unlink()
    for path in sorted(dump_dir.glob("ui_dump_*.json")):
        doc = convert_dump(path)
        documents.append(doc)
        write_json(out_ir / (path.stem + ".ir.json"), doc)

    if not documents:
        raise SystemExit("no dump json found: " + str(dump_dir))

    out_html.parent.mkdir(parents=True, exist_ok=True)
    out_html.write_text(build_html(documents), encoding="utf-8")
    print("wrote", out_ir)
    print("wrote", out_html)


if __name__ == "__main__":
    main()
