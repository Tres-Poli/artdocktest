namespace Runtime.Messaging
{
    using MessagePipe;
    using Messages;
    using Poli.Boot;
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;

    [CreateAssetMenu(menuName = "Poli/Loaders/Messaging", fileName = "Messaging Loader")]
    public sealed class MessagingLoader : ScriptableLoader
    {
        public override void Load(IContainerBuilder builder, LifetimeScope scope)
        {
            builder.RegisterMessage<StartNetworkMessage>();
            builder.RegisterMessage<ChangeScreenMessage>();
            builder.RegisterMessage<StartGameMessage>();
            builder.RegisterMessage<SessionMemberUpdateMessage>();
            builder.RegisterMessage<SessionMemberDisconnectMessage>();
            
            builder.RegisterSignalMessage<LocalPlayerNicknameMessage>();
        }
    }
}