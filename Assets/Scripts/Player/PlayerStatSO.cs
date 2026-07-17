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
        [SerializeField] private float m_attackMaxDuration = 1f;
        [SerializeField] private int m_attackComboCount = 3;
        [SerializeField] private float m_attackInputCooldown = 0.25f;
        [SerializeField] private float m_comboResetTime = 1f;
        [SerializeField] private float m_attackShakeDuration = 0.1f;
        [SerializeField] private float m_attackShakeMagnitude = 0.08f;

        [Header("Roll")]
        [FormerlySerializedAs("m_dashSpeed")] [SerializeField] private float m_rollSpeed = 15f;
        [FormerlySerializedAs("m_dashDuration")] [SerializeField] private float m_rollDuration = 0.2f;
        [FormerlySerializedAs("m_dashCooldown")] [SerializeField] private float m_rollCooldown = 0.5f;
        [SerializeField] private float m_rollInvincibleDuration = 0.3f;
        [SerializeField] private float m_rollZoomAmount = 1f;
        [SerializeField] private float m_rollPanAmount = 1.5f;
        [SerializeField] private float m_rollSlowTimeScale = 0.35f;
        [SerializeField] private float m_rollSlowDuration = 0.25f;

        [Header("Block")]
        [SerializeField] private float m_parryWindow = 0.5f;
        [SerializeField] private float m_parryShakeDuration = 0.15f;
        [SerializeField] private float m_parryShakeMagnitude = 0.15f;

        [Header("Skill")]
        [SerializeField] private int m_skillDamage = 3;
        [SerializeField] private float m_skillDuration = 0.5f;
        [SerializeField] private float m_skillCooldown = 1.5f;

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
        public float AttackMaxDuration => m_attackMaxDuration;
        public int AttackComboCount => m_attackComboCount;
        public float AttackInputCooldown => m_attackInputCooldown;
        public float ComboResetTime => m_comboResetTime;
        public float AttackShakeDuration => m_attackShakeDuration;
        public float AttackShakeMagnitude => m_attackShakeMagnitude;

        public float RollSpeed => m_rollSpeed;
        public float RollDuration => m_rollDuration;
        public float RollCooldown => m_rollCooldown;
        public float RollInvincibleDuration => m_rollInvincibleDuration;
        public float RollZoomAmount => m_rollZoomAmount;
        public float RollPanAmount => m_rollPanAmount;
        public float RollSlowTimeScale => m_rollSlowTimeScale;
        public float RollSlowDuration => m_rollSlowDuration;

        public float ParryWindow => m_parryWindow;
        public float ParryShakeDuration => m_parryShakeDuration;
        public float ParryShakeMagnitude => m_parryShakeMagnitude;

        public int SkillDamage => m_skillDamage;
        public float SkillDuration => m_skillDuration;
        public float SkillCooldown => m_skillCooldown;
    }
}
