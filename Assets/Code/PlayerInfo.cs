using UnityEngine;

namespace Code.Player
{
    [CreateAssetMenu(fileName = "PlayerMovementData", menuName = "Player/Movement Data")]
    public class PlayerInfo : ScriptableObject
    {
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5.5f;
        [field: SerializeField] public float JumpVelocity { get; private set; } = 8f;
        [field: SerializeField] public float JumpDuration { get; private set; } = 0.5f;
        [field: SerializeField] public float BaseGravityScale { get; private set; } = 3f;
        [field: SerializeField] public LayerMask GroundLayer { get; private set; }
    }
}