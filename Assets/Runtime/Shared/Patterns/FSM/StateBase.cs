namespace Runtime.Shared.Patterns.FSM
{
    using System;

    public abstract class StateBase : IDisposable
    {
        public event Action<int> OnNext;
        
        public abstract int StateId { get; }

        public virtual void Initialize()
        {
        }

        protected virtual void Next(int stateType)
        {
            OnNext?.Invoke(stateType);
        }

        public virtual void Dispose()
        {
            OnNext = null;
        }
    }
}