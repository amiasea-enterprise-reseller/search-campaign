using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.AI;

public interface IListingDiscoveryAgent
{
    Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken);
}
