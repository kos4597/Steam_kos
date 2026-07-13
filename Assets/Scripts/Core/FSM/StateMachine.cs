namespace Core.FSM
{
    public class StateMachine<TOwner>
    {
        public TOwner Owner { get; }
        public IState CurrentState { get; private set; }

        public StateMachine(TOwner owner)
        {
            Owner = owner;
        }

        public void ChangeState(IState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }

        public void Update()
        {
            CurrentState?.ChangeState();

            if (CurrentState is IUpdatableState updateState)
            {
                updateState.Update();
            }
        }
    }
}
