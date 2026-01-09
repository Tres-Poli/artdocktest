namespace Runtime.Messaging
{
    internal class SignalSubscriber<T> : Subscriber<T>, ISignalSubscriber<T>
    {
        private T _lastValue = default;
        private bool _hasValue = false;

        public T Value => _lastValue;
        public bool HasValue => _hasValue;

        public override void RegisterMessage(T message)
        {
            _lastValue = message;
            _hasValue = true;
            base.RegisterMessage(message);
        }
    }
}