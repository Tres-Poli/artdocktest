namespace Runtime.Application.ApplicationStates.States.Initialize
{
    using Flow;
    using Infrastructure;
    using Shared.Patterns.FSM;
    using VContainer;

    public sealed class InitializeStateProvider : StateProviderBase<InitializeState>
    {
        private readonly ISessionService _sessionService;
        public override int StateId => (int)ApplicationStateType.Initialize;

        [Inject]
        public InitializeStateProvider(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
    }
}