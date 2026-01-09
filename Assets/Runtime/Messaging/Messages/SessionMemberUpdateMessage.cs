namespace Runtime.Messaging.Messages
{
    public struct SessionMemberUpdateMessage
    {
        public ulong Id;
        public string Nickname;
        public int Status;
    }
}