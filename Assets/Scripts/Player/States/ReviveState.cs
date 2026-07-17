using Actor;
using Core.FSM;
using UnityEngine;

namespace Player.States
{
    public class ReviveState : IUpdatableState
    {
        private const float FadeDuration = 1f;
        private const float InvincibleDuration = 1f;

        private readonly StateMachine<ActorPlayer> m_machine;
        private float m_elapsed;

        public ReviveState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_elapsed = 0f;
            m_machine.Owner.Revive();
            m_machine.Owner.GetFeature<HitFeature>().SetInvincible(InvincibleDuration);
            m_machine.Owner.SetAlpha(0f);
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Idle");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_elapsed += Time.deltaTime;
            m_machine.Owner.SetAlpha(FadeMath.FadeIn(m_elapsed, FadeDuration));

            if (m_elapsed >= FadeDuration)
            {
                var moveFeature = m_machine.Owner.GetFeature<MoveFeature>();
                m_machine.Owner.GetFeature<AIFeature>().ChangeToMoveOrIdle(moveFeature.MoveInput);
            }
        }

        public void Exit()
        {
            m_machine.Owner.SetAlpha(1f);
        }

        public EActorState GetState() => EActorState.Revive;
    }
}
