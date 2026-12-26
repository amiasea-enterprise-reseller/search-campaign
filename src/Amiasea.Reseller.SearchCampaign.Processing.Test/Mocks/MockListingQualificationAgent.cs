using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test.Mocks;

public sealed class MockListingQualificationAgent : IListingQualificationAgent
{
    public Task<QualificationResult> QualifyAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        ListingValuationRecord? valuation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(new QualificationResult(
            IsQualified: true,
            Reason: "Mock qualification: listing passes all criteria."));
    }
}
