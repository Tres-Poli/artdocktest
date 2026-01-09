namespace Runtime.Application.ApplicationStates.States.Initialize
{
    using Cysharp.Threading.Tasks;
    using Flow;
    using Shared.Patterns.FSM;

    public sealed class InitializeState : StateBase
    {
        public override int StateId => (int)ApplicationStateType.Initialize;

        public override void Initialize()
        {
            RequestNextStateAsync().Forget();
        }

        private async UniTaskVoid RequestNextStateAsync()
        {
            // Wait a frame so other modules have time to start
            await UniTask.Yield();
            
            Next((int)ApplicationStateType.Menu);
        }
    }
}