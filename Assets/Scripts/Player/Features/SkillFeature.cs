using Actor;
using Player.States;
using UnityEngine;

namespace Player
{
    public class SkillFeature : FeatureBase
    {
        private readonly GameObject m_projectilePrefab;
        private readonly Transform m_projectileSpawnPoint;
        private readonly PlayerStatSO m_stat;
        private readonly LayerMask m_enemyLayer;

        private float m_cooldownTimer;
        private float m_elapsed;

        public SkillFeature(ActorPlayer owner, GameObject projectilePrefab, Transform projectileSpawnPoint, PlayerStatSO stat, LayerMask enemyLayer) : base(owner)
        {
            m_projectilePrefab = projectilePrefab;
            m_projectileSpawnPoint = projectileSpawnPoint;
            m_stat = stat;
            m_enemyLayer = enemyLayer;
        }

        public override void UpdateFeature(float deltaTime)
        {
            if (m_cooldownTimer > 0f)
            {
                m_cooldownTimer -= deltaTime;
            }

            var ai = Owner.GetFeature<AIFeature>();
            if (ai.CurrentState.GetState() == EActorState.Skill)
            {
                m_elapsed += deltaTime;
                if (m_elapsed >= m_stat.SkillDuration)
                {
                    ai.ChangeToMoveOrIdle(Owner.GetFeature<MoveFeature>().MoveInput);
                }
            }
        }

        public void UseSkill()
        {
            var ai = Owner.GetFeature<AIFeature>();
            if (!ai.CanUseSkill)
                return;

            if (m_cooldownTimer > 0f)
                return;

            m_cooldownTimer = m_stat.SkillCooldown;
            m_elapsed = 0f;

            SpawnProjectile();

            ai.ChangeStateIfNeeded(EActorState.Skill, m => new SkillState(m));
        }

        private void SpawnProjectile()
        {
            if (m_projectilePrefab == null)
                return;

            Vector2 direction = Owner.Direction;
            Vector3 spawnPosition = m_projectileSpawnPoint != null ? m_projectileSpawnPoint.position : Owner.transform.position;
            GameObject instance = Object.Instantiate(m_projectilePrefab, spawnPosition, Quaternion.identity);
            if (instance.TryGetComponent<Projectile>(out var projectile))
            {
                projectile.Init(direction, m_stat.SkillDamage, m_enemyLayer);
            }
        }
    }
}
