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

        services.AddSearchCampaignAgents();

        services.AddScoped<SearchCampaignService>();
        services.AddScoped<ListingQualificationService>();
        services.AddScoped<ReconcileSearchCampaignService>();
        return services;
    }

    private static IServiceCollection AddSearchCampaignAgents(this IServiceCollection services)
    {
        foreach (var (contract, fulfiller) in AgentFulfillment)
        {
            services.AddScoped(contract, fulfiller);
        }

        return services;
    }

    /// <summary>
    /// The fulfillment rule: which implementation satisfies each agent contract.
    /// The OpenAI agents are fulfillers of the domain interfaces, not the
    /// abstraction itself. Hard-coded for now; this map is the place to make
    /// fulfillment configuration-driven (deterministic, mock, etc.).
    /// </summary>
    private static readonly IReadOnlyDictionary<Type, Type> AgentFulfillment =
        new Dictionary<Type, Type>
        {
            [typeof(IListingDiscoveryAgent)] = typeof(OpenAiListingDiscoveryAgent),
            [typeof(IListingItemizationAgent)] = typeof(OpenAiListingItemizationAgent),
            [typeof(IListingValuationAgent)] = typeof(OpenAiListingValuationAgent),
            [typeof(IListingQualificationAgent)] = typeof(OpenAiListingQualificationAgent),
        };
}
