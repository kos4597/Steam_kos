using Core.FSM;

namespace Player.States
{
    public class AttackState : IState
    {
        private readonly StateMachine<ActorPlayer> m_machine;
        private int m_comboStep;

        public AttackState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void SetComboStep(int comboStep)
        {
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
