using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateSourceAssignmentHandler(SearchCampaignDbContext db)
{
    public async Task<SearchSourceRecord> HandleAsync(
        SourceAssignmentRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        var campaignExists = await db.SearchCampaigns
            .AnyAsync(item => item.Id == message.SearchCampaignId, cancellationToken);

        if (!campaignExists)
        {
            throw new KeyNotFoundException($"Search campaign {message.SearchCampaignId} was not found.");
        }

        var config = await db.SourceConfigs
            .Include(item => item.SourceProvider)
            .SingleOrDefaultAsync(item => item.Id == message.SourceConfigId, cancellationToken);

        if (config is null)
        {
            throw new KeyNotFoundException($"Source config {message.SourceConfigId} was not found.");
        }

        var assignment = new CampaignSourceAssignment
        {
            SearchCampaignId = message.SearchCampaignId,
            SourceConfigId = message.SourceConfigId,
            AssignmentInstructions = message.AssignmentInstructions,
            IsEnabled = message.IsEnabled
        };

        db.CampaignSourceAssignments.Add(assignment);
        await db.SaveChangesAsync(cancellationToken);

        return new SearchSourceRecord(
            config.Id,
            config.SourceProviderId,
            config.SourceProvider.Code,
            assignment.AssignmentInstructions);
    }
}
