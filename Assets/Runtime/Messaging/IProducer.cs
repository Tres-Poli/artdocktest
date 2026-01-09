namespace Runtime.Messaging
{
    public interface IProducer<in T>
    {
        public void Produce(T message);
    }
}