using Microsoft.EntityFrameworkCore;
using Moq;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Amiasea.Reseller.SearchCampaign.Data.MessageHandler;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Fixtures;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Mocks;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Seeding;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test;

[Collection(SearchCampaignTestCollection.Name)]
public sealed class ListingQualificationServiceIntegrationTests(
    SearchCampaignDiscoveryTestFixture fixture)
{
    [Fact]
    public async Task Qualification_Produces_Qualified_Listing()
    {
        await fixture.ResetAsync();
        await using var db = fixture.CreateDbContext();
        var campaign = PanasonicCampaignSeed.CreateActiveCampaign();
        db.SearchCampaigns.Add(campaign);
        await db.SaveChangesAsync();

        // First discover listings, routing data messages to the real Data handlers
        var discoveryBus = new Mock<IMessageBus>();
        discoveryBus
            .Setup(bus => bus.InvokeAsync<SearchCampaignAggregateRecord>(
                It.IsAny<SearchCampaignDetailsQuery>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                GetCampaignAsync((SearchCampaignDetailsQuery)message, ct));
        discoveryBus
            .Setup(bus => bus.InvokeAsync<ListingIdentitySet>(
                It.IsAny<ExistingListingIdentitiesQuery>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                new GetExistingListingIdentitiesHandler(db).HandleAsync(
                    (ExistingListingIdentitiesQuery)message, ct));
        discoveryBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<QuotaUsageRecordMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((QuotaUsageRecordMessage message, DeliveryOptions _) =>
                new ValueTask(ConsumeQuotaAsync(message)));
        discoveryBus
            .Setup(bus => bus.InvokeAsync<int>(
                It.IsAny<DiscoveredListingRegistrationInfoMessage>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                new CreateDiscoveredListingHandler(db).HandleAsync(
                    (DiscoveredListingRegistrationInfoMessage)message, ct));

        discoveryBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<CandidateRegistrationInfoMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((CandidateRegistrationInfoMessage message, DeliveryOptions _) =>
                new ValueTask(
                    new CreateCandidateHandler(db).HandleAsync(message, CancellationToken.None)));

        var discoveryService = new SearchCampaignService(
            new MockListingDiscoveryAgent(),
            discoveryBus.Object);

        await discoveryService.DiscoverAsync(campaign.Id, "qualification-test", CancellationToken.None);

        var listing = await db.Listings
            .Where(l => l.SearchCampaignId == campaign.Id)
            .OrderBy(l => l.Id)
            .FirstAsync();

        var analysisRun = new AnalysisRun();

        var itemizationEvent = new ListingItemizationEvent
        {
            ListingId = listing.Id,
            Listing = listing,
            OccurredAt = DateTime.UtcNow,
            EvidenceJson = "[]",
            AnalysisRunId = 0,
            AnalysisRun = analysisRun
        };

        var valuationEvent = new ListingValuationEvent
        {
            ListingId = listing.Id,
            Listing = listing,
            OccurredAt = DateTime.UtcNow.AddSeconds(1),
            EvidenceJson = "{}",
            AnalysisRunId = 0,
            AnalysisRun = analysisRun,
            ListingValuationId = 0,
            ListingValuation = null!
        };

        var listingValuation = new ListingValuation
        {
            Value = 100d,
            Justification = "Test valuation."
        };

        valuationEvent.ListingValuation = listingValuation;

        db.AnalysisRuns.Add(analysisRun);
        db.ListingItemizationEvents.Add(itemizationEvent);
        db.ListingValuationEvents.Add(valuationEvent);
        db.ListingValuations.Add(listingValuation);
        await db.SaveChangesAsync();

        // Now qualify, again routing data messages to the real Data handlers
        var qualificationBus = new Mock<IMessageBus>();
        qualificationBus
            .Setup(bus => bus.InvokeAsync<ListingProcessingResult>(
                It.IsAny<ListingProcessingContext>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                new ListingRecordHandler(db).HandleAsync(
                    (ListingProcessingContext)message, ct));
        qualificationBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<ListingStatusModificationInfoMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((ListingStatusModificationInfoMessage message, DeliveryOptions _) =>
                new ValueTask(
                    new UpdateListingStatusHandler(db).HandleAsync(message, CancellationToken.None)));

        QualifiedListingAchievementRegistrationInfoMessage? registeredAchievement = null;
        qualificationBus
            .Setup(bus => bus.InvokeAsync<QualifiedListingAchievementRecord>(
                It.IsAny<QualifiedListingAchievementRegistrationInfoMessage>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
            {
                registeredAchievement =
                    (QualifiedListingAchievementRegistrationInfoMessage)message;
                return Task.FromResult<QualifiedListingAchievementRecord>(null!);
            });

        var service = new ListingQualificationService(
            new MockListingQualificationAgent(),
            qualificationBus.Object);

        await service.QualifyAsync(listing.Id, "qualification-test", CancellationToken.None);

        Assert.NotNull(registeredAchievement);
        Assert.Equal(listing.Id, registeredAchievement.ListingId);
        Assert.Equal(campaign.Id, registeredAchievement.CampaignId);
        Assert.Equal("SearchCampaign", registeredAchievement.SourceCapability);

        var qualifiedListing = await db.Listings
            .Include(l => l.ListingStatusWorkflow)
            .AsNoTracking()
            .SingleAsync(l => l.Id == listing.Id);

        Assert.NotNull(qualifiedListing.ListingStatusWorkflow);
        Assert.Equal(ListingStatus.Qualified, qualifiedListing.ListingStatusWorkflow.ListingStatus);
        Assert.Equal(analysisRun.Id, qualifiedListing.ListingStatusWorkflow.AnalysisRunId);

        async Task<SearchCampaignAggregateRecord> GetCampaignAsync(
            SearchCampaignDetailsQuery message,
            CancellationToken ct)
        {
            var aggregate = await new GetSearchCampaignHandler(db).HandleAsync(message, ct);
            return aggregate ?? throw new KeyNotFoundException(
                $"Search campaign {message.CampaignId} was not found.");
        }

        async Task ConsumeQuotaAsync(QuotaUsageRecordMessage message)
        {
            await new ConsumeQuotaHandler(db).HandleAsync(message, CancellationToken.None);
        }
    }
}
