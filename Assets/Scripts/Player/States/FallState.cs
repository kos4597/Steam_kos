using Core.FSM;

namespace Player.States
{
    public class FallState : IUpdatableState
    {
        private readonly StateMachine<ActorPlayer> m_machine;

        public FallState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Fall");
        }

        public void ChangeState() { }

        public void Update()
        {
            var moveFeature = m_machine.Owner.GetFeature<MoveFeature>();
            moveFeature.Move(moveFeature.MoveInput);
        }

        public void Exit() { }

        public EActorState GetState() => EActorState.Fall;
    }
}
