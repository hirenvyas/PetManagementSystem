using Audit.Api.Contracts;
using MassTransit;

namespace Audit.Api.Consumers;

public class PetRegisteredConsumer: IConsumer<PetRegisteredEvent>
{
    readonly ILogger<PetRegisteredConsumer> _logger;
    public PetRegisteredConsumer(ILogger<PetRegisteredConsumer> logger) => _logger = logger;

    public Task Consume(ConsumeContext<PetRegisteredEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation("Audit received PetRegistered {PetId} Name={Name} Correlation={CorrelationId}",
            msg.PetId, msg.Name, msg.CorrelationId);

        // persist audit record or do light processing
        return Task.CompletedTask;
    }
}