using Microsoft.EntityFrameworkCore;
using Moq;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.MessageHandler;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Fixtures;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Mocks;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Seeding;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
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
        await fixture.ResetAsync();
        await using var db = fixture.CreateDbContext();
        var campaign = PanasonicCampaignSeed.CreateActiveCampaign();
        db.SearchCampaigns.Add(campaign);
        await db.SaveChangesAsync();

        var publishedMessages = new List<CandidateAnalysisRequestMessage>();
        var messageBus = new Mock<IMessageBus>();

        messageBus
            .Setup(bus => bus.InvokeAsync<SearchCampaignAggregateRecord>(
                It.IsAny<SearchCampaignDetailsQuery>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                GetCampaignAsync((SearchCampaignDetailsQuery)message, ct));

        messageBus
            .Setup(bus => bus.InvokeAsync<ListingIdentitySet>(
                It.IsAny<ExistingListingIdentitiesQuery>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                new GetExistingListingIdentitiesHandler(db).HandleAsync(
                    (ExistingListingIdentitiesQuery)message, ct));

        messageBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<QuotaUsageRecordMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((QuotaUsageRecordMessage message, DeliveryOptions _) =>
                new ValueTask(ConsumeQuotaAsync(message)));

        messageBus
            .Setup(bus => bus.InvokeAsync<int>(
                It.IsAny<DiscoveredListingRegistrationInfoMessage>(),
                It.IsAny<CancellationToken>()))
            .Returns((object message, CancellationToken ct, TimeSpan? _) =>
                new CreateDiscoveredListingHandler(db).HandleAsync(
                    (DiscoveredListingRegistrationInfoMessage)message, ct));

        messageBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<CandidateRegistrationInfoMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((CandidateRegistrationInfoMessage message, DeliveryOptions _) =>
                new ValueTask(
                    new CreateCandidateHandler(db).HandleAsync(message, CancellationToken.None)));

        messageBus
            .Setup(bus => bus.PublishAsync(
                It.IsAny<CandidateAnalysisRequestMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Callback<CandidateAnalysisRequestMessage, DeliveryOptions>(
                (message, _) => publishedMessages.Add(message))
            .Returns(ValueTask.CompletedTask);

        var service = new SearchCampaignService(
            new MockListingDiscoveryAgent(),
            messageBus.Object);
        const string correlationId = "panasonic-first-step";

        var discovered = await service.DiscoverAsync(
            campaign.Id,
            correlationId,
            CancellationToken.None);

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
        Assert.All(expectedResults, expected => Assert.Contains(discovered, actual =>
            actual.ListingUrl == expected.ListingUrl &&
            actual.ExternalListingId == expected.ExternalListingId));

        Assert.Equal(expectedResults.Length, publishedMessages.Count);
        Assert.All(publishedMessages, message =>
        {
            Assert.Equal("craigslist", message.Source);
            Assert.Equal(correlationId, message.CorrelationId);
        });
        Assert.Equal(4, await db.CampaignQuotaUsages
            .Where(usage => usage.CampaignQuota.SearchCampaignId == campaign.Id)
            .SumAsync(usage => usage.UnitsConsumed));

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
