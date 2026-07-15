using Core.FSM;

namespace Player.States
{
    public class RollState : IState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;

        public RollState(StateMachine<IPlayerStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Roll");
        }

        public void ChangeState() { }

        public void Exit() { }

        public EActorState GetState() => EActorState.Roll;
    }
}
