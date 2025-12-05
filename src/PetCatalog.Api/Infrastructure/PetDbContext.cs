using Microsoft.EntityFrameworkCore;
using PetCatalog.Api.Domain;

namespace PetCatalog.Api.Infrastructure;

public class PetDbContext: DbContext
{
    public PetDbContext(DbContextOptions<PetDbContext> options) : base(options) { }

    public DbSet<Pet> Pets => Set<Pet>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pet>(b =>
        {
            b.ToTable("Pets");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Breed).HasMaxLength(200);
            b.Property(x => x.IsAdopted).HasDefaultValue(false);
            b.Property(x => x.CreatedAt).HasDefaultValueSql("now()");// harmless for in-memory
        });
    }
}