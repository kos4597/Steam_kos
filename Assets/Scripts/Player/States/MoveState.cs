using Core.FSM;

namespace Player.States
{
    public class MoveState : IUpdatableState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;

        public MoveState(StateMachine<IPlayerStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Move");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_machine.Owner.Move(m_machine.Owner.MoveInput);
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Run;
    }
}
