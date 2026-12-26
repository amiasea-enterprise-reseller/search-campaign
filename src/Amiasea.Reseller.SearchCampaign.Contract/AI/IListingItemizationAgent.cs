using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.AI;

public interface IListingItemizationAgent
{
    Task<IReadOnlyList<ItemizedProductDto>> ItemizeAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        CancellationToken cancellationToken);
}

public sealed record ItemizedProductDto(string? PartNumber, string? Condition);

public sealed record ItemizeListingRequest(ListingRecord Listing, SearchCampaignRecord Campaign);

public sealed record ItemizeListingResponse(IReadOnlyList<ItemizedProductDto> Items);
