using Core.FSM;

namespace Player.States
{
    public class SkillState : IState
    {
        private readonly StateMachine<ActorPlayer> m_machine;

        public SkillState(StateMachine<ActorPlayer> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            SetAnimation();
        }

        public void SetAnimation()
        {
            m_machine.Owner.AnimationDriver.Play("Skill");
        }

        public void ChangeState() { }

        public void Exit() { }

        public EActorState GetState() => EActorState.Skill;
    }
}
