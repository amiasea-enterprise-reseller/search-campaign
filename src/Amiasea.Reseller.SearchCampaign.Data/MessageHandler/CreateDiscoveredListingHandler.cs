using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateDiscoveredListingHandler(SearchCampaignDbContext db)
{
    public async Task<int> HandleAsync(DiscoveredListingRegistrationInfoMessage message, CancellationToken ct)
    {
        var listing = new Listing
        {
            SearchCampaignId = message.SearchCampaignId,
            SourceConfigId = message.SourceConfigId,
            ListingUrl = message.Listing.ListingUrl,
            RawTitle = message.Listing.RawTitle,
            RawDescription = message.Listing.RawDescription,
            AskingPrice = message.Listing.AskingPrice,
            CurrencyCode = message.Listing.CurrencyCode,
            ExternalListingId = message.Listing.ExternalListingId,
            SellerName = message.Listing.SellerName,
            DiscoveredAt = DateTime.UtcNow
        };

        db.Listings.Add(listing);
        await db.SaveChangesAsync(ct);
        return listing.Id;
    }
}
