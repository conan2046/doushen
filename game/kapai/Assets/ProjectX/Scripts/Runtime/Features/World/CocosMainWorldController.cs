using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosMainWorldController : MonoBehaviour
    {
        [SerializeField] private CocosCharacterProfileProvider profileProvider;
        [SerializeField] private CocosMapCollisionGrid collisionGrid;
        [SerializeField] private CocosMainCharacterController character;
        [SerializeField] private CocosMapCharacterMotor motor;
        [SerializeField] private CocosMapCameraFollow cameraFollow;
        [SerializeField] private RectTransform playerRoot;
        [SerializeField] private Vector2 requestedSpawn;
        [SerializeField] private Vector2 effectiveSpawn;

        private bool initialized;

        public CocosCharacterProfileProvider ProfileProvider => profileProvider;
        public CocosMapCollisionGrid CollisionGrid => collisionGrid;
        public CocosMainCharacterController Character => character;
        public CocosMapCharacterMotor Motor => motor;
        public Vector2 RequestedSpawn => requestedSpawn;
        public Vector2 EffectiveSpawn => effectiveSpawn;

        public void Configure(CocosCharacterProfileProvider valueProvider, CocosMapCollisionGrid valueCollisionGrid,
            CocosMainCharacterController valueCharacter, CocosMapCharacterMotor valueMotor,
            CocosMapCameraFollow valueCameraFollow, RectTransform valuePlayerRoot)
        {
            if (profileProvider != null) profileProvider.ProfileChanged -= ApplyProfile;
            profileProvider = valueProvider;
            collisionGrid = valueCollisionGrid;
            character = valueCharacter;
            motor = valueMotor;
            cameraFollow = valueCameraFollow;
            playerRoot = valuePlayerRoot;
            initialized = false;
        }

        private void Awake()
        {
            if (!initialized) Initialize();
        }

        private void OnDestroy()
        {
            if (profileProvider != null) profileProvider.ProfileChanged -= ApplyProfile;
        }

        public bool Initialize()
        {
            if (profileProvider == null || collisionGrid == null || character == null || motor == null || playerRoot == null) return false;
            collisionGrid.Initialize();
            if (!profileProvider.IsLoaded && !profileProvider.Reload()) return false;
            profileProvider.ProfileChanged -= ApplyProfile;
            profileProvider.ProfileChanged += ApplyProfile;
            ApplyProfile(profileProvider.Current);
            initialized = true;
            return character.Model != null && character.Model.IsLoaded && collisionGrid.IsLoaded;
        }

        public void ApplyAppearance(int weaponEffectId, int mountId, int wingId, int artifactId)
        {
            if (profileProvider != null) profileProvider.ApplyAppearance(weaponEffectId, mountId, wingId, artifactId);
        }

        private void ApplyProfile(CocosUnityCharacterProfile profile)
        {
            if (profile == null) return;
            CocosModelFace face = character.Model != null ? character.Model.Face : profile.spawnFace;
            bool running = character.Model != null && character.Model.IsRunning;
            if (!character.Configure(profile.ToCharacterData(), face, running)) return;

            if (!initialized)
            {
                requestedSpawn = profile.requestedSpawn;
                effectiveSpawn = collisionGrid.FindNearestWalkableCocosPosition(requestedSpawn);
                playerRoot.anchoredPosition = collisionGrid.CocosToVisual(effectiveSpawn);
                motor.Configure(character, playerRoot, 220f, Vector2.zero, true);
                motor.ConfigureCollision(collisionGrid);
                if (cameraFollow != null) cameraFollow.SnapNow();
            }
        }
    }
}
