using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetListingsHandler(SearchCampaignDbContext db)
{
    public async Task<IReadOnlyList<ListingListItemRecord>> HandleAsync(
        ListingDirectoryQuery message,
        CancellationToken cancellationToken)
    {
        var listings = await db.Listings
            .AsNoTracking()
            .Include(listing => listing.ListingStatusWorkflow)
            .Where(listing => listing.SearchCampaignId == message.SearchCampaignId)
            .OrderByDescending(listing => listing.DiscoveredAt)
            .ToListAsync(cancellationToken);

        return listings
            .Select(listing => new ListingListItemRecord(
                listing.Id,
                listing.ListingUrl,
                listing.ExternalListingId,
                listing.RawTitle,
                listing.CurrencyCode,
                listing.AskingPrice,
                listing.TotalEstimatedResaleValue,
                ToStatusRecord(listing.ListingStatusWorkflow?.ListingStatus),
                listing.DiscoveredAt))
            .ToArray();
    }

    internal static ListingStatusRecord? ToStatusRecord(ListingStatus? status)
    {
        return status is { } value
            ? Enum.Parse<ListingStatusRecord>(value.ToString())
            : null;
    }
}
