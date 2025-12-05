namespace PetCatalog.Api.Contracts;

public record PetRegisteredEvent(Guid CorrelationId,
    Guid PetId,
    string Name,
    string? Breed,
    DateTime? DateOfBirth,
    bool IsAdopted,
    string? ImageUrl,
    DateTime OccurredAt);