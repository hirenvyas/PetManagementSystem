using PetCatalog.Api.Domain;

namespace PetCatalog.Api.Interfaces;

public interface IPetRepository
{
    Task AddAsync(Pet pet);
    Task DeleteAsync(Guid id);
    Task<Pet?> GetAsync(Guid id);
    Task<IEnumerable<Pet>> ListAsync(int page=0, int pageSize=10, string? breed = null, bool? isAdopted = null);
    Task UpdateAsync(Pet pet);
}