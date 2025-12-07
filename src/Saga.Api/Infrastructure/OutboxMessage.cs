using System.ComponentModel.DataAnnotations;

namespace Saga.Api.Infrastructure;

public class OutboxMessage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Service { get; set; } = "Saga.Api"; // optional
    public string Type { get; set; } = null!;
    public string Payload { get; set; } = null!;
    public string? Headers { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    public int Attempts { get; set; } = 0;
}