using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class UpdateListingStatusHandler(SearchCampaignDbContext db)
{
    public async Task HandleAsync(ListingStatusModificationInfoMessage message, CancellationToken ct)
    {
        var listing = await db.Listings
            .Include(l => l.ListingStatusWorkflow)
            .SingleOrDefaultAsync(l => l.Id == message.ListingId, ct)
            ?? throw new KeyNotFoundException($"Listing {message.ListingId} was not found.");

        var status = ToEntityStatus(message.Status);
        var workflow = listing.ListingStatusWorkflow;
        if (workflow is null)
        {
            workflow = new ListingStatusWorkflow
            {
                Id = 0,
                ListingId = listing.Id,
                ListingStatus = status,
                AnalysisRunId = message.AnalysisRunId
            };
            db.ListingStatusWorkflows.Add(workflow);
            await db.SaveChangesAsync(ct);

            listing.ListingStatusWorkflowId = workflow.Id;
        }
        else
        {
            workflow.ListingStatus = status;
            workflow.AnalysisRunId = message.AnalysisRunId;
        }

        await db.SaveChangesAsync(ct);
    }

    private static ListingStatus ToEntityStatus(ListingStatusRecord status) => status switch
    {
        ListingStatusRecord.Discovered => ListingStatus.Discovered,
        ListingStatusRecord.Qualified => ListingStatus.Qualified,
        ListingStatusRecord.Rejected => ListingStatus.Rejected,
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };
}
