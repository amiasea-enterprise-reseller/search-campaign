using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetSearchCampaignsHandler(SearchCampaignDbContext db)
{
    public async Task<IReadOnlyList<SearchCampaignRecord>> HandleAsync(
        SearchCampaignDirectoryQuery message,
        CancellationToken cancellationToken)
    {
        var campaigns = await db.SearchCampaigns
            .AsNoTracking()
            .OrderBy(campaign => campaign.Id)
            .ToListAsync(cancellationToken);

        return campaigns
            .Select(campaign => new SearchCampaignRecord(
                campaign.Id,
                campaign.Name,
                campaign.DiscoveryInstructions,
                campaign.GlobalValuationPrompt,
                campaign.MinimumTargetMargin))
            .ToArray();
    }
}
