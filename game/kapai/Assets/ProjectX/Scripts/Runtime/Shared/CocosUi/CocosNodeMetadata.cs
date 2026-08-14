using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosNodeMetadata : MonoBehaviour
    {
        public string path;
        public string className;
        public new int tag;
        public int actionTag;
        public int localZOrder;
    }
}
