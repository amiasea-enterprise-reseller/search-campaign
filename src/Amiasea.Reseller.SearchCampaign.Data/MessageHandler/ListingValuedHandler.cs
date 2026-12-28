using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class ListingValuedHandler(SearchCampaignDbContext db, IMessageBus messageBus)
{
    public async Task HandleAsync(ListingValuedMessage message, CancellationToken ct)
    {
        var listing = await db.Listings
            .SingleOrDefaultAsync(l => l.Id == message.ListingId, ct)
            ?? throw new KeyNotFoundException($"Listing {message.ListingId} was not found.");

        var itemizationEvent = await db.ListingItemizationEvents
            .Where(e => e.ListingId == listing.Id)
            .OrderByDescending(e => e.Id)
            .FirstOrDefaultAsync(ct);

        var analysisRun = itemizationEvent is null
            ? null
            : await db.AnalysisRuns.FirstOrDefaultAsync(r => r.Id == itemizationEvent.AnalysisRunId, ct);

        if (analysisRun is null)
        {
            analysisRun = new AnalysisRun();
            db.AnalysisRuns.Add(analysisRun);
        }

        var valuation = new ListingValuation
        {
            Value = (double)message.Valuation.Value,
            Justification = message.Valuation.Justification
        };
        db.ListingValuations.Add(valuation);

        var instruction = await db.AnalysisInstructions
            .AsNoTracking()
            .Where(i => i.Kind == AnalysisInstructionKind.Valuation && i.IsActive)
            .OrderByDescending(i => i.Version)
            .FirstOrDefaultAsync(ct);

        var valuationEvent = new ListingValuationEvent
        {
            ListingId = listing.Id,
            Listing = listing,
            OccurredAt = DateTime.UtcNow,
            EvidenceJson = JsonSerializer.Serialize(message.Valuation),
            AnalysisRunId = 0,
            AnalysisRun = analysisRun,
            ListingValuationId = 0,
            ListingValuation = valuation,
            AnalysisInstructionId = instruction?.Id
        };

        db.ListingValuationEvents.Add(valuationEvent);
        await db.SaveChangesAsync(ct);

        await messageBus.PublishAsync(new ListingQualificationRequestMessage(message.ListingId, message.CorrelationId));
    }
}
