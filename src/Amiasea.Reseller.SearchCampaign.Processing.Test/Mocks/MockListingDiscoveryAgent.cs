using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Seeding;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test.Mocks;

public sealed class MockListingDiscoveryAgent : IListingDiscoveryAgent
{
    public Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var results = PanasonicCampaignSeed.MockAiSearchResults(target);
        return Task.FromResult<IReadOnlyList<DiscoveredListingRecord>>(
            results.Concat(results).ToArray());
    }
}
