using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Amiasea.Reseller.SearchCampaign.Api.HealthChecks;
using Amiasea.Reseller.SearchCampaign.Data;

namespace Amiasea.Reseller.SearchCampaign.Api.Extensions;

public sealed class SearchCampaignWolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.AddSearchCampaignOperations();

        options.CodeGeneration.AlwaysUseServiceLocationFor<SearchCampaignDbContext>();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        options.AddSearchCampaignMessaging(configuration);

        // The API host image runs its own Program.cs; telemetry is registered
        // here so it lives in the actual host process.
        options.Services.AddResellerTelemetry(configuration, "search-campaign-api");

        options.Services
            .AddHealthChecks()
            .AddCheck<SearchCampaignDependencyHealthCheck>("search-campaign-dependencies");

        options.Services
            .AddGraphQLServer("search-campaign")
            .AddOperationTypes();
    }
}
