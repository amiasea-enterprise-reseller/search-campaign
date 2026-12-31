using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Data;

namespace Amiasea.Reseller.SearchCampaign.Api.HealthChecks;

/// <summary>
/// Reports whether the API's critical dependencies are reachable: the SQL
/// database and, when a messaging connection string is configured, Azure
/// Service Bus. Each probe is retried briefly so transient startup states
/// (emulators warming up, connections still being established) do not
/// flap health. Database readiness also verifies that the SearchCampaign
/// schema has been migrated, so queries do not fail with missing tables.
/// </summary>
public sealed class SearchCampaignDependencyHealthCheck(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<SearchCampaignDependencyHealthCheck> logger) : IHealthCheck
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(1);

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var failures = new List<string>();

        if (!await ProbeDatabaseAsync(cancellationToken))
        {
            failures.Add("database is not reachable");
        }

        var messagingConnectionString = configuration.GetConnectionString("messaging");
        if (!string.IsNullOrWhiteSpace(messagingConnectionString) &&
            !await ProbeServiceBusAsync(messagingConnectionString, cancellationToken))
        {
            failures.Add("Azure Service Bus is not reachable");
        }

        return failures.Count == 0
            ? HealthCheckResult.Healthy("Database and messaging dependencies are reachable.")
            : HealthCheckResult.Unhealthy(string.Join("; ", failures));
    }

    private async Task<bool> ProbeDatabaseAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<SearchCampaignDbContext>();
                if (!await db.Database.CanConnectAsync(cancellationToken))
                {
                    return false;
                }

                // Ensure schema migrations have completed.
                _ = await db.SourceProviders.CountAsync(cancellationToken);
                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Database health probe attempt {Attempt} failed.", attempt);
            }

            if (attempt < MaxAttempts)
            {
                await Task.Delay(RetryDelay, cancellationToken);
            }
        }

        return false;
    }

    private async Task<bool> ProbeServiceBusAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await using var client = new ServiceBusClient(connectionString);
                var receiver = client.CreateReceiver("sourcing");
                // Peek on an empty queue returns null but still proves
                // the namespace is reachable and the queue exists.
                await receiver.PeekMessageAsync(cancellationToken: cancellationToken);

                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Service Bus health probe attempt {Attempt} failed.", attempt);
            }

            if (attempt < MaxAttempts)
            {
                await Task.Delay(RetryDelay, cancellationToken);
            }
        }

        return false;
    }
}
