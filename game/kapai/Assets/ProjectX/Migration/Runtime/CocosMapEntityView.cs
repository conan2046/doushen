using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public enum CocosMapEntityKind
    {
        Npc,
        Monster
    }

    public sealed class CocosMapEntityView : MonoBehaviour
    {
        private static readonly int[] MonsterFaceActions = { 0, 1, 0, 4, 3, 2, 3, 4 };
        private static readonly bool[] MonsterFaceFlips = { false, false, true, true, true, false, false, false };
        private static readonly int[] NpcFaceActions = { 0, 0, 0, 0, 1, 1, 1, 0 };
        private static readonly bool[] NpcFaceFlips = { false, true, true, true, true, false, false, false };

        [SerializeField] private CocosMapEntityKind kind;
        [SerializeField] private int instanceId;
        [SerializeField] private int templateId;
        [SerializeField] private int mapId;
        [SerializeField] private int pictureId;
        [SerializeField] private int entityType;
        [SerializeField] private int colorType;
        [SerializeField] private string displayName;
        [SerializeField] private CocosModelFace face;
        [SerializeField] private bool moving;
        [SerializeField] private float movementSpeed = 100f;
        [SerializeField] private Vector2 requestedSpawn;
        [SerializeField] private Vector2 effectiveSpawn;
        [SerializeField] private CocosMapCollisionGrid collisionGrid;
        [SerializeField] private RectTransform movementRoot;
        [SerializeField] private CocosAniPlayer animationPlayer;
        [SerializeField] private CocosAniPlayer npcEffectPlayer;
        [SerializeField] private Text nameLabel;

        public CocosMapEntityKind Kind => kind;
        public int ConfigId => instanceId;
        public int InstanceId => instanceId;
        public int TemplateId => templateId;
        public int MapId => mapId;
        public int PictureId => pictureId;
        public string DisplayName => displayName;
        public CocosModelFace Face => face;
        public bool IsMoving => moving;
        public float MovementSpeed => movementSpeed;
        public Vector2 RequestedSpawn => requestedSpawn;
        public Vector2 EffectiveSpawn => effectiveSpawn;
        public CocosAniPlayer AnimationPlayer => animationPlayer;
        public CocosAniPlayer NpcEffectPlayer => npcEffectPlayer;
        public int ExpectedActionIndex => ResolveActionIndex();
        public bool ExpectedFlipX => ResolveFlipX();

        private void Awake()
        {
            EnsureVisuals();
            if (nameLabel != null && nameLabel.font == null)
                nameLabel.font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimSun", "Arial" }, 22);
        }

        public bool ConfigureNpc(CocosMapNpcProfile profile, CocosMapCollisionGrid grid)
        {
            kind = CocosMapEntityKind.Npc;
            instanceId = profile.instanceId;
            templateId = profile.templateId;
            mapId = profile.mapId;
            pictureId = profile.pictureId;
            entityType = profile.type;
            colorType = profile.colorType;
            displayName = profile.displayName;
            face = (CocosModelFace)Mathf.Clamp(profile.face, 0, 7);
            moving = false;
            movementSpeed = 0f;
            requestedSpawn = profile.requestedSpawn;
            return ConfigureCommon(grid);
        }

        public bool ConfigureMonster(CocosMapMonsterProfile profile, CocosMapCollisionGrid grid)
        {
            kind = CocosMapEntityKind.Monster;
            instanceId = unchecked((int)profile.instanceId);
            templateId = unchecked((int)profile.monsterId);
            mapId = profile.mapId;
            pictureId = profile.pictureId;
            entityType = profile.type;
            colorType = 0;
            displayName = profile.displayName;
            face = (CocosModelFace)Mathf.Clamp(profile.face, 0, 7);
            moving = false;
            movementSpeed = Mathf.Max(0f, profile.movementSpeed);
            requestedSpawn = profile.requestedSpawn;
            return ConfigureCommon(grid);
        }

        public bool SetFace(CocosModelFace value)
        {
            face = value;
            return ReloadAnimation(false);
        }

        public bool SetMoving(bool value)
        {
            if (kind != CocosMapEntityKind.Monster) value = false;
            if (moving == value && animationPlayer != null && animationPlayer.IsLoaded) return true;
            moving = value;
            return ReloadAnimation(true);
        }

        public bool Step(Vector2 cocosDirection, float deltaTime)
        {
            if (kind != CocosMapEntityKind.Monster || movementRoot == null || collisionGrid == null) return false;
            Vector2 direction = CocosMapCharacterMotor.QuantizeInput(cocosDirection);
            if (direction == Vector2.zero || deltaTime <= 0f || movementSpeed <= 0f)
            {
                SetMoving(false);
                return false;
            }

            SetFace(CocosMapCharacterMotor.FaceFromDirection(direction));
            SetMoving(true);
            Vector2 before = movementRoot.anchoredPosition;
            movementRoot.anchoredPosition = collisionGrid.ResolveMovement(before, direction.normalized * movementSpeed * deltaTime);
            return Vector2.Distance(before, movementRoot.anchoredPosition) > 0.001f;
        }

        private bool ConfigureCommon(CocosMapCollisionGrid grid)
        {
            collisionGrid = grid;
            movementRoot = transform as RectTransform;
            if (collisionGrid == null || movementRoot == null) return false;
            // Cocos places received NPC/monster instances at the exact protocol coordinate.
            // Collision constrains later monster movement, not the initial visual placement.
            effectiveSpawn = requestedSpawn;
            movementRoot.anchoredPosition = collisionGrid.CocosToVisual(effectiveSpawn);
            EnsureVisuals();
            if (nameLabel != null)
            {
                nameLabel.text = displayName;
                nameLabel.color = ResolveNameColor();
            }
            CocosMapDepthItem depth = GetComponent<CocosMapDepthItem>();
            if (depth == null) depth = gameObject.AddComponent<CocosMapDepthItem>();
            depth.Configure(collisionGrid);
            return ReloadAnimation(true);
        }

        private bool ReloadAnimation(bool restart)
        {
            EnsureVisuals();
            string path = ResolveAnimationPath();
            int action = ResolveActionIndex();
            bool loaded = animationPlayer.ConfigureAndLoad(path, action, true);
            Vector3 scale = animationPlayer.transform.localScale;
            animationPlayer.transform.localScale = new Vector3(ExpectedFlipX ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x), Mathf.Abs(scale.y), 1f);
            if (restart && loaded) animationPlayer.SetAction(action, true);
            bool effectLoaded = true;
            if (kind == CocosMapEntityKind.Npc && entityType == 0 && pictureId >= 50)
            {
                EnsureNpcEffect();
                effectLoaded = npcEffectPlayer != null && npcEffectPlayer.ConfigureAndLoad("NPC/NPCEffectAni", 0, true);
            }
            else if (npcEffectPlayer != null)
            {
                npcEffectPlayer.gameObject.SetActive(false);
            }
            return loaded && effectLoaded;
        }

        public void PreparePrefabVisuals()
        {
            kind = CocosMapEntityKind.Npc;
            EnsureVisuals();
            EnsureNpcEffect();
            if (npcEffectPlayer != null) npcEffectPlayer.gameObject.SetActive(false);
        }

        private string ResolveAnimationPath()
        {
            if (kind == CocosMapEntityKind.Monster || entityType == 2)
                return "Monster/btm" + pictureId + (moving ? "_pb" : "_zd");
            int action = NpcFaceActions[(int)face];
            return pictureId < 50 ? "NPC/NPC" + pictureId + "_" + (action + 1) : "NPC/NPC" + pictureId;
        }

        private int ResolveActionIndex()
        {
            if (kind == CocosMapEntityKind.Monster || entityType == 2) return MonsterFaceActions[(int)face];
            return pictureId < 50 ? 0 : 0;
        }

        private bool ResolveFlipX()
        {
            if (kind == CocosMapEntityKind.Monster || entityType == 2) return MonsterFaceFlips[(int)face];
            return pictureId < 50 && NpcFaceFlips[(int)face];
        }

        private Color ResolveNameColor()
        {
            if (kind == CocosMapEntityKind.Monster) return new Color(1f, 0.55f, 0.45f);
            switch (colorType)
            {
                case 1: return new Color(1f, 0.35f, 0.35f);
                case 2: return new Color(0.75f, 0.45f, 1f);
                case 3: return new Color(1f, 0.65f, 0.2f);
                default: return new Color(0.4f, 1f, 0.45f);
            }
        }

        private void EnsureNpcEffect()
        {
            if (npcEffectPlayer != null)
            {
                npcEffectPlayer.gameObject.SetActive(true);
                return;
            }
            Transform existing = transform.Find("NpcEffect");
            GameObject child = existing != null ? existing.gameObject : new GameObject("NpcEffect", typeof(RectTransform), typeof(CocosAniPlayer));
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.SetParent(transform, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = Vector2.zero;
            npcEffectPlayer = child.GetComponent<CocosAniPlayer>();
        }

        private void EnsureVisuals()
        {
            if (movementRoot == null) movementRoot = transform as RectTransform;
            if (animationPlayer == null)
            {
                Transform existing = transform.Find("Animation");
                GameObject child = existing != null ? existing.gameObject : new GameObject("Animation", typeof(RectTransform), typeof(CocosAniPlayer));
                RectTransform rect = child.GetComponent<RectTransform>();
                rect.SetParent(transform, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
                rect.sizeDelta = Vector2.zero;
                animationPlayer = child.GetComponent<CocosAniPlayer>();
            }
            if (nameLabel == null)
            {
                Transform existing = transform.Find("Name");
                GameObject child = existing != null ? existing.gameObject : new GameObject("Name", typeof(RectTransform), typeof(Text));
                RectTransform rect = child.GetComponent<RectTransform>();
                rect.SetParent(transform, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
                rect.anchoredPosition = new Vector2(0f, -28f);
                rect.sizeDelta = new Vector2(260f, 34f);
                nameLabel = child.GetComponent<Text>();
                nameLabel.alignment = TextAnchor.MiddleCenter;
                nameLabel.fontSize = 22;
                nameLabel.color = kind == CocosMapEntityKind.Npc ? new Color(0.4f, 1f, 0.45f) : new Color(1f, 0.55f, 0.45f);
                nameLabel.raycastTarget = false;
                Shadow shadow = child.GetComponent<Shadow>();
                if (shadow == null) shadow = child.AddComponent<Shadow>();
                shadow.effectColor = Color.black;
                shadow.effectDistance = new Vector2(1f, -1f);
            }
            if (nameLabel != null && nameLabel.font == null)
                nameLabel.font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimSun", "Arial" }, 22);
        }
    }
}
