using Microsoft.EntityFrameworkCore;
using PetCatalog.Api.Domain;
using PetCatalog.Api.Interfaces;

namespace PetCatalog.Api.Infrastructure;

public class PetRepository:IPetRepository
{
    private readonly PetDbContext _db;
    public PetRepository(PetDbContext db) => _db = db;

    public async Task AddAsync(Pet pet)
    {
        _db.Pets.Add(pet);
        await _db.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(Guid id)
    {
        var e = await _db.Pets.FindAsync(id);
        if (e != null) { _db.Pets.Remove(e); await _db.SaveChangesAsync(); }
    }

    public Task<Pet?> GetAsync(Guid id) =>
        _db.Pets.FirstOrDefaultAsync(p => p.Id == id);
    
    public Task<IEnumerable<Pet>> ListAsync(int page=0, int pageSize=10, string? breed = null, bool? isAdopted = null)
    {
        var q = _db.Pets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(breed)) q = q.Where(p => p.Breed == breed);
        if (isAdopted.HasValue) q = q.Where(p => p.IsAdopted == isAdopted.Value);
        return Task.FromResult<IEnumerable<Pet>>(q.Skip((page - 1) * pageSize).Take(pageSize).ToList());
    }

    public async Task UpdateAsync(Pet pet)
    {
        _db.Pets.Update(pet);
        await _db.SaveChangesAsync();
    }
}