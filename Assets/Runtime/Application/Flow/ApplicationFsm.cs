namespace Runtime.Application.ApplicationStates
{
    using Flow;
    using Flow.States.Game;
    using Flow.States.Lobby;
    using Flow.States.WaitingForPlayers;
    using Shared.Patterns.FSM;
    using States.Initialize;
    using States.Menu;
    using VContainer.Unity;

    public sealed class ApplicationFSM : StateMachineBase, IStartable
    {
        public ApplicationFSM(InitializeStateProvider initializeStateProvider,
            MenuStateProvider menuStateProvider,
            LobbyStateProvider lobbyStateProvider,
            WaitingStateProvider waitingStateProvider,
            GameStateProvider gameStateProvider)
        {
            AddState(initializeStateProvider);
            AddState(menuStateProvider);
            AddState(lobbyStateProvider);
            AddState(lobbyStateProvider);
            AddState(waitingStateProvider);
            AddState(gameStateProvider);
        }
        
        public void Start()
        {
            RunState((int)ApplicationStateType.Initialize);
        }
        
        public override void Dispose()
        {
        }
    }
}