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
            m_machine.Owner.AnimationDriver.Play("Idle");
        }

        public void Tick()
        {
            if (m_machine.Owner.MoveInput.sqrMagnitude > 0f)
            {
                m_machine.ChangeState(new MoveState(m_machine));
            }
        }

        public void FixedTick() { }

        public void Exit() { }
    }
}
