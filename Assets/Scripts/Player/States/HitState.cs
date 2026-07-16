using Actor;
using Core.FSM;
using UnityEngine;

namespace Player.States
{
    public class HitState : IUpdatableState
    {
        private const float HitDuration = 0.3f;
        private const float InvincibleDuration = 1f;

        private readonly StateMachine<ActorPlayer> m_machine;
        private float m_elapsed;

        public HitState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_elapsed = 0f;
            m_machine.Owner.GetFeature<MoveFeature>().StopMove();
            m_machine.Owner.GetFeature<HitFeature>().SetInvincible(InvincibleDuration);
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Hit");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_elapsed += Time.deltaTime;
            if (m_elapsed >= HitDuration)
            {
                var moveFeature = m_machine.Owner.GetFeature<MoveFeature>();
                m_machine.Owner.GetFeature<AIFeature>().ChangeToMoveOrIdle(moveFeature.MoveInput);
            }
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Hit;
    }
}
