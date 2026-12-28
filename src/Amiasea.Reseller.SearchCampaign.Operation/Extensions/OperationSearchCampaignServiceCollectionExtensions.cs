using Wolverine;
using Amiasea.Reseller.SearchCampaign.Data;

namespace Microsoft.Extensions.DependencyInjection;

public static class OperationSearchCampaignServiceCollectionExtensions
{
    public static WolverineOptions AddSearchCampaignOperations(this WolverineOptions options)
    {
        options.AddSearchCampaignData();

        return options;
    }
}
