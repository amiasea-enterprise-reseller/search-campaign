using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.AI;

public interface IListingQualificationAgent
{
    Task<QualificationResult> QualifyAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        ListingValuationRecord? valuation,
        CancellationToken cancellationToken);
}

public sealed record QualificationResult(
    bool IsQualified,
    string Reason);
