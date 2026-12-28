using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Amiasea.Reseller.Common.Provider.AI;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing;

public static class SearchCampaignProcessingServiceCollectionExtensions
{
    public static IServiceCollection AddSearchCampaignProcessing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddLlmClients(configuration);

        services.AddScoped<AnalysisInstructionProvider>();
        services.AddScoped<IListingDiscoveryAgent, OpenAiListingDiscoveryAgent>();
        services.AddScoped<IListingItemizationAgent, OpenAiListingItemizationAgent>();
        services.AddScoped<IListingValuationAgent, OpenAiListingValuationAgent>();
        services.AddScoped<IListingQualificationAgent, OpenAiListingQualificationAgent>();

        services.AddScoped<SearchCampaignService>();
        services.AddScoped<ListingQualificationService>();
        return services;
    }
}
