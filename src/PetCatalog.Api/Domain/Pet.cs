namespace PetCatalog.Api.Domain;

public class Pet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public string? Breed { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public bool IsAdopted { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}