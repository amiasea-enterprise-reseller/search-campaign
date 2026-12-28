using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class ListingRecordHandler(SearchCampaignDbContext db)
{
    public async Task<ListingProcessingResult> HandleAsync(ListingProcessingContext message, CancellationToken ct)
    {
        var listing = await db.Listings
            .AsNoTracking()
            .Include(l => l.SearchCampaign)
            .Include(l => l.ItemizedProducts)
            .FirstOrDefaultAsync(l => l.Id == message.ListingId, ct);

        if (listing is null)
        {
            return new ListingProcessingResult(null, null, [], null, null);
        }

        var campaign = listing.SearchCampaign;
        var listingRecord = new ListingRecord(
            listing.Id,
            listing.SearchCampaignId,
            listing.SourceConfigId,
            listing.ListingUrl,
            listing.ExternalListingId,
            listing.RawTitle,
            listing.RawDescription,
            listing.CurrencyCode,
            listing.AskingPrice,
            listing.PostedAt,
            listing.EndsAt,
            listing.SellerName,
            listing.ContactEmail,
            listing.ContactPhone,
            listing.DirectMessageUrl,
            listing.TotalEstimatedResaleValue,
            listing.DiscoveredAt);

        var campaignRecord = new SearchCampaignRecord(
            campaign.Id,
            campaign.Name,
            campaign.DiscoveryInstructions,
            campaign.GlobalValuationPrompt,
            campaign.MinimumTargetMargin);

        var items = listing.ItemizedProducts
            .Select(p => new ItemizedProductRecord(
                p.Id,
                p.ListingId,
                p.ListingItemizationEventId,
                p.PartNumber,
                p.Condition))
            .ToArray();

        var lastItemizationEvent = await db.ListingItemizationEvents
            .AsNoTracking()
            .Where(e => e.ListingId == listing.Id)
            .OrderByDescending(e => e.Id)
            .FirstOrDefaultAsync(ct);

        var lastValuationEvent = await db.ListingValuationEvents
            .AsNoTracking()
            .Where(e => e.ListingId == listing.Id)
            .OrderByDescending(e => e.Id)
            .FirstOrDefaultAsync(ct);

        ListingValuationRecord? valuation = null;
        if (lastValuationEvent is not null)
        {
            var valuationEntity = await db.ListingValuations
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == lastValuationEvent.ListingValuationId, ct);
            if (valuationEntity is not null)
            {
                valuation = new ListingValuationRecord(
                    valuationEntity.Id,
                    (decimal)valuationEntity.Value,
                    valuationEntity.Justification);
            }
        }

        int? analysisRunId;
        if (lastItemizationEvent is not null && lastValuationEvent is not null)
        {
            analysisRunId = lastItemizationEvent.Id > lastValuationEvent.Id
                ? lastItemizationEvent.AnalysisRunId
                : lastValuationEvent.AnalysisRunId;
        }
        else
        {
            analysisRunId = lastItemizationEvent?.AnalysisRunId ?? lastValuationEvent?.AnalysisRunId;
        }

        return new ListingProcessingResult(listingRecord, campaignRecord, items, valuation, analysisRunId);
    }
}
