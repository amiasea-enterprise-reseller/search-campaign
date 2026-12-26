using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandlers;

public sealed class ItemizeListingHandler(
    SearchCampaignDbContext db,
    IListingItemizationAgent itemizationAgent,
    ContractEntityMapper mapper,
    IMessageBus messageBus,
    ILogger<ItemizeListingHandler> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task HandleAsync(ItemizeListingMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Itemizing listing. ListingId={ListingId}, CorrelationId={CorrelationId}",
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

        var listingRecord = mapper.ToRecord(listing);
        var campaignRecord = mapper.ToRecord(listing.SearchCampaign);

        var items = await itemizationAgent.ItemizeAsync(listingRecord, campaignRecord, ct);

        var itemizationEvent = new ListingItemizationEvent
        {
            ListingId = listing.Id,
            Listing = listing,
            OccurredAt = DateTime.UtcNow,
            EvidenceJson = JsonSerializer.Serialize(items, JsonOptions),
            AnalysisRunId = 0,
            AnalysisRun = null!
        };

        var analysisRun = new AnalysisRun
        {
            Id = 0,
            ListingItemizationEventId = 0,
            ListingValuationEventId = 0,
            ListingItemizationEvent = itemizationEvent,
            ListingValuationEvent = null!
        };

        itemizationEvent.AnalysisRun = analysisRun;

        db.ListingItemizationEvents.Add(itemizationEvent);
        db.AnalysisRuns.Add(analysisRun);

        foreach (var item in items)
        {
            db.ItemizedProducts.Add(new ItemizedProduct
            {
                ListingId = listing.Id,
                Listing = listing,
                PartNumber = item.PartNumber,
                Condition = item.Condition,
                ListingItemizationEventId = 0,
                ListingItemizationEvent = itemizationEvent
            });
        }

        await db.SaveChangesAsync(ct);

        var correlationId = command.CorrelationId ?? Guid.NewGuid().ToString("N");
        await messageBus.PublishAsync(new ValuateListingMessage(listing.Id, correlationId));
    }
}
