using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Mappings;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetSearchCampaignHandler(SearchCampaignDbContext db)
{
    public async Task<SearchCampaignAggregateRecord?> HandleAsync(
        SearchCampaignDetailsQuery message,
        CancellationToken cancellationToken)
    {
        var campaign = await db.SearchCampaigns
            .Include(item => item.Targets)
            .Include(item => item.SourceAssignments)
                .ThenInclude(assignment => assignment.SourceConfig)
                    .ThenInclude(config => config.SourceProvider)
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == message.CampaignId, cancellationToken);

        return campaign is null ? null : campaign.ToAggregateRecord();
    }
}
