namespace Runtime.UI.Waiting
{
    using Application.Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using UnityEngine;

    public sealed class WaitingScreenProvider : ScreenProviderBase<WaitingScreen>
    {
        public override ScreenType ScreenType => ScreenType.Waiting;

        private readonly ISessionService _sessionService;
        private readonly ISubscriber<SessionMemberUpdateMessage> _sessionMemberUpdateSub;

        public WaitingScreenProvider(UIConfig uiConfig,
            ISessionService sessionService,
            ISubscriber<SessionMemberUpdateMessage> sessionMemberUpdateSub) : base(uiConfig)
        {
            _sessionService = sessionService;
            _sessionMemberUpdateSub = sessionMemberUpdateSub;
        }

        public override WaitingScreen GetScreen(Transform rootTransform)
        {
            var screen = base.GetScreen(rootTransform);
            screen.Initialize(UiConfig, _sessionService, _sessionMemberUpdateSub);

            return screen;
        }
    }
}