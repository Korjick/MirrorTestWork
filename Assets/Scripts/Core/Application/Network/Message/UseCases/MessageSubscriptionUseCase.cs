using System;
using System.Collections.Generic;
using Core.Domain.Network;
using Core.Domain.Network.Message;
using Ports.Input.Network.Message;

namespace Core.Application.Network.Message.UseCases
{
    public sealed class MessageSubscriptionUseCase : IMessageSubscriptionService
    {
        private readonly Dictionary<MessageID, HashSet<ClientID>> _subscribersByMessageID = new();

        public void Register(MessageSubscription subscription)
        {
            if (!_subscribersByMessageID.TryGetValue(subscription.MessageID, out var subscribers))
            {
                subscribers = new HashSet<ClientID>();
                _subscribersByMessageID.Add(subscription.MessageID, subscribers);
            }

            subscribers.Add(subscription.ClientID);
        }

        public void Unregister(MessageSubscription subscription)
        {
            if (_subscribersByMessageID.TryGetValue(subscription.MessageID, out var subscribers))
                subscribers.Remove(subscription.ClientID);
        }

        public bool HasSubscription(MessageSubscription subscription) =>
            _subscribersByMessageID.TryGetValue(subscription.MessageID, out var subscribers) &&
            subscribers.Contains(subscription.ClientID);
    }
}
