using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class ListingItemizedHandler(SearchCampaignDbContext db, IMessageBus messageBus)
{
    public async Task HandleAsync(ListingItemizedMessage message, CancellationToken ct)
    {
        var listing = await db.Listings
            .SingleOrDefaultAsync(l => l.Id == message.ListingId, ct)
            ?? throw new KeyNotFoundException($"Listing {message.ListingId} was not found.");

        var analysisRun = new AnalysisRun();
        db.AnalysisRuns.Add(analysisRun);

        var instruction = await db.AnalysisInstructions
            .AsNoTracking()
            .Where(i => i.Kind == AnalysisInstructionKind.Itemization && i.IsActive)
            .OrderByDescending(i => i.Version)
            .FirstOrDefaultAsync(ct);

        var itemizationEvent = new ListingItemizationEvent
        {
            ListingId = listing.Id,
            Listing = listing,
            OccurredAt = DateTime.UtcNow,
            EvidenceJson = JsonSerializer.Serialize(message.Items),
            AnalysisRunId = 0,
            AnalysisRun = analysisRun,
            AnalysisInstructionId = instruction?.Id
        };

        foreach (var item in message.Items)
        {
            db.ItemizedProducts.Add(new ItemizedProduct
            {
                ListingId = listing.Id,
                Listing = listing,
                PartNumber = item.PartNumber,
                Condition = item.Condition,
                ListingItemizationEvent = itemizationEvent
            });
        }

        db.ListingItemizationEvents.Add(itemizationEvent);
        await db.SaveChangesAsync(ct);

        await messageBus.PublishAsync(new ListingValuationRequestMessage(message.ListingId, message.CorrelationId));
    }
}
