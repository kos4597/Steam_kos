using Core.FSM;
using UnityEngine;

namespace Enemy.States
{
    public class HitState : IUpdatableState
    {
        private const float HitDuration = 0.3f;

        private readonly StateMachine<IEnemyStateContext> m_machine;
        private float m_elapsed;

        public HitState(StateMachine<IEnemyStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_elapsed = 0f;
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("HIT");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_elapsed += Time.deltaTime;
            if (m_elapsed >= HitDuration)
            {
                m_machine.ChangeState(new IdleState(m_machine));
            }
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Hit;
    }
}
