namespace Core.Domain.Network.Message
{
    public struct HelloMessage : IMessage
    {
        public MessageID ID => MessageID.Hello;

        public string Text;

        public HelloMessage(string text) =>
            Text = text;
    }
}
