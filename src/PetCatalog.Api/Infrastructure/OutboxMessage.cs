using System.ComponentModel.DataAnnotations;

namespace PetCatalog.Api.Infrastructure;

public class OutboxMessage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// CLR event type or a simple logical name (e.g. "PetRegistered")
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// JSON payload of the event
    /// </summary>
    public string Payload { get; set; } = null!;

    /// <summary>
    /// Optional headers (serialized) — useful e.g. for correlation id, content-type, etc.
    /// </summary>
    public string? Headers { get; set; }

    /// <summary>
    /// When the event was created (from the domain action)
    /// </summary>
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the event was successfully published to the broker.
    /// Null means "not yet published".
    /// </summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>
    /// Optional: number of attempts made to publish this message
    /// </summary>
    public int Attempts { get; set; } = 0;
    
    public string Service { get; set; }
}