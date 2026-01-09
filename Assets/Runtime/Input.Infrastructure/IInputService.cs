namespace Runtime.InputInfrastructure
{
    public interface IInputService
    {
        public void SubscribeReceiver(IInputReceiver receiver);
    }
}