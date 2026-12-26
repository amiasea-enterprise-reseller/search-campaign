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
public sealed class CampaignDiscoveryServiceIntegrationTests(
    SearchCampaignDiscoveryTestFixture fixture)
{
    [Fact]
    public async Task Campaign_Seed_Produces_Candidate_Messages_Ready_For_Next_Worker()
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

        var publishedMessages = new List<CandidateListingMessage>();
        var messageBus = new Mock<IMessageBus>();
        messageBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<CandidateListingMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Callback<CandidateListingMessage, DeliveryOptions>(
                (message, _) => publishedMessages.Add(message))
            .Returns(ValueTask.CompletedTask);

        var service = new SearchCampaignService(
            db,
            new MockListingDiscoveryAgent(),
            messageBus.Object,
            new Amiasea.Reseller.SearchCampaign.Processing.Mappings.ContractEntityMapper(),
            new Amiasea.Reseller.SearchCampaign.Processing.Services.CampaignQuotaService(db));
        const string correlationId = "panasonic-first-step";

        var discovered = await service.DiscoverAsync(
            campaign.Id,
            correlationId,
            CancellationToken.None);

        var persistedListings = await db.Listings
            .AsNoTracking()
            .Where(listing => listing.SearchCampaignId == campaign.Id)
            .OrderBy(listing => listing.Id)
            .ToArrayAsync();
        var expectedResults = campaign.Targets
            .Select(target => new SearchTargetRecord(
                target.Id,
                target.SearchCampaignId,
                target.FuzzyQuery,
                target.IsPartOrComponent,
                target.EstimatedResaleValue))
            .SelectMany(PanasonicCampaignSeed.MockAiSearchResults)
            .ToArray();

        Assert.Equal(expectedResults.Length, discovered.Count);
        Assert.Equal(expectedResults.Length, persistedListings.Length);
        Assert.Equal(4, await db.CampaignQuotaUsages
            .Where(usage => usage.CampaignQuota.SearchCampaignId == campaign.Id)
            .SumAsync(usage => usage.UnitsConsumed));
        Assert.All(persistedListings, listing =>
        {
            Assert.Equal(campaign.Id, listing.SearchCampaignId);
            Assert.Equal(campaign.SourceAssignments.Single().SourceConfigId, listing.SourceConfigId);
        });

        Assert.Equal(expectedResults.Length, publishedMessages.Count);
        Assert.Equal(
            persistedListings.Select(listing => listing.Id),
            publishedMessages.Select(message => message.DiscoveredListingId));
        Assert.All(publishedMessages, message =>
        {
            Assert.Equal("craigslist", message.Source);
            Assert.Equal(correlationId, message.CorrelationId);
        });
    }

}
