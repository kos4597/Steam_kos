using UnityEngine;
using UnityEngine.Serialization;

namespace Player
{
    [CreateAssetMenu(fileName = "PlayerStatSO", menuName = "Steam_kos/Player/Player Stat")]
    public class PlayerStatSO : ScriptableObject
    {
        [Header("Move")]
        [SerializeField] private float m_moveSpeed = 5f;
        [SerializeField] private float m_skinWidth = 0.02f;

        [Header("Jump")]
        [SerializeField] private float m_jumpForce = 8f;
        [SerializeField] private float m_jumpCutMultiplier = 0.5f;
        [SerializeField] private float m_coyoteTime = 0.1f;
        [SerializeField] private float m_gravity = 25f;
        [SerializeField] private float m_maxFallSpeed = 20f;
        [SerializeField] private float m_groundSensorDisableDuration = 0.2f;

        [Header("Attack")]
        [SerializeField] private float m_attackRange = 0.8f;
        [SerializeField] private Vector2 m_attackSize = new Vector2(1f, 1f);
        [SerializeField] private int m_attackDamage = 10;
        [SerializeField] private float m_attackMaxDuration = 1f;
        [SerializeField] private int m_attackComboCount = 3;
        [SerializeField] private float m_attackInputCooldown = 0.25f;
        [SerializeField] private float m_comboResetTime = 1f;

        [Header("Roll")]
        [FormerlySerializedAs("m_dashSpeed")] [SerializeField] private float m_rollSpeed = 15f;
        [FormerlySerializedAs("m_dashDuration")] [SerializeField] private float m_rollDuration = 0.2f;
        [FormerlySerializedAs("m_dashCooldown")] [SerializeField] private float m_rollCooldown = 0.5f;

        public float MoveSpeed => m_moveSpeed;
        public float SkinWidth => m_skinWidth;

        public float JumpForce => m_jumpForce;
        public float JumpCutMultiplier => m_jumpCutMultiplier;
        public float CoyoteTime => m_coyoteTime;
        public float Gravity => m_gravity;
        public float MaxFallSpeed => m_maxFallSpeed;
        public float GroundSensorDisableDuration => m_groundSensorDisableDuration;

        public float AttackRange => m_attackRange;
        public Vector2 AttackSize => m_attackSize;
        public int AttackDamage => m_attackDamage;
        public float AttackMaxDuration => m_attackMaxDuration;
        public int AttackComboCount => m_attackComboCount;
        public float AttackInputCooldown => m_attackInputCooldown;
        public float ComboResetTime => m_comboResetTime;

        public float RollSpeed => m_rollSpeed;
        public float RollDuration => m_rollDuration;
        public float RollCooldown => m_rollCooldown;
    }
}
