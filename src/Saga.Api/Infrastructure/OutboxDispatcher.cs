using System.Text.Json;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Saga.Api.Data;

namespace Saga.Api.Infrastructure;


public class OutboxDispatcher:BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<OutboxDispatcher> _logger;
    private readonly TimeSpan _pollInterval = TimeSpan.FromSeconds(2);
    private const int MaxBatch = 20;
    
    public OutboxDispatcher(IServiceProvider sp, ILogger<OutboxDispatcher> logger)
    {
        _sp = sp;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Dispatcher started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // create scope to get DbContext
                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<SagaDbContext>();
                var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

                // fetch pending messages (ProcessedAt == null), limit batch
                var pending = await db.OutboxMessages
                    .Where(x => x.ProcessedAt == null)
                    .OrderBy(x => x.OccurredAt)
                    .Take(MaxBatch)
                    .ToListAsync(stoppingToken);
                
                if (pending.Count == 0)
                {
                    await Task.Delay(_pollInterval, stoppingToken);
                    continue;
                }

                foreach (var msg in pending)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    try
                    {
                        _logger.LogInformation("Publishing Outbox {OutboxId} Type={Type}", msg.Id, msg.Type);

                        // resolve the message CLR type from stored type name
                        var msgType = Type.GetType(msg.Type ?? string.Empty);
                        
                        if (msgType == null)
                        {
                            _logger.LogWarning("Unknown message type {Type} for Outbox {Id}. Marking as processed to avoid infinite loop.", msg.Type, msg.Id);
                            msg.ProcessedAt = DateTime.UtcNow;
                            msg.Attempts++;
                            db.OutboxMessages.Update(msg);
                            await db.SaveChangesAsync(stoppingToken);
                            continue;
                        }
                        
                        // deserialize JSON payload into the appropriate type
                        var payloadObj = JsonSerializer.Deserialize(msg.Payload, msgType);
                        if (payloadObj == null)
                        {
                            _logger.LogWarning("Failed to deserialize payload for Outbox {Id}. Attempts={Attempts}", msg.Id, msg.Attempts);
                            msg.Attempts++;
                            db.OutboxMessages.Update(msg);
                            await db.SaveChangesAsync(stoppingToken);
                            continue;
                        }
                        
                        // publish to MassTransit using runtime type
                        await publishEndpoint.Publish(payloadObj, msgType, stoppingToken);
                        
                        // on success mark processed
                        msg.ProcessedAt = DateTime.UtcNow;
                        msg.Attempts++;
                        db.OutboxMessages.Update(msg);
                        await db.SaveChangesAsync(stoppingToken);
                    }
                    catch (Exception e)
                    {
                        // publish failed — increment attempts and log, leave ProcessedAt null to retry later
                        msg.Attempts++;
                        db.OutboxMessages.Update(msg);
                        await db.SaveChangesAsync(stoppingToken);
                        
                        // optional: if attempts exceed threshold, mark as failed or move to poison queue table
                        if (msg.Attempts > 10)
                        {
                            _logger.LogError("Outbox {Id} exceeded retry attempts. Marking as processed to avoid infinite retries.", msg.Id);
                            msg.ProcessedAt = DateTime.UtcNow;
                            db.OutboxMessages.Update(msg);
                            await db.SaveChangesAsync(stoppingToken);
                        }
                       
                    }
                }
            }
            catch (TaskCanceledException) { /* shutdown */ }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            // small delay to avoid tight-looping if there are always messages
            await Task.Delay(_pollInterval, stoppingToken);
        }
    }
}