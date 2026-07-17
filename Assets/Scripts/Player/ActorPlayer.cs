using Actor;
using Management;
using UnityEngine;

namespace Player
{
    public class ActorPlayer : ActorBase, IInputActor
    {
        [SerializeField] private PlayerStatSO m_stat;

        [SerializeField] private Rigidbody2D m_rigidbody;
        [SerializeField] private LayerMask m_collisionLayer;

        [SerializeField] private Sensor m_groundSensor;

        [SerializeField] private LayerMask m_enemyLayer;

        [SerializeField] private GameObject m_blockFlashPrefab;
        [SerializeField] private GameObject m_projectilePrefab;
        [SerializeField] private Transform m_projectileSpawnPoint;

        private Transform m_respawnPoint;

        protected override void SetupFeatures()
        {
            base.SetupFeatures();
            AddFeature(new AIFeature(this));
            AddFeature(new AttackFeature(this, m_stat, m_enemyLayer));
            AddFeature(new MoveFeature(this, m_rigidbody, m_collisionLayer, m_groundSensor, m_stat));
            AddFeature(new BlockFeature(this, m_blockFlashPrefab, m_projectileSpawnPoint, m_stat));
            AddFeature(new SkillFeature(this, m_projectilePrefab, m_projectileSpawnPoint, m_stat, m_enemyLayer));
        }

        protected override void Start()
        {
            base.Start();
            BattleManager.Instance.GetManagement<InputManagement>()?.RegisterInputActor(this);
        }

        private void OnDisable()
        {
            BattleManager.Instance.GetManagement<InputManagement>()?.UnregisterInputActor(this);
        }

        public void SetMoveInput(Vector2 input) => GetFeature<MoveFeature>().SetMoveInput(input);
        public void Jump() => GetFeature<MoveFeature>().Jump();
        public void JumpCanceled() => GetFeature<MoveFeature>().JumpCanceled();
        public void Attack() => GetFeature<AttackFeature>().Attack();
        public void Roll() => GetFeature<MoveFeature>().Roll();
        public void Block() => GetFeature<BlockFeature>().Block();
        public void BlockCanceled() => GetFeature<BlockFeature>().BlockCanceled();
        public void UseSkill() => GetFeature<SkillFeature>().UseSkill();

        public void OnAttackHit() => GetFeature<AttackFeature>().OnAttackHit();
        public void OnAttackFinished() => GetFeature<AttackFeature>().OnAttackFinished();

        protected override string GetActorKey() => $"Player_{GetInstanceID()}";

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

        public void SetRespawnPoint(Transform point)
        {
            m_respawnPoint = point;
        }

        public void Revive()
        {
            GetFeature<HitFeature>().ResetHealth();
            GetFeature<MoveFeature>().ResetState();

            transform.position = m_respawnPoint != null ? m_respawnPoint.position : transform.position;

            BattleManager.Instance.GetManagement<ActorManagement>()?.NotifyActorRevive(this);
        }

        private void OnDrawGizmosSelected()
        {
            if (m_stat == null)
                return;

            Gizmos.color = Color.red;
            Vector2 center = (Vector2)transform.position + new Vector2(Direction.x * m_stat.AttackRange, 0f);
            Gizmos.DrawWireCube(center, m_stat.AttackSize);
        }
    }
}
