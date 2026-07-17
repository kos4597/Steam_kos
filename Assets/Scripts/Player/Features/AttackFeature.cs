using Actor;
using Management;
using Player.States;
using UnityEngine;

namespace Player
{
    public class AttackFeature : FeatureBase
    {
        private readonly PlayerStatSO m_stat;
        private readonly LayerMask m_enemyLayer;

        private float m_attackElapsed;
        private int m_comboStep;
        private float m_timeSinceAttackInput;

        public AttackFeature(ActorPlayer owner, PlayerStatSO stat, LayerMask enemyLayer) : base(owner)
        {
            m_stat = stat;
            m_enemyLayer = enemyLayer;
        }

        public override void UpdateFeature(float deltaTime)
        {
            m_timeSinceAttackInput += deltaTime;

            var ai = Owner.GetFeature<AIFeature>();
            if (ai.CurrentState.GetState() == EActorState.Attack)
            {
                m_attackElapsed += deltaTime;
                if (m_attackElapsed >= m_stat.AttackMaxDuration)
                {
                    ai.ChangeToMoveOrIdle(Owner.GetFeature<MoveFeature>().MoveInput);
                }
            }
            else
            {
                m_attackElapsed = 0f;
            }
        }

        public void Attack()
        {
            var ai = Owner.GetFeature<AIFeature>();
            if (!ai.CanAct)
                return;

            if (m_timeSinceAttackInput < m_stat.AttackInputCooldown)
                return;

            m_comboStep = m_timeSinceAttackInput <= m_stat.ComboResetTime
                ? m_comboStep % m_stat.AttackComboCount + 1
                : 1;
            m_timeSinceAttackInput = 0f;
            m_attackElapsed = 0f;

            ai.GetState<AttackState>(EActorState.Attack).SetComboStep(m_comboStep);
            ai.ChangeState(EActorState.Attack, forceReenter: true);
        }

        public void OnAttackHit()
        {
            var center = (Vector2)Owner.transform.position + new Vector2(Owner.Direction.x * m_stat.AttackRange, 0f);
            var hits = Physics2D.OverlapBoxAll(center, m_stat.AttackSize, 0f, m_enemyLayer);

            ActorBase closest = null;
            float closestSqrDist = float.MaxValue;
            foreach (var hit in hits)
            {
                if (!hit.TryGetComponent<ActorBase>(out var actor))
                    continue;

                float sqrDist = ((Vector2)actor.transform.position - (Vector2)Owner.transform.position).sqrMagnitude;
                if (sqrDist < closestSqrDist)
                {
                    closestSqrDist = sqrDist;
                    closest = actor;
                }
            }

            if (closest != null)
            {
                closest.TakeDamage(1);
                BattleManager.Instance.GetManagement<CameraManagement>()?.Shake(m_stat.AttackShakeDuration, m_stat.AttackShakeMagnitude);
            }
        }

        public void OnAttackFinished()
        {
            var ai = Owner.GetFeature<AIFeature>();
            ai.ChangeToMoveOrIdle(Owner.GetFeature<MoveFeature>().MoveInput);
        }
    }
}
