using Microsoft.EntityFrameworkCore;
using PetCatalog.Api.Domain;

namespace PetCatalog.Api.Infrastructure;

public class PetDbContext: DbContext
{
    public PetDbContext(DbContextOptions<PetDbContext> options) : base(options) { }

    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    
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
        
        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.ToTable("OutboxMessages");
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).IsRequired().HasMaxLength(200);
            b.Property(x => x.Payload).IsRequired();
            b.Property(x => x.Headers).HasColumnType("text");
            b.Property(x => x.OccurredAt).IsRequired();
            b.Property(x => x.ProcessedAt);
            b.Property(x => x.Attempts).HasDefaultValue(0);
            b.HasIndex(x => new { x.ProcessedAt, x.OccurredAt }); // helpful for queries
        });
    }
}