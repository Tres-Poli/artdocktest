namespace Runtime.Messaging
{
    internal sealed class Producer<T> : IProducer<T>
    {
        private readonly Subscriber<T> _subscriber;

        public Producer(Subscriber<T> subscriber)
        {
            _subscriber = subscriber;
        }

        public void Produce(T message)
        {
            _subscriber.RegisterMessage(message);
        }
    }
}