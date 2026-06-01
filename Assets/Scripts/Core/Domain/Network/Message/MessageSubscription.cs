namespace Core.Domain.Network.Message
{
    using Core.Domain.Network;

    public readonly struct MessageSubscription
    {
        public readonly ClientID ClientID;
        public readonly MessageID MessageID;

        public MessageSubscription(ClientID clientID, MessageID messageID)
        {
            ClientID = clientID;
            MessageID = messageID;
        }
    }
}
