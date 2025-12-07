using System.Text.Json;
using PetCatalog.Api.Domain;
using PetCatalog.Api.Infrastructure;
using PetCatalog.Api.Interfaces;
using Shared.Contracts;

namespace PetCatalog.Api.Application;

public class PetService:IPetService
{
    private readonly PetDbContext _db;
    private readonly ILogger<PetService> _logger;

    public PetService(PetDbContext db, ILogger<PetService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Guid> CreatePetAsync(CancellationToken ct = default)
    {
        // create domain entity
        var pet = new Pet
        {
            Id = Guid.NewGuid(),
            Name = "Hiren",
            Breed = "Dobber",
            DateOfBirth = DateTime.UtcNow
        };
        var correlationId = Guid.NewGuid();

        var ptEvent = new PetRegisteredEvent(
            correlationId,
            pet.Id,
            pet.Name,
            pet.Breed,
            pet.DateOfBirth,
            pet.IsAdopted,
            pet.ImageUrl,
            DateTime.UtcNow
        );
        
        // Use EF transaction so both writes happen atomically
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            _db.Pets.Add(pet);
            // create outbox row with CLR type name (assembly qualified)
            var outbox = new OutboxMessage
            {
                Type = typeof(PetRegisteredEvent).AssemblyQualifiedName ?? nameof(PetRegisteredEvent),
                Payload = JsonSerializer.Serialize(ptEvent),
                Headers = null,
                OccurredAt = ptEvent.OccurredAt,
                Service = "PetCatalog.Api"
            };  
            _db.OutboxMessages.Add(outbox);
            
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return correlationId;
        }
        catch (Exception e)
        {
            await tx.RollbackAsync(ct);
            throw;
        }
        
    }
}