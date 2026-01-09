namespace Runtime.UI.Game
{
    using Shared.Enums;

    public sealed class GameScreenProvider : ScreenProviderBase<GameScreen>
    {
        public override ScreenType ScreenType => ScreenType.Game;
        
        public GameScreenProvider(UIConfig uiConfig) : base(uiConfig)
        {
        }
    }
}