using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class UpdateSearchCampaignHandler(SearchCampaignDbContext db)
{
    public async Task<SearchCampaignRecord?> HandleAsync(
        SearchCampaignModificationInfoMessage message,
        CancellationToken cancellationToken)
    {
        var campaign = await db.SearchCampaigns
            .SingleOrDefaultAsync(item => item.Id == message.Id, cancellationToken);

        if (campaign is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(message.Name))
        {
            campaign.Name = message.Name;
        }

        if (message.DiscoveryInstructions is not null)
        {
            campaign.DiscoveryInstructions = message.DiscoveryInstructions;
        }

        if (message.GlobalValuationPrompt is not null)
        {
            campaign.GlobalValuationPrompt = message.GlobalValuationPrompt;
        }

        if (message.MinimumTargetMargin is not null)
        {
            campaign.MinimumTargetMargin = message.MinimumTargetMargin;
        }

        if (message.IsActive is not null)
        {
            campaign.IsActive = message.IsActive.Value;
        }

        await db.SaveChangesAsync(cancellationToken);

        return new SearchCampaignRecord(
            campaign.Id,
            campaign.Name,
            campaign.DiscoveryInstructions,
            campaign.GlobalValuationPrompt,
            campaign.MinimumTargetMargin);
    }
}
