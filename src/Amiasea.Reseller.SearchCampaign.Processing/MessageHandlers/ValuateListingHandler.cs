using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandlers;

public sealed class ValuateListingHandler(
    SearchCampaignDbContext db,
    IListingValuationAgent valuationAgent,
    ContractEntityMapper mapper,
    IMessageBus messageBus,
    ILogger<ValuateListingHandler> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task HandleAsync(ValuateListingMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Valuating listing. ListingId={ListingId}, CorrelationId={CorrelationId}",
            command.DiscoveredListingId,
            command.CorrelationId);

        var listing = await db.Listings
            .Include(l => l.SearchCampaign)
            .SingleOrDefaultAsync(l => l.Id == command.DiscoveredListingId, ct)
            ?? throw new KeyNotFoundException($"Listing {command.DiscoveredListingId} was not found.");

        if (listing.SearchCampaign is null)
        {
            throw new InvalidOperationException($"Listing {command.DiscoveredListingId} belongs to a missing campaign.");
        }

        var itemizationEvent = await db.ListingItemizationEvents
            .Include(e => e.ItemizedProducts)
            .Where(e => e.ListingId == listing.Id)
            .OrderByDescending(e => e.OccurredAt)
            .SingleOrDefaultAsync(ct)
            ?? throw new InvalidOperationException($"Listing {listing.Id} has no itemization event to valuate.");

        var analysisRun = await db.AnalysisRuns
            .SingleOrDefaultAsync(r => r.ListingItemizationEventId == itemizationEvent.Id, ct)
            ?? throw new InvalidOperationException($"Listing {listing.Id} has no analysis run for its itemization event.");

        var listingRecord = mapper.ToRecord(listing);
        var campaignRecord = mapper.ToRecord(listing.SearchCampaign);

        var itemizedProducts = itemizationEvent.ItemizedProducts
            .Select(p => new ItemizedProductRecord(p.Id, p.ListingId, p.ListingItemizationEventId))
            .ToList();

        var valuation = await valuationAgent.ValuateAsync(
            listingRecord,
            campaignRecord,
            itemizedProducts,
            ct);

        var valuationEvent = new ListingValuationEvent
        {
            ListingId = listing.Id,
            Listing = listing,
            OccurredAt = DateTime.UtcNow,
            EvidenceJson = JsonSerializer.Serialize(
                new { Value = valuation.Value, Justification = valuation.Justification },
                JsonOptions),
            AnalysisRunId = 0,
            AnalysisRun = analysisRun,
            ListingValuationId = 0,
            ListingValuation = null!
        };

        var listingValuation = new ListingValuation
        {
            Value = (double)valuation.Value,
            Justification = valuation.Justification,
            ListingValuationEventId = 0,
            ListingValuationEvent = valuationEvent
        };

        valuationEvent.ListingValuation = listingValuation;
        analysisRun.ListingValuationEvent = valuationEvent;

        db.ListingValuationEvents.Add(valuationEvent);
        db.ListingValuations.Add(listingValuation);

        await db.SaveChangesAsync(ct);

        var correlationId = command.CorrelationId ?? Guid.NewGuid().ToString("N");
        await messageBus.PublishAsync(new QualifyListingMessage(listing.Id, correlationId));
    }
}
