using System.Threading.Tasks;
using MassTransit;
using Shared.Contracts;

namespace PetCatalog.Api.Consumers;

public class AdoptionCompletedConsumer:IConsumer<AdoptionCompleted>
{
    public Task Consume(ConsumeContext<AdoptionCompleted> context)
    {
        //In real life, Save the Saga Completion info to validation/audit log
        return Task.CompletedTask;
    }
}