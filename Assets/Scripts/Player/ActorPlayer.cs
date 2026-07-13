using Actor;
using Core.FSM;
using Management;
using Player.States;
using UnityEngine;

namespace Player
{
    public class ActorPlayer : ActorBase, IPlayerStateContext, IInputActor
    {
        [SerializeField] private Rigidbody2D m_rigidbody;
        [SerializeField] private float m_moveSpeed = 5f;

        public Vector2 MoveInput { get; private set; }

        private StateMachine<IPlayerStateContext> m_stateMachine;

        protected override void Awake()
        {
            base.Awake();
            m_stateMachine = new StateMachine<IPlayerStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));
        }

        private void OnEnable()
        {
            BattleManager.Instance.GetManagement<InputManagement>()?.RegisterInputActor(this);
        }

        private void OnDisable()
        {
            BattleManager.Instance.GetManagement<InputManagement>()?.UnregisterInputActor(this);
        }

        private void Update()
        {
            m_stateMachine.Update();
        }

        public void SetMoveInput(Vector2 input)
        {
            MoveInput = input;

            var targetState = Mathf.Abs(input.x) > 0f ? EActorState.Run : EActorState.Idle;
            if (m_stateMachine.CurrentState == null || m_stateMachine.CurrentState.GetState() != targetState)
            {
                m_stateMachine.ChangeState(targetState == EActorState.Run
                    ? new MoveState(m_stateMachine)
                    : new IdleState(m_stateMachine));
            }
        }

        public void Move(Vector2 direction)
        {
            m_rigidbody.linearVelocity = new Vector2(direction.x * m_moveSpeed, m_rigidbody.linearVelocity.y);
        }
    }
}
