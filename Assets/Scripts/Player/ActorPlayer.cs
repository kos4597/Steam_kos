using Actor;
using Core.FSM;
using Player.States;
using UnityEngine;

namespace Player
{
    public class ActorPlayer : ActorBase, IPlayerStateContext, IInputActor
    {
        public Vector2 MoveInput { get; private set; }

        private StateMachine<IPlayerStateContext> m_stateMachine;

        protected override void Awake()
        {
            base.Awake();
            m_stateMachine = new StateMachine<IPlayerStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));
        }

        private void Update()
        {
            m_stateMachine.Tick();
        }

        private void FixedUpdate()
        {
            m_stateMachine.FixedTick();
        }

        public void SetMoveInput(Vector2 input)
        {
            MoveInput = input;
        }
    }
}
