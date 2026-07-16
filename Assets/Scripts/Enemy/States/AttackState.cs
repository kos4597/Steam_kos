using Core.FSM;
using UnityEngine;

namespace Enemy.States
{
    public class AttackState : IUpdatableState
    {
        private readonly StateMachine<IEnemyStateContext> m_machine;
        private float m_elapsed;
        private bool m_hasHit;

        public AttackState(StateMachine<IEnemyStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_elapsed = 0f;
            m_hasHit = false;
            m_machine.Owner.StartAttackCooldown();
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("ATTACK");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_elapsed += Time.deltaTime;

            if (!m_hasHit && m_elapsed >= m_machine.Owner.Data.AttackHitDelay)
            {
                m_hasHit = true;
                m_machine.Owner.SpawnAttackProjectile();
            }

            if (m_elapsed >= m_machine.Owner.Data.AttackDuration)
            {
                m_machine.ChangeState(new IdleState(m_machine));
            }
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Attack;
    }
}
