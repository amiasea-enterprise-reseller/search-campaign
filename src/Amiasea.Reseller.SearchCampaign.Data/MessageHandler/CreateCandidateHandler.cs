using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateCandidateHandler(SearchCampaignDbContext db)
{
    public async Task HandleAsync(CandidateRegistrationInfoMessage message, CancellationToken ct)
    {
        var listing = await db.Listings
            .SingleOrDefaultAsync(l => l.Id == message.ListingId, ct)
            ?? throw new KeyNotFoundException($"Listing {message.ListingId} was not found.");

        _ = message.Source;
        _ = message.ExternalListingId;

        await db.SaveChangesAsync(ct);
    }
}
