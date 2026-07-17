using Core.FSM;
using UnityEngine;

namespace Enemy.States
{
    public class DeadState : IUpdatableState
    {
        private const float FadeDuration = 1f;

        private readonly StateMachine<IEnemyStateContext> m_machine;
        private float m_elapsed;

        public DeadState(StateMachine<IEnemyStateContext> machine)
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
            m_machine.Owner.AnimationDriver.Play("DEAD");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_elapsed += Time.deltaTime;
            m_machine.Owner.SetAlpha(FadeMath.FadeOut(m_elapsed, FadeDuration));

            if (m_elapsed >= FadeDuration)
            {
                m_machine.Owner.DestroySelf();
            }
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Dead;
    }
}
