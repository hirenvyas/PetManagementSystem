using MassTransit;
using Shared.Contracts;

namespace Saga.Api.State;

public class AdoptionStateMachine:MassTransitStateMachine<AdoptionState>
{
    public MassTransit.State AwaitingOwnerVerification { get; private set; }
    public MassTransit.State AwaitingPetAdoption { get; private set; }
    public MassTransit.State Completed { get; private set; }
    public MassTransit.State Rejected { get; private set; }

    public Event<PetAdoptionRequested> PetAdoptionRequestedEvent { get; private set; }
    public Event<OwnerVerified> OwnerVerifiedEvent { get; private set; }
    public Event<OwnerVerificationFailed> OwnerVerificationFailedEvent { get; private set; }
    public Event<PetAdopted> PetAdoptedEvent { get; private set; }
    public Event<PetAdoptionFailed> PetAdoptionFailedEvent { get; private set; }

    public AdoptionStateMachine()
    {
        InstanceState(x => x.CurrentState);
        Event(() => PetAdoptionRequestedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => OwnerVerifiedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => OwnerVerificationFailedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => PetAdoptedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => PetAdoptionFailedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

        Initially(
            When(PetAdoptionRequestedEvent)
                .Then(context =>
                {
                    context.Saga.PetId = context.Message.PetId;
                    context.Saga.OwnerId = context.Message.OwnerId;
                    context.Saga.StartTime = context.Message.RequestedAt;
                })
                .ThenAsync(context => context.Publish(new VerifyOwner(context.Saga.CorrelationId, context.Saga.OwnerId)))
                .TransitionTo(AwaitingOwnerVerification)
        );
        
        During(AwaitingOwnerVerification,
            When(OwnerVerifiedEvent)
                .Then(context =>
                {
                    context.Saga.CompletedTime = DateTime.UtcNow;
                })
                .ThenAsync(context => context.Publish(new MarkPetAsAdopted(context.Saga.CorrelationId, context.Saga.PetId)))
                .TransitionTo(AwaitingPetAdoption),

            When(OwnerVerificationFailedEvent)
                .Then(context => context.Saga.LastError = "Owner verification failed")
                .ThenAsync(async context =>
                {
                    await context.Publish(new AdoptionRejected(context.Saga.CorrelationId, context.Saga.PetId, context.Saga.OwnerId, "Owner verification failed", DateTime.UtcNow));
                })
                .TransitionTo(Rejected)
                .Finalize()
        );
        
        During(AwaitingPetAdoption,
            When(PetAdoptedEvent)
                .Then(context =>
                {
                    context.Saga.CompletedTime = DateTime.UtcNow;
                })
                .ThenAsync(async context =>
                {
                    await context.Publish(new AdoptionCompleted(context.Saga.CorrelationId, context.Saga.PetId, context.Saga.OwnerId, DateTime.UtcNow));
                })
                .TransitionTo(Completed)
                .Finalize(),

            When(PetAdoptionFailedEvent)
                .Then(context => context.Saga.LastError = "Pet adoption failed")
                .ThenAsync(async context =>
                {
                    await context.Publish(new AdoptionRejected(context.Saga.CorrelationId, context.Saga.PetId, context.Saga.OwnerId, "Pet adoption failed", DateTime.UtcNow));
                })
                .TransitionTo(Rejected)
                .Finalize()
        );

        SetCompletedWhenFinalized();
    }
}