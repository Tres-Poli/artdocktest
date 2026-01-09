namespace Runtime.Shared.Patterns.FSM
{
    public interface IStateProvider<out TState>
        where TState : StateBase
    {
        public TState GetState();
    }
}