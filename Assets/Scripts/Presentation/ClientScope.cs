using Infrastructure.Mirror.Network.Message;
using VContainer;
using VContainer.Unity;

namespace Presentation
{
    public sealed class ClientScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<MirrorMessageDeliveryService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<MirrorClientMessageReceiver>(Lifetime.Singleton)
                .AsSelf()
                .AsImplementedInterfaces();
        }
    }
}
