using System;
using UnityEngine;
public enum EActorState
{
    None = -1,
    Idle,
    Run,
    Jump,
    Fall,
    Roll,
    Hit,
    Dead,
    Attack,
    Max,
}


namespace Core.FSM
{
    public interface IState
    {
        void Enter();
        void SetAnimation();
        void ChangeState();
        void Exit();
        EActorState GetState();
    }

    public interface IUpdatableState : IState
    {
        void Update();
    }
}
