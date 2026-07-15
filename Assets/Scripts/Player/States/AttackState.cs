using Core.FSM;

namespace Player.States
{
    public class AttackState : IState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;
        private readonly int m_comboStep;

        public AttackState(StateMachine<IPlayerStateContext> machine, int comboStep)
        {
            m_machine = machine;
            m_comboStep = comboStep;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play($"Attack{m_comboStep}");
        }

        public void ChangeState() { }

        public void Exit() { }

        public EActorState GetState() => EActorState.Attack;
    }
}
