using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using Amiasea.Reseller.Common.Provider.AI;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing;

public static class SearchCampaignProcessingServiceCollectionExtensions
{
    public static IServiceCollection AddSearchCampaignProcessing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions();
        services.AddHttpClient();
        services.Configure<LiteLlmOptions>(configuration.GetSection(LiteLlmOptions.SectionName));

        services.AddScoped(sp =>
        {
            var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
            var options = sp.GetRequiredService<IOptions<LiteLlmOptions>>().Value;
            return new LiteLlmProvider<ItemizeListingRequest, ItemizeListingResponse>(httpClient, options);
        });
        services.AddScoped(sp =>
        {
            var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
            var options = sp.GetRequiredService<IOptions<LiteLlmOptions>>().Value;
            return new LiteLlmProvider<ValuateListingRequest, ValuateListingResponse>(httpClient, options);
        });

        services.AddScoped<IListingItemizationAgent, LiteLlmListingItemizationAgent>();
        services.AddScoped<IListingValuationAgent, LiteLlmListingValuationAgent>();

        services.AddScoped<Mappings.ContractEntityMapper>();
        services.AddScoped<CampaignQuotaService>();
        services.AddScoped<SearchCampaignService>();
        services.AddScoped<ListingQualificationService>();
        return services;
    }
}
