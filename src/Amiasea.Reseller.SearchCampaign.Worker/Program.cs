using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.AzureServiceBus;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Amiasea.Reseller.SearchCampaign.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddAzureServiceBusClient("messaging");

builder.Services.AddSearchCampaignProcessing(builder.Configuration);

builder.Services.AddOptions<SearchCampaignSection>()
    .Bind(builder.Configuration.GetSection("SearchCampaign"))
    .ValidateOnStart();
builder.Services.AddScoped<SearchCampaignService>();
builder.Services.AddSingleton<IListingDiscoveryAgent, MockListingDiscoveryAgent>();

builder.UseWolverine(opts =>
{
    opts.Discovery.IncludeAssembly(typeof(SearchCampaignProcessingExtension).Assembly);

    opts.CodeGeneration.AlwaysUseServiceLocationFor<SearchCampaignDbContext>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<IListingDiscoveryAgent>();

    opts.UseAzureServiceBusUsingNamedConnection("messaging")
        .SystemQueuesAreEnabled(false);

    opts.PublishMessage<StartSearchCampaignMessage>()
        .ToAzureServiceBusQueue("sourcing");
    opts.PublishMessage<QualifyListingMessage>()
        .ToAzureServiceBusQueue("listing-qualification");
    opts.PublishMessage<ItemizeListingMessage>()
        .ToAzureServiceBusQueue("listing-itemization");
    opts.PublishMessage<ValuateListingMessage>()
        .ToAzureServiceBusQueue("listing-valuation");
    opts.PublishMessage<CandidateListingMessage>()
        .ToAzureServiceBusQueue("candidate-listings");
});

builder.Services.AddDbContext<SearchCampaignDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("search-campaign-db")));

builder.Build().Run();
