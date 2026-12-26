using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Worker;

using Microsoft.Extensions.Options;
using Amiasea.Reseller.SearchCampaign.Data;

public sealed class MockListingQualificationAgent(IOptions<SearchCampaignSection> options) : IListingQualificationAgent
{
    private readonly decimal _threshold = options.Value.ValuationThreshold;
    public Task<QualificationResult> QualifyAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        ListingValuationRecord? valuation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (itemizedProducts is null || itemizedProducts.Count == 0)
        {
            return Task.FromResult(new QualificationResult(
                IsQualified: false,
                Reason: "Mock qualification: listing has no itemized products."));
        }

        if (valuation is null)
        {
            return Task.FromResult(new QualificationResult(
                IsQualified: false,
                Reason: "Mock qualification: listing has no valuation."));
        }

        if (valuation.Value < _threshold)
        {
            return Task.FromResult(new QualificationResult(
                IsQualified: false,
                Reason: $"Mock qualification: valuation {valuation.Value} below threshold {_threshold}."));
        }

        // Qualify all listings that have been itemized and valued, for testing
        return Task.FromResult(new QualificationResult(
            IsQualified: true,
            Reason: "Mock qualification: listing passes all criteria."));
    }
}
