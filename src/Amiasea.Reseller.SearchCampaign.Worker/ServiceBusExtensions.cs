using Amiasea.Reseller.SearchCampaign.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Amiasea.Reseller.SearchCampaign.Worker;

public static class ServiceBusExtensions
{
    public static IServiceCollection AddMessagingWorker(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHostedService<SourcingWorker>();
        services.AddHostedService<CandidateListingsWorker>();
        services.AddHostedService<QualifyListingWorker>();
        services.AddHostedService<ItemizeListingWorker>();
        services.AddHostedService<ValuateListingWorker>();

        return services;
    }
}
