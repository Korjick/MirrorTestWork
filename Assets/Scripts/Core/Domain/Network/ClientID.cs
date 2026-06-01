namespace Core.Domain.Network
{
    public readonly struct ClientID
    {
        public readonly int Value;

        public ClientID(int value) => 
            Value = value;
    }
}
