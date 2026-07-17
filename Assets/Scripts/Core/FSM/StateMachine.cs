using System.Collections.Generic;

namespace Core.FSM
{
    public class StateMachine<TOwner>
    {
        private readonly Dictionary<EActorState, IState> m_states = new();

        public TOwner Owner { get; }
        public IState CurrentState { get; private set; }
        public IUpdatableState UpdateState { get; private set; }

        public StateMachine(TOwner owner)
        {
            Owner = owner;
        }

        public void AddState(IState state)
        {
            m_states[state.GetState()] = state;
        }

        public IState GetState(EActorState state) => m_states[state];

        public void ChangeState(EActorState eState, bool forceReenter = false)
        {
            if (CurrentState != null)
            {
                if (CurrentState.GetState() == eState && !forceReenter)
                    return;

                CurrentState.Exit();
            }

            CurrentState = m_states[eState];
            UpdateState = CurrentState as IUpdatableState;
            CurrentState.Enter();
        }

        public void Update()
        {
            UpdateState?.Update();
        }
    }
}
