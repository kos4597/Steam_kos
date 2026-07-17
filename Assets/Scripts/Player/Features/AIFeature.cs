using Actor;
using Core.FSM;
using Player.States;
using UnityEngine;

namespace Player
{
    public class AIFeature : FeatureBase
    {
        private readonly ActorPlayer m_player;
        private StateMachine<ActorPlayer> m_stateMachine;

        public IState CurrentState => m_stateMachine.CurrentState;

        public bool CanAct => !IsAnyState(EActorState.Roll, EActorState.Block, EActorState.Hit, EActorState.Dead, EActorState.Spawn, EActorState.Revive);
        public bool CanBlock => !IsAnyState(EActorState.Roll, EActorState.Hit, EActorState.Dead, EActorState.Spawn, EActorState.Revive);
        public bool CanUseSkill => !IsAnyState(EActorState.Roll, EActorState.Block, EActorState.Attack, EActorState.Hit, EActorState.Dead, EActorState.Spawn, EActorState.Revive);

        public AIFeature(ActorPlayer owner) : base(owner)
        {
            m_player = owner;
        }

        public override void Init()
        {
            m_stateMachine = new StateMachine<ActorPlayer>(m_player);
            BuildFSM();
            ChangeState(EActorState.Spawn);
        }

        private void BuildFSM()
        {
            m_stateMachine.AddState(new SpawnState(m_stateMachine));
            m_stateMachine.AddState(new IdleState(m_stateMachine));
            m_stateMachine.AddState(new MoveState(m_stateMachine));
            m_stateMachine.AddState(new JumpState(m_stateMachine));
            m_stateMachine.AddState(new FallState(m_stateMachine));
            m_stateMachine.AddState(new RollState(m_stateMachine));
            m_stateMachine.AddState(new BlockState(m_stateMachine));
            m_stateMachine.AddState(new SkillState(m_stateMachine));
            m_stateMachine.AddState(new AttackState(m_stateMachine));
            m_stateMachine.AddState(new HitState(m_stateMachine));
            m_stateMachine.AddState(new DeadState(m_stateMachine));
            m_stateMachine.AddState(new ReviveState(m_stateMachine));
        }

        public override void UpdateFeature(float deltaTime)
        {
            m_stateMachine.Update();
        }

        public TState GetState<TState>(EActorState state) where TState : IState => (TState)m_stateMachine.GetState(state);

        public void ChangeState(EActorState state, bool forceReenter = false)
        {
            m_stateMachine.ChangeState(state, forceReenter);
        }

        public void ChangeToMoveOrIdle(Vector2 moveInput)
        {
            if (Mathf.Abs(moveInput.x) > 0f)
            {
                ChangeState(EActorState.Run);
            }
            else
            {
                m_player.GetFeature<MoveFeature>()?.StopMove();
                ChangeState(EActorState.Idle);
            }
        }

        private bool IsAnyState(params EActorState[] states)
        {
            EActorState current = CurrentState.GetState();
            foreach (var state in states)
            {
                if (current == state)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
