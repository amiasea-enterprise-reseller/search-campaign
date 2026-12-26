using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

internal static class ListingStatusTransitions
{
    public static void SetStatus(
        SearchCampaignDbContext db,
        Listing listing,
        ListingStatus status,
        string reason)
    {
        var current = listing.ListingStatusWorkflow?.ListingStatus;
        if (current == status)
        {
            return;
        }

        var changedAt = DateTime.UtcNow;
        var workflow = new ListingStatusWorkflow
        {
            Id = 0,
            ListingId = listing.Id,
            Listing = listing,
            ListingStatus = status,
            PeriodStart = changedAt,
            PeriodEnd = changedAt
        };
        db.ListingStatusWorkflows.Add(workflow);
        listing.ListingStatusWorkflow = workflow;
        listing.ListingStatusWorkflowId = workflow.Id;
    }
}
