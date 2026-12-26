using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing;

public sealed class SearchCampaignProcessingExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.Discovery.IncludeAssembly(typeof(SearchCampaignProcessingExtension).Assembly);
    }
}
