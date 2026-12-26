using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Worker.Test.Fixtures;

namespace Amiasea.Reseller.SearchCampaign.Worker.Test;

using SearchCampaign = Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign;

[Collection(SearchCampaignWorkerTestCollection.Name)]
public sealed class SourcingWorkflowTests(
    SearchCampaignDiscoveryTestFixture fixture)
{
    [Fact]
    public async Task Discovery_Produces_Listings()
    {
        int campaignId;
        int sourceConfigId;

        await using (var db = fixture.CreateDbContext())
        {
            var sourceProvider = new SourceProvider
            {
                Code = "example-test",
                Name = "Example Test Source",
                Type = SourceProviderType.Classifieds,
                WebsiteUrl = "https://example.test",
                IsEnabled = true
            };
            db.SourceProviders.Add(sourceProvider);

            var sourceConfig = new SourceConfig
            {
                SourceProvider = sourceProvider,
                Name = "Example Config",
                IsEnabled = true
            };
            db.SourceConfigs.Add(sourceConfig);

            var campaign = new SearchCampaign
            {
                Name = "Discovery test",
                IsActive = true,
                DiscoveryInstructions = "Invent fictional listings on example.test.",
                Targets =
                {
                    new SearchTarget
                    {
                        FuzzyQuery = "Panasonic KX-TDA business phone system lot",
                        IsPartOrComponent = false,
                        EstimatedResaleValue = 450m
                    }
                },
                SourceAssignments =
                {
                    new CampaignSourceAssignment
                    {
                        SourceConfig = sourceConfig,
                        IsEnabled = true
                    }
                }
            };

            db.SearchCampaigns.Add(campaign);
            await db.SaveChangesAsync();

            campaignId = campaign.Id;
            sourceConfigId = sourceConfig.Id;
        }

        var startMessage = new StartSearchCampaignMessage(campaignId, "discovery-test");

        await using (var client = fixture.CreateServiceBusClient())
        await using (var sender = client.CreateSender("sourcing"))
        {
            var body = JsonSerializer.SerializeToUtf8Bytes(startMessage, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            await sender.SendMessageAsync(new ServiceBusMessage(new BinaryData(body)));
        }

        var timeoutAt = DateTime.UtcNow.AddSeconds(120);
        List<Listing> listings = [];
        while (DateTime.UtcNow < timeoutAt)
        {
            await using var db = fixture.CreateDbContext();
            listings = await db.Listings.AsNoTracking().Where(l => l.SearchCampaignId == campaignId).ToListAsync();
            if (listings.Count > 0) break;
            await Task.Delay(300);
        }

        Assert.NotEmpty(listings);
        Assert.All(listings, l =>
        {
            Assert.Contains("example.test", l.ListingUrl, StringComparison.OrdinalIgnoreCase);
            Assert.False(string.IsNullOrWhiteSpace(l.RawTitle));
            Assert.Equal(campaignId, l.SearchCampaignId);
            Assert.Equal(sourceConfigId, l.SourceConfigId);
        });
    }

    [Fact]
    public async Task Qualification_Produces_Qualified_Listing()
    {
        int campaignId;
        int listingId;

        await using (var db = fixture.CreateDbContext())
        {
            var sourceProvider = new SourceProvider
            {
                Code = "example-test",
                Name = "Example Test Source",
                Type = SourceProviderType.Classifieds,
                WebsiteUrl = "https://example.test",
                IsEnabled = true
            };
            db.SourceProviders.Add(sourceProvider);

            var sourceConfig = new SourceConfig
            {
                SourceProvider = sourceProvider,
                Name = "Example Config",
                IsEnabled = true
            };
            db.SourceConfigs.Add(sourceConfig);

            var campaign = new SearchCampaign
            {
                Name = "Qualification test",
                IsActive = true,
                DiscoveryInstructions = "Invent fictional listings on example.test.",
                Targets =
                {
                    new SearchTarget
                    {
                        FuzzyQuery = "Panasonic KX-TDA business phone system lot",
                        IsPartOrComponent = false,
                        EstimatedResaleValue = 450m
                    }
                },
                SourceAssignments =
                {
                    new CampaignSourceAssignment
                    {
                        SourceConfig = sourceConfig,
                        IsEnabled = true
                    }
                }
            };

            db.SearchCampaigns.Add(campaign);
            await db.SaveChangesAsync();

            campaignId = campaign.Id;
        }

        var startMessage = new StartSearchCampaignMessage(campaignId, "qualification-test");

        await using (var client = fixture.CreateServiceBusClient())
        await using (var sender = client.CreateSender("sourcing"))
        {
            var body = JsonSerializer.SerializeToUtf8Bytes(startMessage, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            await sender.SendMessageAsync(new ServiceBusMessage(new BinaryData(body)));
        }

        var timeoutAt = DateTime.UtcNow.AddSeconds(120);
        List<Listing> listings = [];
        while (DateTime.UtcNow < timeoutAt)
        {
            await using var db = fixture.CreateDbContext();
            listings = await db.Listings.AsNoTracking().Where(l => l.SearchCampaignId == campaignId).ToListAsync();
            if (listings.Count > 0) break;
            await Task.Delay(300);
        }

        Assert.NotEmpty(listings);
        listingId = listings[0].Id;

        await using (var client = fixture.CreateServiceBusClient())
        await using (var sender = client.CreateSender("listing-qualification"))
        {
            var qm = new QualifyListingMessage(listingId, "qualification-test");
            var body = JsonSerializer.SerializeToUtf8Bytes(qm, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            await sender.SendMessageAsync(new ServiceBusMessage(new BinaryData(body)));
        }

        var qTimeout = DateTime.UtcNow.AddSeconds(120);
        Listing? qualified = null;
        while (DateTime.UtcNow < qTimeout)
        {
            await using var db = fixture.CreateDbContext();
            qualified = await db.Listings
                .Include(l => l.ListingStatusWorkflow)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == listingId);
            if (qualified?.ListingStatusWorkflow?.ListingStatus == ListingStatus.Qualified) break;
            await Task.Delay(300);
        }

        Assert.NotNull(qualified);
        Assert.NotNull(qualified!.ListingStatusWorkflow);
        Assert.Equal(ListingStatus.Qualified, qualified.ListingStatusWorkflow!.ListingStatus);
    }
}
