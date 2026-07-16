using Core.FSM;

namespace Player.States
{
    public class BlockState : IState
    {
        private readonly StateMachine<ActorPlayer> m_machine;

        public BlockState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Block");
        }

        public void ChangeState() { }

        public void Exit() { }

        public EActorState GetState() => EActorState.Block;
    }
}
