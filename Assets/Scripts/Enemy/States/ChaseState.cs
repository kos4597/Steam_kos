using Core.FSM;

namespace Enemy.States
{
    public class ChaseState : IUpdatableState
    {
        private readonly StateMachine<IEnemyStateContext> m_machine;

        public ChaseState(StateMachine<IEnemyStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("CHASE");
        }

        public void ChangeState() { }

        public void Update()
        {
            m_machine.Owner.ChaseTarget(m_machine.Owner.Data.ChaseSpeed);
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Run;
    }
}
