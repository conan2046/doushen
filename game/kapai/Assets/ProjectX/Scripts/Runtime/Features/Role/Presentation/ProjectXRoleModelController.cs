using System;
using System.Linq;
using UnityEngine;

namespace ProjectX.Migration
{
    /// <summary>
    /// RoleNode 挂点的动态角色模型控制器。
    /// RoleWindow 预制体不保存任何默认角色；每次打开时读取当前主角真实运行数据并实例化，
    /// 关闭窗口立即销毁，防止展示模型与地图主角数据脱节。
    /// </summary>
    public sealed class ProjectXRoleModelController : MonoBehaviour
    {
        [SerializeField] private GameObject modelPrefab;
        [SerializeField] private RectTransform modelAnchor;
        private CocosModelAniPlayer model;

        public void Configure(GameObject prefab, RectTransform anchor)
        {
            modelPrefab = prefab;
            modelAnchor = anchor;
        }

        public void CreateFromCurrentCharacter()
        {
            DestroyModel();
            if (modelPrefab == null || modelAnchor == null)
                throw new InvalidOperationException("RoleWindow role-model prefab or anchor is missing.");
            CocosMainCharacterController current = FindObjectsOfType<CocosMainCharacterController>(true)
                .FirstOrDefault(value => value != null && value.gameObject.scene.IsValid());
            CocosMainCharacterData character = current?.Character;
            if (character == null)
                throw new InvalidOperationException("RoleWindow current main-character data is unavailable.");

            GameObject instance = Instantiate(modelPrefab, modelAnchor, false);
            instance.name = "RoleModel_Runtime";
            model = instance.GetComponent<CocosModelAniPlayer>();
            if (model == null)
                throw new InvalidOperationException("RoleWindow role-model prefab has no CocosModelAniPlayer.");
            if (!model.Configure(character.professional, character.mountId, character.wingId,
                    character.artifactId, CocosModelFace.Down, false, character.weaponEffectId))
                throw new InvalidOperationException("RoleWindow current role model failed: " + model.LoadError);
        }

        /// <summary>按原 ModelAniNode:create/InitAni 参数刷新窗口唯一模型，并同步地图唯一主角武器表现。</summary>
        public void CreateFromLuaArguments(object[] arguments)
        {
            CocosMainCharacterController current = FindObjectsOfType<CocosMainCharacterController>(true)
                .FirstOrDefault(value => value != null && value.gameObject.scene.IsValid());
            CocosMainCharacterData character = current?.Character;
            if (character == null) throw new InvalidOperationException("RoleWindow current main-character data is unavailable.");
            int weaponEffect = arguments != null && arguments.Length > 3
                ? Mathf.Max(0, Convert.ToInt32(arguments[3]))
                : character.weaponEffectId;
            character.weaponEffectId = weaponEffect;
            CocosModelFace face = current.Model != null ? current.Model.Face : CocosModelFace.Down;
            bool running = current.Model != null && current.Model.IsRunning;
            if (current != null && !current.Configure(character, face, running))
                throw new InvalidOperationException("Main-world role weapon refresh failed.");
            CreateFromCurrentCharacter();
        }

        public void DestroyModel()
        {
            if (model == null) return;
            model.gameObject.SetActive(false);
            Destroy(model.gameObject);
            model = null;
        }
    }
}
