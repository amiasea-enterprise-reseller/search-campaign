using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class ListingQualificationService(
    SearchCampaignDbContext db,
    IListingQualificationAgent qualificationAgent,
    ContractEntityMapper mapper)
{
    public async Task QualifyAsync(
        int listingId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        var listing = await db.Listings
            .Include(l => l.SearchCampaign)
            .SingleOrDefaultAsync(l => l.Id == listingId, cancellationToken)
            ?? throw new KeyNotFoundException($"Listing {listingId} was not found.");

        if (listing.SearchCampaign is null || !listing.SearchCampaign.IsActive)
        {
            throw new InvalidOperationException($"Listing {listingId} belongs to an inactive or missing campaign.");
        }

        var itemizationEvent = await db.ListingItemizationEvents
            .Include(e => e.ItemizedProducts)
            .Where(e => e.ListingId == listing.Id)
            .OrderByDescending(e => e.OccurredAt)
            .SingleOrDefaultAsync(cancellationToken);

        var valuationEvent = await db.ListingValuationEvents
            .Include(e => e.ListingValuation)
            .Where(e => e.ListingId == listing.Id)
            .OrderByDescending(e => e.OccurredAt)
            .SingleOrDefaultAsync(cancellationToken);

        var campaignRecord = mapper.ToRecord(listing.SearchCampaign);
        var listingRecord = mapper.ToRecord(listing);

        var itemizedProducts = itemizationEvent is null
            ? []
            : itemizationEvent.ItemizedProducts
                .Select(p => new ItemizedProductRecord(p.Id, p.ListingId, p.ListingItemizationEventId))
                .ToList();

        var valuation = valuationEvent is null || valuationEvent.ListingValuation is null
            ? null
            : new ListingValuationRecord(
                valuationEvent.ListingValuation.Id,
                (decimal)valuationEvent.ListingValuation.Value,
                valuationEvent.ListingValuation.Justification);

        var result = await qualificationAgent.QualifyAsync(
            listingRecord,
            campaignRecord,
            itemizedProducts,
            valuation,
            cancellationToken);

        var newStatus = result.IsQualified ? ListingStatus.Qualified : ListingStatus.Rejected;
        ListingStatusTransitions.SetStatus(db, listing, newStatus, result.Reason);

        await db.SaveChangesAsync(cancellationToken);
    }
}
