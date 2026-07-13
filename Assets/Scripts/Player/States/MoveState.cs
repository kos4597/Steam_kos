using Core.FSM;

namespace Player.States
{
    public class MoveState : IState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;

        public MoveState(StateMachine<IPlayerStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_machine.Owner.AnimationDriver.Play("Move");
        }

        public void Tick()
        {
            if (m_machine.Owner.MoveInput.sqrMagnitude <= 0f)
            {
                m_machine.ChangeState(new IdleState(m_machine));
            }
        }

        public void FixedTick() { }

        public void Exit() { }
    }
}
