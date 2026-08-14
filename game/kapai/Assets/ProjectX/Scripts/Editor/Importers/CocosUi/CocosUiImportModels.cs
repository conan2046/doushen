using System;
using System.Collections.Generic;

namespace ProjectX.Migration.Editor
{
    [Serializable]
    public sealed class CocosUiDump
    {
        public string source;
        public CocosUiNode root;
    }

    [Serializable]
    public sealed class CocosUiNode
    {
        public string name;
        public string path;
        public string className;
        public int tag;
        public int localZOrder;
        public bool visible = true;
        public CocosVec2 position;
        public CocosVec2 anchor;
        public CocosSize contentSize;
        public float scaleX = 1f;
        public float scaleY = 1f;
        public float rotation;
        public int opacity = 255;
        public CocosColor color;
        public bool touchEnabled;
        public bool bright = true;
        public string titleText;
        public string stringValue;
        public CocosNodeResources resources;
        public List<CocosUiNode> children;
    }

    [Serializable]
    public sealed class CocosNodeResources
    {
        public string texture;
        public bool scale9Enabled;
        public CocosRect capInsets;
        public CocosRendererResource renderer;
        public CocosRendererResource normal;
        public CocosRendererResource pressed;
        public CocosRendererResource disabled;
        public CocosRect normalCapInsets;
        public CocosRect pressedCapInsets;
        public CocosRect disabledCapInsets;
    }

    [Serializable]
    public sealed class CocosRendererResource
    {
        public string className;
        public string texture;
        public CocosSize contentSize;
        public CocosSpriteFrame spriteFrame;
    }

    [Serializable]
    public sealed class CocosSpriteFrame
    {
        public CocosRect rect;
        public CocosSize originalSize;
        public CocosVec2 offset;
        public bool rotated;
        public string texture;
    }

    [Serializable] public struct CocosVec2 { public float x; public float y; }
    [Serializable] public struct CocosSize { public float w; public float h; }
    [Serializable] public struct CocosRect { public float x; public float y; public float w; public float h; }
    [Serializable] public struct CocosColor { public int r; public int g; public int b; }
}
