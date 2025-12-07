using System.Text.Json;
using MassTransit;
using Saga.Api.Data;
using Saga.Api.Infrastructure;
using Shared.Contracts;

namespace Saga.Api.Consumers;

public class PetRegisteredConsumer: IConsumer<PetRegisteredEvent>
{
    readonly ILogger<PetRegisteredConsumer> _logger;
    private readonly SagaDbContext _db;

    public PetRegisteredConsumer(SagaDbContext db, ILogger<PetRegisteredConsumer> logger)
    {
        _db = db;
        _logger = logger;
    } 

    public async Task Consume(ConsumeContext<PetRegisteredEvent> context)
    {
        try
        {
            var evt = new PetAdoptionRequested(context.Message.CorrelationId, context.Message.PetId,Guid.Empty, DateTime.UtcNow);
            var outbox = new OutboxMessage
            {
                Type = typeof(PetAdoptionRequested).AssemblyQualifiedName ?? nameof(PetAdoptionRequested),
                Payload = JsonSerializer.Serialize(evt),
                OccurredAt = evt.RequestedAt,
                Service = "Saga.Api"
            };

            // Save outbox in DB — same DB transaction as any other changes (if any)
            _db.OutboxMessages.Add(outbox);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}