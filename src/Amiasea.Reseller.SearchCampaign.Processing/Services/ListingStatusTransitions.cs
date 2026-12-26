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
        if (listing.Status == status)
        {
            return;
        }

        var changedAt = DateTime.UtcNow;
        db.ListingStatusWorkflows.Add(new ListingStatusWorkflow
        {
            Id = 0,
            ListingStatus = status,
            AnalysisRunId = 0,
            AnalysisRun = null!,
            PeriodStart = changedAt,
            PeriodEnd = changedAt
        });
        listing.Status = status;
        listing.StatusChangedAt = changedAt;
    }
}
