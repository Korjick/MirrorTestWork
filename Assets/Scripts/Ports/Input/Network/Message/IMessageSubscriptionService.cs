using System;
using Core.Domain.Network.Message;

namespace Ports.Input.Network.Message
{
    public interface IMessageSubscriptionService
    {
        void Register(MessageSubscription subscription);
        void Unregister(MessageSubscription subscription);
        bool HasSubscription(MessageSubscription subscription);
    }
}
