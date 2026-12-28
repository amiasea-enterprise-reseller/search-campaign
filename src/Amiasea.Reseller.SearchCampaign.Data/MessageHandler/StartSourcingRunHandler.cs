using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class StartSourcingRunHandler(SearchCampaignDbContext db)
{
    public async Task HandleAsync(SourcingRunRequestMessage message, CancellationToken ct)
    {
        var campaign = await db.SearchCampaigns
            .SingleOrDefaultAsync(c => c.Id == message.SearchCampaignId, ct)
            ?? throw new KeyNotFoundException($"SearchCampaign {message.SearchCampaignId} was not found.");

        _ = campaign;

        await db.SaveChangesAsync(ct);
    }
}
