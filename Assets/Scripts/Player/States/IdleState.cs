using Core.FSM;

namespace Player.States
{
    public class IdleState : IState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;

        public IdleState(StateMachine<IPlayerStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Idle");
        }

        public void ChangeState() { }

        public void Exit() { }

        public EActorState GetState() => EActorState.Idle;
    }
}
