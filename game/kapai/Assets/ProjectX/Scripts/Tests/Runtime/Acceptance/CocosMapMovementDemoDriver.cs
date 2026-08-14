using UnityEngine;

namespace ProjectX.Migration
{
    public sealed class CocosMapMovementDemoDriver : MonoBehaviour
    {
        private static readonly Vector2[] Directions =
        {
            new Vector2(1f, -1f), Vector2.down, new Vector2(-1f, -1f), Vector2.left,
            new Vector2(-1f, 1f), Vector2.up, new Vector2(1f, 1f), Vector2.right
        };

        [SerializeField] private CocosMapCharacterMotor motor;
        [SerializeField] private float movingSeconds = 0.65f;
        [SerializeField] private float idleSeconds = 0.2f;
        [SerializeField] private int directionIndex = 7;
        private float elapsed;

        public void Configure(CocosMapCharacterMotor valueMotor)
        {
            motor = valueMotor;
        }

        private void Update()
        {
            if (motor == null) return;
            Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (keyboard != Vector2.zero)
            {
                elapsed = 0f;
                return;
            }
            elapsed += Time.deltaTime;
            bool idle = elapsed >= movingSeconds;
            motor.Step(idle ? Vector2.zero : Directions[directionIndex], Time.deltaTime);
            if (elapsed >= movingSeconds + idleSeconds)
            {
                elapsed = 0f;
                directionIndex = (directionIndex + 1) % Directions.Length;
            }
        }
    }
}
