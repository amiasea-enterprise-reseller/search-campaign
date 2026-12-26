using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Worker;

public sealed class MockListingDiscoveryAgent : IListingDiscoveryAgent
{
    public Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var results = new List<DiscoveredListingRecord>
        {
            new(
                $"https://example.test/listings/{target.FuzzyQuery.Replace(" ", "-").ToLowerInvariant()}-lot",
                $"Discovered: {target.FuzzyQuery}",
                $"Discovered listing for {target.FuzzyQuery} on example.test.",
                target.EstimatedResaleValue,
                "USD",
                $"example-test-{target.Id}",
                "TestSeller")
        };

        return Task.FromResult<IReadOnlyList<DiscoveredListingRecord>>(results);
    }
}
