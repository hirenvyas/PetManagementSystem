using System.ComponentModel.DataAnnotations;
using MassTransit;

namespace Saga.Api.State;

public class AdoptionState: SagaStateMachineInstance
{
    [Key]
    public Guid CorrelationId { get; set; }

    public string? CurrentState { get; set; }

    public Guid PetId { get; set; }
    public Guid OwnerId { get; set; }

    public DateTime? StartTime { get; set; }
    public DateTime? CompletedTime { get; set; }
    public string? LastError { get; set; }

    // concurrency token
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}