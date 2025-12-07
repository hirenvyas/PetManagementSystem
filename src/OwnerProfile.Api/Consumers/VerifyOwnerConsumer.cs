using MassTransit;
using Shared.Contracts;

namespace OwnerProfile.Api.Consumers;

public class VerifyOwnerConsumer: IConsumer<VerifyOwner>
{
    public async Task Consume(ConsumeContext<VerifyOwner> context)
    {
        // For demo, accept all owners — in real life check DB, etc.
        await context.Publish(new OwnerVerified(context.Message.CorrelationId, context.Message.OwnerId));
    }
}