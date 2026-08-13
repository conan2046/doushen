-- Dump a CSB runtime node tree from Cocos2d-x Lua.
-- Copy this file into the game Lua search path when runtime dumping is needed.

local M = {}

local function escape_json_string(s)
    s = tostring(s or "")
    s = string.gsub(s, "\\", "\\\\")
    s = string.gsub(s, "\"", "\\\"")
    s = string.gsub(s, "\b", "\\b")
    s = string.gsub(s, "\f", "\\f")
    s = string.gsub(s, "\n", "\\n")
    s = string.gsub(s, "\r", "\\r")
    s = string.gsub(s, "\t", "\\t")
    return "\"" .. s .. "\""
end

local function is_array(t)
    local n = 0
    for k, _ in pairs(t) do
        if type(k) ~= "number" then
            return false
        end
        if k > n then
            n = k
        end
    end
    for i = 1, n do
        if t[i] == nil then
            return false
        end
    end
    return true
end

local function to_json(v)
    local tv = type(v)
    if tv == "nil" then
        return "null"
    elseif tv == "boolean" then
        return v and "true" or "false"
    elseif tv == "number" then
        return tostring(v)
    elseif tv == "string" then
        return escape_json_string(v)
    elseif tv == "table" then
        local out = {}
        if is_array(v) then
            for i = 1, #v do
                out[#out + 1] = to_json(v[i])
            end
            return "[" .. table.concat(out, ",") .. "]"
        end
        for k, val in pairs(v) do
            out[#out + 1] = escape_json_string(k) .. ":" .. to_json(val)
        end
        table.sort(out)
        return "{" .. table.concat(out, ",") .. "}"
    end
    return "null"
end

local function call0(obj, name, fallback)
    local fn = obj[name]
    if type(fn) ~= "function" then
        return fallback
    end
    local ok, value = pcall(fn, obj)
    if ok then
        return value
    end
    return fallback
end

local function vec2(v)
    if not v then
        return { x = 0, y = 0 }
    end
    if type(v) == "number" then
        return { x = v, y = 0 }
    end
    return { x = v.x or 0, y = v.y or 0 }
end

local function size2(v)
    if not v then
        return { w = 0, h = 0 }
    end
    return { w = v.width or 0, h = v.height or 0 }
end

local function color3(v)
    if not v then
        return { r = 255, g = 255, b = 255 }
    end
    return { r = v.r or 255, g = v.g or 255, b = v.b or 255 }
end

local function call_vec2(obj, name)
    local fn = obj[name]
    if type(fn) ~= "function" then
        return { x = 0, y = 0 }
    end
    local ok, a, b = pcall(fn, obj)
    if not ok then
        return { x = 0, y = 0 }
    end
    if type(a) == "number" then
        return { x = a, y = b or 0 }
    end
    return vec2(a)
end

local function class_name(node)
    if tolua and tolua.type then
        local ok, value = pcall(tolua.type, node)
        if ok and value then
            return value
        end
    end
    return "cc.Node"
end

local function dump_node(node, path)
    local name = call0(node, "getName", "")
    if name == nil or name == "" then
        name = "<unnamed>"
    end
    local node_path = path == "" and name or (path .. "/" .. name)
    local children = {}
    local raw_children = call0(node, "getChildren", {})
    if raw_children then
        for _, child in ipairs(raw_children) do
            children[#children + 1] = dump_node(child, node_path)
        end
    end

    return {
        name = name,
        path = node_path,
        className = class_name(node),
        tag = call0(node, "getTag", -1),
        localZOrder = call0(node, "getLocalZOrder", 0),
        visible = call0(node, "isVisible", true),
        position = call_vec2(node, "getPosition"),
        anchor = call_vec2(node, "getAnchorPoint"),
        contentSize = size2(call0(node, "getContentSize", nil)),
        scaleX = call0(node, "getScaleX", 1),
        scaleY = call0(node, "getScaleY", 1),
        rotation = call0(node, "getRotation", 0),
        opacity = call0(node, "getOpacity", 255),
        color = color3(call0(node, "getColor", nil)),
        touchEnabled = call0(node, "isTouchEnabled", false),
        bright = call0(node, "isBright", true),
        titleText = call0(node, "getTitleText", nil),
        stringValue = call0(node, "getString", nil),
        children = children,
    }
end

function M.dump_csb(csb_path)
    local root = cc.CSLoader:createNode(csb_path)
    return {
        source = csb_path,
        root = dump_node(root, ""),
    }
end

function M.dump_csb_json(csb_path)
    return to_json(M.dump_csb(csb_path))
end

return M
