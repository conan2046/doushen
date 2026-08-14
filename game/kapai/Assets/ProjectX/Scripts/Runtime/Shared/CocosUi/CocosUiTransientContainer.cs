using UnityEngine;

namespace ProjectX.Migration
{
    /// <summary>
    /// Compatibility-only parent for source-created Cocos containers such as
    /// cc.TableViewCell. It deliberately has no CocosNodeMetadata, so original
    /// hierarchy lookup can never expose it as a migrated source node.
    /// </summary>
    public sealed class CocosUiTransientContainer : MonoBehaviour
    {
        [SerializeField] private CocosUiCompatibilityRuntime owner;
        [SerializeField] private string cocosTypeName;

        public string CocosTypeName => cocosTypeName;

        public void Initialize(CocosUiCompatibilityRuntime runtime, string sourceTypeName)
        {
            owner = runtime;
            cocosTypeName = sourceTypeName;
        }

        public bool IsOwnedBy(CocosUiCompatibilityRuntime runtime)
        {
            return owner == runtime;
        }
    }
}
