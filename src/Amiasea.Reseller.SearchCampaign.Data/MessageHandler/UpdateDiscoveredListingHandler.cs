using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class UpdateDiscoveredListingHandler(SearchCampaignDbContext db)
{
    public async Task HandleAsync(DiscoveredListingModificationInfoMessage message, CancellationToken ct)
    {
        var listing = await db.Listings
            .SingleOrDefaultAsync(l => l.Id == message.Id, ct)
            ?? throw new KeyNotFoundException($"Listing {message.Id} was not found.");

        listing.ListingUrl = message.Listing.ListingUrl;
        listing.RawTitle = message.Listing.RawTitle;
        listing.RawDescription = message.Listing.RawDescription;
        listing.AskingPrice = message.Listing.AskingPrice;
        listing.CurrencyCode = message.Listing.CurrencyCode;
        listing.ExternalListingId = message.Listing.ExternalListingId;
        listing.SellerName = message.Listing.SellerName;

        await db.SaveChangesAsync(ct);
    }
}
