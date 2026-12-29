using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.ServiceBus;
using Wolverine;
using Wolverine.AzureServiceBus;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Amiasea.Reseller.SearchCampaign.Worker;
using Amiasea.Reseller.SearchCampaign.Job;
using Amiasea.Reseller.Common.Provider.AI;
using Amiasea.Reseller.Common.ServiceDefaults;

namespace Amiasea.Reseller.SearchCampaign.Worker;

public sealed class WolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.Discovery.IncludeAssembly(typeof(SearchCampaignProcessingExtension).Assembly);
        options.AddSearchCampaignData();

        options.CodeGeneration.AlwaysUseServiceLocationFor<SearchCampaignDbContext>();

        options.UseAzureServiceBusUsingNamedConnection("messaging")
            .SystemQueuesAreEnabled(false);

        options.PublishMessage<CampaignSourcingRequestMessage>()
            .ToAzureServiceBusQueue("sourcing");
        options.PublishMessage<ListingQualificationRequestMessage>()
            .ToAzureServiceBusQueue("listing-qualification");
        options.PublishMessage<ListingItemizationRequestMessage>()
            .ToAzureServiceBusQueue("listing-itemization");
        options.PublishMessage<ListingValuationRequestMessage>()
            .ToAzureServiceBusQueue("listing-valuation");
        options.PublishMessage<CandidateAnalysisRequestMessage>()
            .ToAzureServiceBusQueue("candidate-listings");

        options.Services.AddHostedService<SourcingWorker>();
        options.Services.AddHostedService<CandidateListingsWorker>();
        options.Services.AddHostedService<QualifyListingWorker>();
        options.Services.AddHostedService<ItemizeListingWorker>();
        options.Services.AddHostedService<ValuateListingWorker>();

        options.Services.AddOptions();
        options.Services.AddHttpClient();

        // Register LLM clients, agents, and processing services via IConfiguration read from config files
        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables();

        var bootstrap = configurationBuilder.Build();
        configurationBuilder.AddResellerAppConfiguration(bootstrap);
        var config = configurationBuilder.Build();

        options.Services.AddSingleton(
            new AgentInstructions(config, "SearchCampaign"));

        // The worker hub image runs its own Program.cs; telemetry is registered
        // here so it lives in the actual host process.
        options.Services.AddResellerTelemetry(config, "search-campaign-worker");

        options.Services.AddSearchCampaignProcessing(config);
        options.Services.AddSearchCampaignJobs(config);

        // Service Bus client registration (host worker doesn't call AddAzureServiceBusClient)
        options.Services.AddSingleton(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("messaging");
            return new ServiceBusClient(connectionString);
        });
    }
}
