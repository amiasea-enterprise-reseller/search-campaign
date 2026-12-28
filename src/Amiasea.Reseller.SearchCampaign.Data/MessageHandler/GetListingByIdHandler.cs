using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetListingByIdHandler(SearchCampaignDbContext db)
{
    public async Task<ListingDetailRecord?> HandleAsync(
        ListingDetailsQuery message,
        CancellationToken cancellationToken)
    {
        var listing = await db.Listings
            .AsNoTracking()
            .Include(item => item.ListingStatusWorkflow)
            .SingleOrDefaultAsync(item => item.Id == message.ListingId, cancellationToken);

        if (listing is null)
        {
            return null;
        }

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

        var events = await db.ListingAnalysisEvents
            .AsNoTracking()
            .Where(item => item.ListingId == listing.Id)
            .OrderBy(item => item.Id)
            .ToListAsync(cancellationToken);

        var itemizationEventIds = events
            .OfType<ListingItemizationEvent>()
            .Select(item => item.Id)
            .ToArray();

        var items = await db.ItemizedProducts
            .AsNoTracking()
            .Where(item => itemizationEventIds.Contains(item.ListingItemizationEventId))
            .ToListAsync(cancellationToken);

        var valuationIds = events
            .OfType<ListingValuationEvent>()
            .Select(item => item.ListingValuationId)
            .ToArray();

        var valuations = await db.ListingValuations
            .AsNoTracking()
            .Where(item => valuationIds.Contains(item.Id))
            .ToListAsync(cancellationToken);

        var analysisRuns = events
            .GroupBy(item => item.AnalysisRunId)
            .OrderBy(group => group.Key)
            .Select(group => new AnalysisRunDetailRecord(
                group.Key,
                group.Select(item => MapEvent(item, items, valuations)).ToArray()))
            .ToArray();

        return new ListingDetailRecord(
            listingRecord,
            GetListingsHandler.ToStatusRecord(listing.ListingStatusWorkflow?.ListingStatus),
            analysisRuns);
    }

    private static AnalysisEventRecord MapEvent(
        ListingAnalysisEvent analysisEvent,
        IReadOnlyList<ItemizedProduct> items,
        IReadOnlyList<ListingValuation> valuations)
    {
        var kind = analysisEvent switch
        {
            ListingItemizationEvent => "Itemization",
            ListingValuationEvent => "Valuation",
            _ => "Analysis"
        };

        var eventItems = analysisEvent is ListingItemizationEvent itemizationEvent
            ? items
                .Where(item => item.ListingItemizationEventId == itemizationEvent.Id)
                .Select(item => new ItemizedProductRecord(
                    item.Id,
                    item.ListingId,
                    item.ListingItemizationEventId,
                    item.PartNumber,
                    item.Condition))
                .ToArray()
            : [];

        ListingValuationRecord? valuation = null;
        if (analysisEvent is ListingValuationEvent valuationEvent)
        {
            var valuationEntity = valuations.FirstOrDefault(item => item.Id == valuationEvent.ListingValuationId);
            if (valuationEntity is not null)
            {
                valuation = new ListingValuationRecord(
                    valuationEntity.Id,
                    (decimal)valuationEntity.Value,
                    valuationEntity.Justification);
            }
        }

        return new AnalysisEventRecord(
            analysisEvent.Id,
            kind,
            analysisEvent.OccurredAt,
            analysisEvent.EvidenceJson,
            analysisEvent.AnalysisInstructionId,
            eventItems,
            valuation);
    }
}
