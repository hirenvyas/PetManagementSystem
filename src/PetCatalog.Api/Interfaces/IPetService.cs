namespace PetCatalog.Api.Interfaces;

public interface IPetService
{
    Task<Guid> CreatePetAsync(CancellationToken ct = default);
}