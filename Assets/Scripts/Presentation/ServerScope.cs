using System;
using Core.Application.Network.Message.UseCases;
using Infrastructure.Mirror.Network.Message;
using VContainer;
using VContainer.Unity;

namespace Presentation
{
    public sealed class ServerScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<MessageSubscriptionUseCase>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<MessageSendUseCase>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<MirrorMessageDeliveryService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<MirrorServerMessageSubscriptionReceiver>(Lifetime.Singleton)
                .AsSelf()
                .AsImplementedInterfaces();
        }
    }
}
