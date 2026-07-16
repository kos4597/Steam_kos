using Actor;
using Core.BT;
using Core.FSM;
using Enemy.States;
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
            BuildBehaviorTree();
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

        private Vector2 DirectionToTarget()
        {
            if (m_target == null)
                return m_Direction;

            return m_target.position.x > transform.position.x ? Vector2.right : Vector2.left;
        }

        private StateMachine<IEnemyStateContext> m_stateMachine;
        private BTRunner m_btRunner;

        protected override void Awake()
        {
            base.Awake();
            m_Direction = Vector2.left;

            m_stateMachine = new StateMachine<IEnemyStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));

            m_btRunner = new BTRunner();

            if (m_data != null)
            {
                BuildBehaviorTree();
            }
        }

        private void BuildBehaviorTree()
        {
            m_btRunner.SetRoot(new Selector(new Node[]
            {
                EnemyBehaviorTreeFactory.GetAttackIfInRangeAction(m_stateMachine, m_data.AttackRange),
                EnemyBehaviorTreeFactory.GetChaseIfInRangeAction(m_stateMachine, m_data.DetectionRange),
                EnemyBehaviorTreeFactory.GetIdleFallbackAction(m_stateMachine)
            }));
        }

        private void Update()
        {
            if (m_attackCooldownTimer > 0f)
            {
                m_attackCooldownTimer -= Time.deltaTime;
            }

            EActorState currentState = m_stateMachine.CurrentState?.GetState() ?? EActorState.None;
            if (currentState != EActorState.Hit && currentState != EActorState.Attack)
            {
                m_btRunner.Tick();
            }
            m_stateMachine.Update();
        }

        public override void OnHit()
        {
            m_stateMachine.ChangeState(new HitState(m_stateMachine));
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
