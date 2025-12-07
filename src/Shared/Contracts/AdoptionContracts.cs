namespace Shared.Contracts;

// Command/event to start adoption (published by UI or PetCatalog)
public record PetAdoptionRequested(Guid CorrelationId, Guid PetId, Guid OwnerId, DateTime RequestedAt);

// Commands & events used by saga and services
public record VerifyOwner(Guid CorrelationId, Guid OwnerId);
public record OwnerVerified(Guid CorrelationId, Guid OwnerId);
public record OwnerVerificationFailed(Guid CorrelationId, Guid OwnerId, string Reason);

public record MarkPetAsAdopted(Guid CorrelationId, Guid PetId);
public record PetAdopted(Guid CorrelationId, Guid PetId);
public record PetAdoptionFailed(Guid CorrelationId, Guid PetId, string Reason);

public record AdoptionCompleted(Guid CorrelationId, Guid PetId, Guid OwnerId, DateTime CompletedAt);
public record AdoptionRejected(Guid CorrelationId, Guid PetId, Guid OwnerId, string Reason, DateTime RejectedAt);
