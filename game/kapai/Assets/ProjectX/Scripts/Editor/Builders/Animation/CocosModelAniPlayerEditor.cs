using ProjectX.Migration;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    [CustomEditor(typeof(CocosModelAniPlayer))]
    public sealed class CocosModelAniPlayerEditor : UnityEditor.Editor
    {
        [MenuItem("ProjectX/Cocos ANI/Open Composite Source Preview")]
        private static void OpenCompositeSourcePreview()
        {
            const string path = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/HeroRideWingArtifactSample.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                EditorUtility.DisplayDialog("组合动画预览", "请先执行 Build Composite Model Sample。", "确定");
                return;
            }
            UnityEditor.SceneManagement.PrefabStage stage =
                UnityEditor.SceneManagement.PrefabStageUtility.OpenPrefab(path);
            CocosModelAniPlayer player = stage.prefabContentsRoot.GetComponentInChildren<CocosModelAniPlayer>(true);
            if (player == null) return;
            player.Configure(player.Professional, player.MountId, player.WingId, player.ArtifactId, CocosModelFace.Left, false);
            Selection.activeGameObject = player.gameObject;
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawDefaultInspector();
            serializedObject.ApplyModifiedProperties();

            CocosModelAniPlayer player = (CocosModelAniPlayer)target;
            EditorGUILayout.Space(10f);
            EditorGUILayout.LabelField("原 Cocos 数据驱动预览", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "位置由 ANI 帧坐标控制；Body/Wing/Ride 共享原点，不能在此保存人工偏移。" +
                "层级按 ModelAni 的面向 ZOrder 自动切换。AniModule 是 PNG 图集裁剪帧，已隐藏。",
                MessageType.Info);

            if (GUILayout.Button("重新加载原始动画"))
            {
                player.Configure(player.Professional, player.MountId, player.WingId, player.ArtifactId, player.Face, false);
                EditorUtility.SetDirty(player);
            }

            CocosModelFace selectedFace = (CocosModelFace)EditorGUILayout.EnumPopup("预览朝向", player.Face);
            if (selectedFace != player.Face)
            {
                player.SetFace(selectedFace);
                EditorUtility.SetDirty(player);
            }

            EditorGUILayout.LabelField("Body ZOrder", player.BodyZOrder.ToString());
            EditorGUILayout.LabelField("Wing ZOrder", player.WingZOrder.ToString());
            EditorGUILayout.LabelField("Body/Wing 原点", "(0, 0)");
            EditorGUILayout.LabelField("Body ANI", player.BodyLayer != null ? player.BodyLayer.ResourcePath : "-");
            EditorGUILayout.LabelField("Wing ANI", player.WingLayer != null ? player.WingLayer.ResourcePath : "-");
        }
    }
}
