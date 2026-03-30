using DigitalWallet.Shared.Events;
using MassTransit;

namespace IdentityService.Infrastructure.Publishers
{
    public class KycEventPublisher
    {
        private readonly IPublishEndpoint _publisher;
        public KycEventPublisher(IPublishEndpoint publisher)
        {
            _publisher = publisher;
        }

        public Task PublishKycStatusChangedAsync(Guid userId, string email, string status, string? reason) =>
            _publisher.Publish(new KycStatusChangedEvent(userId, email, status, reason));
    }
}
