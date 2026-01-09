namespace Runtime.UI.Menu
{
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using UnityEngine;

    public sealed class MenuScreenProvider : ScreenProviderBase<MenuScreen>
    {
        private readonly IProducer<StartNetworkMessage> _startNetworkProducer;
        private readonly IProducer<LocalPlayerNicknameMessage> _nicknameProd;
        public override ScreenType ScreenType => ScreenType.Menu;
        
        public MenuScreenProvider(UIConfig uiConfig, 
            IProducer<StartNetworkMessage> startNetworkProducer,
            IProducer<LocalPlayerNicknameMessage> nicknameProd) : base(uiConfig)
        {
            _startNetworkProducer = startNetworkProducer;
            _nicknameProd = nicknameProd;
        }

        public override MenuScreen GetScreen(Transform root)
        {
            var screen = base.GetScreen(root);
            screen.Initialize(_startNetworkProducer, _nicknameProd);
            return screen;
        }
    }
}