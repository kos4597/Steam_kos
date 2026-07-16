using UnityEngine;

namespace Enemy
{
    [CreateAssetMenu(fileName = "MonsterData", menuName = "Steam_kos/Enemy/Monster Data")]
    public class MonsterData : ScriptableObject
    {
        [SerializeField] private float m_detectionRange = 5f;
        [SerializeField] private float m_attackRange = 1f;
        [SerializeField] private float m_chaseSpeed = 2f;
        [SerializeField] private int m_attackDamage = 1;
        [SerializeField] private float m_attackDuration = 0.6f;
        [SerializeField] private float m_attackHitDelay = 0.3f;
        [SerializeField] private float m_attackCooldown = 1f;
        [SerializeField] private GameObject m_projectilePrefab;
        [SerializeField] private float m_projectileSpeed;

        public float DetectionRange => m_detectionRange;
        public float AttackRange => m_attackRange;
        public float ChaseSpeed => m_chaseSpeed;
        public int AttackDamage => m_attackDamage;
        public float AttackDuration => m_attackDuration;
        public float AttackHitDelay => m_attackHitDelay;
        public float AttackCooldown => m_attackCooldown;
        public GameObject ProjectilePrefab => m_projectilePrefab;

        /// <summary>0 이하면 근접(제자리 생성 후 사라짐), 0보다 크면 원거리(그 속도로 날아감)</summary>
        public float ProjectileSpeed => m_projectileSpeed;
    }
}
