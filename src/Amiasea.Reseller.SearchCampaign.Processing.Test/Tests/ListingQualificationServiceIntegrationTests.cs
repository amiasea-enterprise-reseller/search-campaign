using Microsoft.EntityFrameworkCore;
using Moq;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Fixtures;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Mocks;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Seeding;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test;

[Collection(SearchCampaignTestCollection.Name)]
public sealed class ListingQualificationServiceIntegrationTests(
    SearchCampaignDiscoveryTestFixture fixture)
{
    [Fact]
    public async Task Qualification_Produces_Qualified_Listing_And_Itemize_Message()
    {
        await using var db = fixture.CreateDbContext();
        await db.Listings.ExecuteDeleteAsync();
        await db.CampaignSourceAssignments.ExecuteDeleteAsync();
        await db.SourceConfigs.ExecuteDeleteAsync();
        await db.SourceProviders.ExecuteDeleteAsync();
        await db.CampaignQuotaUsages.ExecuteDeleteAsync();
        await db.CampaignQuotas.ExecuteDeleteAsync();
        await db.SearchCampaigns.ExecuteDeleteAsync();
        var campaign = PanasonicCampaignSeed.CreateActiveCampaign();
        db.SearchCampaigns.Add(campaign);
        await db.SaveChangesAsync();

        // First discover listings
        var discoveryBus = new Mock<IMessageBus>();
        var discoveryService = new SearchCampaignService(
            db,
            new MockListingDiscoveryAgent(),
            discoveryBus.Object,
            new Amiasea.Reseller.SearchCampaign.Processing.Mappings.ContractEntityMapper(),
            new Amiasea.Reseller.SearchCampaign.Processing.Services.CampaignQuotaService(db));

        await discoveryService.DiscoverAsync(campaign.Id, "qualification-test", CancellationToken.None);

        var listing = await db.Listings
            .AsNoTracking()
            .Where(l => l.SearchCampaignId == campaign.Id)
            .OrderBy(l => l.Id)
            .FirstAsync();

        // Now qualify
        var publishedMessages = new List<ItemizeListingMessage>();
        var messageBus = new Mock<IMessageBus>();
        messageBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<ItemizeListingMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Callback<ItemizeListingMessage, DeliveryOptions>(
                (message, _) => publishedMessages.Add(message))
            .Returns(ValueTask.CompletedTask);

        var service = new ListingQualificationService(
            db,
            new MockListingQualificationAgent(),
            new Amiasea.Reseller.SearchCampaign.Processing.Mappings.ContractEntityMapper());

        await service.QualifyAsync(listing.Id, "qualification-test", CancellationToken.None);

        var qualifiedListing = await db.Listings
            .Include(l => l.ListingStatusWorkflow)
            .AsNoTracking()
            .SingleAsync(l => l.Id == listing.Id);

        Assert.NotNull(qualifiedListing.ListingStatusWorkflow);
        Assert.Equal(ListingStatus.Qualified, qualifiedListing.ListingStatusWorkflow.ListingStatus);

        Assert.Single(publishedMessages);
        Assert.Equal(listing.Id, publishedMessages[0].DiscoveredListingId);
        Assert.Equal("qualification-test", publishedMessages[0].CorrelationId);
    }
}
