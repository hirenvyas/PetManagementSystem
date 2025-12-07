using Microsoft.EntityFrameworkCore;
using Saga.Api.State;

namespace Saga.Api.Data;
using MassTransit.EntityFrameworkCoreIntegration;
public class SagaDbContext:DbContext
{
    public SagaDbContext(DbContextOptions<SagaDbContext> options)
        : base(options)
    {
    }
    public DbSet<AdoptionState> AdoptionStates => Set<AdoptionState>();
    public DbSet<Saga.Api.Infrastructure.OutboxMessage> OutboxMessages => Set<Saga.Api.Infrastructure.OutboxMessage>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map the saga state entity
        modelBuilder.Entity<AdoptionState>(entity =>
        {
            entity.HasKey(x => x.CorrelationId);

            entity.Property(x => x.CurrentState);
            entity.Property(x => x.PetId);
            entity.Property(x => x.OwnerId);
            entity.Property(x => x.StartTime);
            entity.Property(x => x.CompletedTime);
            entity.Property(x => x.LastError);

            // Concurrency token (MassTransit uses this)
            entity.Property(x => x.RowVersion)
                .IsRowVersion();
        });
        
        modelBuilder.Entity<Saga.Api.Infrastructure.OutboxMessage>(entity =>
        {
            entity.ToTable("SagaOutboxMessages");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Payload).IsRequired();
            entity.Property(x => x.Service);
            entity.Property(x => x.OccurredAt).IsRequired();
            entity.HasIndex(x => new { x.ProcessedAt, x.OccurredAt });
        });
    }
}