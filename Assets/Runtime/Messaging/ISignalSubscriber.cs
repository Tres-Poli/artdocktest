namespace Runtime.Messaging
{
    public interface ISignalSubscriber<out T> : ISubscriber<T>
    {
        public T Value { get; }
        public bool HasValue { get; }
    }
}