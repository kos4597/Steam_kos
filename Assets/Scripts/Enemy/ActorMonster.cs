using Actor;
using UnityEngine;

namespace Enemy
{
    public class ActorMonster : ActorBase, IEnemyStateContext
    {
        [SerializeField] private Transform m_target;
        [SerializeField] private MonsterData m_data;
        [SerializeField] private LayerMask m_playerLayer;

        public float DistanceToPlayer =>
            m_target == null ? float.MaxValue : Mathf.Abs(transform.position.x - m_target.position.x);

        public MonsterData Data => m_data;

        public bool CanAttack => m_attackCooldownTimer <= 0f;

        private float m_attackCooldownTimer;

        public void SetTarget(Transform target)
        {
            m_target = target;
        }

        public void SetData(MonsterData data, Sprite sprite)
        {
            m_data = data;
            SetSprite(sprite);
        }

        public void ChaseTarget(float speed)
        {
            if (m_target == null)
                return;

            Vector2 direction = DirectionToTarget();
            SetActorDirection(direction);
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }

        public void SpawnAttackProjectile()
        {
            if (m_data.ProjectilePrefab == null)
                return;

            Vector2 direction = DirectionToTarget();
            SetActorDirection(direction);

            GameObject instance = Instantiate(m_data.ProjectilePrefab, transform.position, Quaternion.identity);
            if (!instance.TryGetComponent<Projectile>(out var projectile))
                return;

            bool isMelee = m_data.ProjectileSpeed <= 0f;
            float? hitRadius = isMelee ? m_data.AttackRange : null;
            projectile.Init(direction, m_data.AttackDamage, m_playerLayer, m_data.ProjectileSpeed, hitRadius);
        }

        public void StartAttackCooldown()
        {
            m_attackCooldownTimer = m_data.AttackCooldown;
        }

        public void TickAttackCooldown(float deltaTime)
        {
            if (m_attackCooldownTimer > 0f)
            {
                m_attackCooldownTimer -= deltaTime;
            }
        }

        private Vector2 DirectionToTarget()
        {
            if (m_target == null)
                return m_Direction;

            return m_target.position.x > transform.position.x ? Vector2.right : Vector2.left;
        }

        protected override string GetActorKey() => $"Monster_{GetInstanceID()}";

        protected override void SetupFeatures()
        {
            base.SetupFeatures();
            AddFeature(new AIFeature(this));
        }

        protected override void Awake()
        {
            base.Awake();
            m_Direction = Vector2.left;
        }

        public override void OnHit()
        {
            base.OnHit();
            GetFeature<AIFeature>().ChangeState(EActorState.Hit, forceReenter: true);
        }

        public override void OnDeath()
        {
            base.OnDeath();
            GetFeature<AIFeature>().ChangeState(EActorState.Dead);
        }

        public void DestroySelf()
        {
            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            if (m_data == null)
                return;

            const float lineHeight = 2f;
            Vector3 pos = transform.position;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(
                new Vector3(pos.x - m_data.DetectionRange, pos.y - lineHeight, pos.z),
                new Vector3(pos.x - m_data.DetectionRange, pos.y + lineHeight, pos.z));
            Gizmos.DrawLine(
                new Vector3(pos.x + m_data.DetectionRange, pos.y - lineHeight, pos.z),
                new Vector3(pos.x + m_data.DetectionRange, pos.y + lineHeight, pos.z));

            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                new Vector3(pos.x - m_data.AttackRange, pos.y - lineHeight, pos.z),
                new Vector3(pos.x - m_data.AttackRange, pos.y + lineHeight, pos.z));
            Gizmos.DrawLine(
                new Vector3(pos.x + m_data.AttackRange, pos.y - lineHeight, pos.z),
                new Vector3(pos.x + m_data.AttackRange, pos.y + lineHeight, pos.z));
        }
    }
}
