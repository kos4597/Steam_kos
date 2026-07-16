using System;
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

        public bool CanAct => !IsAnyState(EActorState.Roll, EActorState.Block, EActorState.Hit, EActorState.Dead, EActorState.Spawn);
        public bool CanBlock => !IsAnyState(EActorState.Roll, EActorState.Hit, EActorState.Dead, EActorState.Spawn);
        public bool CanUseSkill => !IsAnyState(EActorState.Roll, EActorState.Block, EActorState.Attack, EActorState.Hit, EActorState.Dead, EActorState.Spawn);

        public AIFeature(ActorPlayer owner) : base(owner)
        {
            m_player = owner;
        }

        public override void Init()
        {
            m_stateMachine = new StateMachine<ActorPlayer>(m_player);
            m_stateMachine.ChangeState(new SpawnState(m_stateMachine));
        }

        public override void UpdateFeature(float deltaTime)
        {
            m_stateMachine.Update();
        }

        public void ChangeState(Func<StateMachine<ActorPlayer>, IState> factory)
        {
            m_stateMachine.ChangeState(factory(m_stateMachine));
        }

        public void ChangeStateIfNeeded(EActorState targetState, Func<StateMachine<ActorPlayer>, IState> factory)
        {
            if (m_stateMachine.CurrentState == null || m_stateMachine.CurrentState.GetState() != targetState)
            {
                m_stateMachine.ChangeState(factory(m_stateMachine));
            }
        }

        public void ChangeToMoveOrIdle(Vector2 moveInput)
        {
            if (Mathf.Abs(moveInput.x) > 0f)
            {
                ChangeStateIfNeeded(EActorState.Run, m => new MoveState(m));
            }
            else
            {
                m_player.GetFeature<MoveFeature>()?.StopMove();
                ChangeStateIfNeeded(EActorState.Idle, m => new IdleState(m));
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
