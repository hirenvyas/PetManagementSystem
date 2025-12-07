using MassTransit;
using PetCatalog.Api.Infrastructure;
using Shared.Contracts;

namespace PetCatalog.Api.Consumers;

public class MarkPetAsAdoptedConsumer: IConsumer<MarkPetAsAdopted>
{
    private readonly PetDbContext _db;
    public MarkPetAsAdoptedConsumer(PetDbContext db) => _db = db;
    
    public async Task Consume(ConsumeContext<MarkPetAsAdopted> context)
    {
        var pet = await _db.Pets.FindAsync(context.Message.PetId);
        if (pet == null)
        {
            await context.Publish(new PetAdoptionFailed(context.Message.CorrelationId, context.Message.PetId, "Pet not found"));
            return;
        }

        pet.IsAdopted = true;
        await _db.SaveChangesAsync();

        await context.Publish(new PetAdopted(context.Message.CorrelationId, context.Message.PetId));
    }
}