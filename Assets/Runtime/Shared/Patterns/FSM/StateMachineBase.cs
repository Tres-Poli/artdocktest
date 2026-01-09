namespace Runtime.Shared.Patterns.FSM
{
    using System;
    using System.Collections.Generic;

    public abstract class StateMachineBase : IDisposable
    {
        private Dictionary<int, IStateProvider<StateBase>> _stateProviderMap = new();
        
        private StateBase _currentState;

        protected virtual void AddState<TState>(StateProviderBase<TState> provider) 
            where TState : StateBase
        {
            _stateProviderMap[provider.StateId] = provider;
        }
        
        protected virtual void RunState(int stateId)
        {
            DisposeCurrentState();
            _currentState = _stateProviderMap[stateId].GetState();

            _currentState.OnNext += RunState;
            _currentState.Initialize();
        }

        private void DisposeCurrentState()
        {
            if (_currentState == null)
            {
                return;
            }

            _currentState.Dispose();
            _currentState = null;
        }
        
        public abstract void Dispose();
    }
}