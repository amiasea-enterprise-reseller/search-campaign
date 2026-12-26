using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.AI;

public interface IListingValuationAgent
{
    Task<ListingValuationRecord> ValuateAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        CancellationToken cancellationToken);
}

public sealed record ValuateListingRequest(ListingRecord Listing, SearchCampaignRecord Campaign, IReadOnlyList<ItemizedProductRecord> Items);

public sealed record ValuateListingResponse(decimal Value, string Justification);
