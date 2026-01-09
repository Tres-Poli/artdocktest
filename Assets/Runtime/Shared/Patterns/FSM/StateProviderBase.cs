namespace Runtime.Shared.Patterns.FSM
{
    using System;
    using System.Data;

    public abstract class StateProviderBase<TState> : IStateProvider<TState>
        where TState : StateBase
    {
        public abstract int StateId { get; }
        
        public virtual TState GetState()
        {
            var stateType = typeof(TState);
            
#if UNITY_EDITOR
            if (stateType.GetConstructor(Type.EmptyTypes) == null)
            {
                throw new ConstraintException("Cannot automatically create state without parameterless constructor.");
            }
#endif
            
            return Activator.CreateInstance(typeof(TState)) as TState;
        }
    }
}