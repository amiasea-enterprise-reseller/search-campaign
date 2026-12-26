using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;

namespace Amiasea.Reseller.SearchCampaign.Processing;

public static class SearchCampaignProcessingServiceCollectionExtensions
{
    public static IServiceCollection AddSearchCampaignProcessing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<Mappings.ContractEntityMapper>();
        return services;
    }
}
