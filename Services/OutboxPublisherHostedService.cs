using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using MedicinaFamilieMetrici.Data;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Services
{
    public class OutboxPublisherHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxPublisherHostedService> _logger;

        public OutboxPublisherHostedService(IServiceScopeFactory scopeFactory, ILogger<OutboxPublisherHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var pending = db.OutboxMessages
                        .Where(m => !m.Processed)
                        .OrderBy(m => m.OccurredAt)
                        .Take(50)
                        .ToList();

                    foreach (var msg in pending)
                    {
                        // TODO: replace with real publish to broker (Kafka/RabbitMQ/AzureSB)
                        _logger.LogInformation("Publishing outbox message {Id} type {Type}", msg.Id, msg.Type);

                        // pretend publish succeeded
                        msg.Processed = true;
                    }

                    if (pending.Count > 0)
                    {
                        await db.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Outbox publish failed");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}