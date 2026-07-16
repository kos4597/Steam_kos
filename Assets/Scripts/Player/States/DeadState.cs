using Core.FSM;
using UnityEngine;

namespace Player.States
{
    public class DeadState : IUpdatableState
    {
        private const float AnimDuration = 1f;
        private const float FadeDuration = 1f;

        private readonly StateMachine<ActorPlayer> m_machine;
        private float m_elapsed;
        private bool m_isFading;

        public DeadState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_elapsed = 0f;
            m_isFading = false;
            m_machine.Owner.GetFeature<MoveFeature>().StopMove();
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Dead");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_elapsed += Time.deltaTime;

            if (!m_isFading)
            {
                if (m_elapsed >= AnimDuration)
                {
                    m_isFading = true;
                    m_elapsed = 0f;
                }
                return;
            }

            float alpha = Mathf.Clamp01(1f - m_elapsed / FadeDuration);
            m_machine.Owner.SetAlpha(alpha);

            if (m_elapsed >= FadeDuration)
            {
                m_machine.Owner.GetFeature<AIFeature>().ChangeState(m => new ReviveState(m));
            }
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Dead;
    }
}
