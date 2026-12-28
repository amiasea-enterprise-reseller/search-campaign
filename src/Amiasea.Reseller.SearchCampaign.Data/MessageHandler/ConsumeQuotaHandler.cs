using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class ConsumeQuotaHandler(SearchCampaignDbContext db)
{
    public async Task<bool> HandleAsync(
        QuotaUsageRecordMessage message,
        CancellationToken cancellationToken)
    {
        var quota = await db.CampaignQuotas
            .FirstOrDefaultAsync(q => q.SearchCampaignId == message.CampaignId
                                   && q.SourceConfigId == message.SourceConfigId, cancellationToken);

        if (quota is null)
        {
            return false;
        }

        var usage = await db.CampaignQuotaUsages
            .FirstOrDefaultAsync(u => u.CampaignQuotaId == quota.Id
                                   && u.WindowStartsAt == message.PerRunWindowStart, cancellationToken);

        if (usage is null)
        {
            usage = new CampaignQuotaUsage
            {
                CampaignQuotaId = quota.Id,
                WindowStartsAt = message.PerRunWindowStart,
                UnitsConsumed = message.Units,
                UpdatedAt = DateTime.UtcNow
            };
            db.CampaignQuotaUsages.Add(usage);
        }
        else
        {
            usage.UnitsConsumed += message.Units;
            usage.UpdatedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
