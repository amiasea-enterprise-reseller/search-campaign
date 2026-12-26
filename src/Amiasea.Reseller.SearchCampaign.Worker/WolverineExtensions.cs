using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.ServiceBus;
using Wolverine;
using Wolverine.AzureServiceBus;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.MessageHandlers;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Amiasea.Reseller.SearchCampaign.Worker;

namespace Amiasea.Reseller.SearchCampaign.Worker;

public sealed class WolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        // Discover handlers from the Processing assembly
        options.Discovery.IncludeAssembly(typeof(SearchCampaignProcessingExtension).Assembly);

        // Service location for scoped services
        options.CodeGeneration.AlwaysUseServiceLocationFor<SearchCampaignDbContext>();
        options.CodeGeneration.AlwaysUseServiceLocationFor<IListingDiscoveryAgent>();

        // Service Bus configuration
        options.UseAzureServiceBusUsingNamedConnection("messaging")
            .SystemQueuesAreEnabled(false);

        // Message routing
        options.PublishMessage<StartSearchCampaignMessage>()
            .ToAzureServiceBusQueue("sourcing");
        options.PublishMessage<QualifyListingMessage>()
            .ToAzureServiceBusQueue("listing-qualification");
        options.PublishMessage<ItemizeListingMessage>()
            .ToAzureServiceBusQueue("listing-itemization");
        options.PublishMessage<ValuateListingMessage>()
            .ToAzureServiceBusQueue("listing-valuation");
        options.PublishMessage<CandidateListingMessage>()
            .ToAzureServiceBusQueue("candidate-listings");

        // Service registration
        options.Services.AddHostedService<SourcingWorker>();
        options.Services.AddHostedService<CandidateListingsWorker>();
        options.Services.AddHostedService<QualifyListingWorker>();
        options.Services.AddHostedService<ItemizeListingWorker>();
        options.Services.AddHostedService<ValuateListingWorker>();

        options.Services.AddSingleton<IListingDiscoveryAgent, MockListingDiscoveryAgent>();
        options.Services.AddSingleton<IListingQualificationAgent, MockListingQualificationAgent>();
        options.Services.AddScoped<CampaignQuotaService>();
        options.Services.AddScoped<SearchCampaignService>();
        options.Services.AddScoped<ListingQualificationService>();
        options.Services.AddScoped<ContractEntityMapper>();

        // DbContext registration
        options.Services.AddDbContext<SearchCampaignDbContext>((sp, opts) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            opts.UseSqlServer(config.GetConnectionString("reseller"));
        });

        // Service Bus client registration (host worker doesn't call AddAzureServiceBusClient)
        options.Services.AddSingleton(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var connectionString = config.GetConnectionString("messaging");
            return new ServiceBusClient(connectionString);
        });
    }
}
