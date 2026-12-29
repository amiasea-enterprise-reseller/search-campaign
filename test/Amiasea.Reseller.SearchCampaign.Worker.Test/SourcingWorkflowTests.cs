using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Worker.Test.Fixtures;
using Amiasea.Reseller.Common.Test;

namespace Amiasea.Reseller.SearchCampaign.Worker.Test;

using SearchCampaign = Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign;

[Collection(SearchCampaignWorkerTestCollection.Name)]
public sealed class SourcingWorkflowTests(
    SearchCampaignDiscoveryTestFixture fixture)
{
    [Fact]
    public async Task Discovery_Produces_Listings()
    {
        await fixture.ResetAsync();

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
            SeedAnalysisInstructions(db);
            await db.SaveChangesAsync();

            campaignId = campaign.Id;
            sourceConfigId = sourceConfig.Id;
        }

        var startMessage = new CampaignSourcingRequestMessage(campaignId, "discovery-test");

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
    public async Task Qualification_Follows_Itemization_Valuation_Evidence()
    {
        await fixture.ResetAsync();

        var scenarioPath = Path.Combine(AppContext.BaseDirectory, "Scenarios", "Qualification.json");
        var scenarioJson = await File.ReadAllTextAsync(scenarioPath);
        await MockLlmRulesClient.SetRulesAsync(fixture.Output, scenarioJson);

        using var scenarioDocument = JsonDocument.Parse(scenarioJson);
        var expectations = scenarioDocument.RootElement.GetProperty("expectations")
            .Deserialize<ScenarioExpectations>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Scenario file has no expectations.");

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
            SeedAnalysisInstructions(db);
            await db.SaveChangesAsync();

            campaignId = campaign.Id;
        }

        var startMessage = new CampaignSourcingRequestMessage(campaignId, "qualification-test");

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
            await using var listingsDb = fixture.CreateDbContext();
            listings = await listingsDb.Listings.AsNoTracking().Where(l => l.SearchCampaignId == campaignId).ToListAsync();
            if (listings.Count > 0) break;
            await Task.Delay(300);
        }

        Assert.NotEmpty(listings);
        listingId = listings[0].Id;

        var qTimeout = DateTime.UtcNow.AddSeconds(120);
        Listing? qualifiedListing = null;
        while (DateTime.UtcNow < qTimeout)
        {
            await using var qualifiedDb = fixture.CreateDbContext();
            qualifiedListing = await qualifiedDb.Listings
                .Include(l => l.ListingStatusWorkflow)
                    .ThenInclude(w => w.AnalysisRun)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == listingId);

            var workflow = qualifiedListing?.ListingStatusWorkflow;
            if (workflow is not null
                && workflow.AnalysisRun is not null
                && (workflow.ListingStatus == ListingStatus.Qualified
                    || workflow.ListingStatus == ListingStatus.Rejected))
            {
                break;
            }

            await Task.Delay(300);
        }

        Assert.NotNull(qualifiedListing);
        var listing = qualifiedListing!;
        var statusWorkflow = listing.ListingStatusWorkflow;
        if (statusWorkflow is null)
        {
            await using var statusDb = fixture.CreateDbContext();
            var itemizationCount = await statusDb.ListingItemizationEvents.CountAsync(e => e.ListingId == listingId);
            var valuationCount = await statusDb.ListingValuationEvents.CountAsync(e => e.ListingId == listingId);
            var analysisRunCount = await statusDb.AnalysisRuns.CountAsync();
            var statusWorkflowCount = await statusDb.ListingStatusWorkflows.CountAsync(w => w.ListingId == listingId);
            throw new InvalidOperationException(
                $"Listing {listingId} has no status workflow after 120s. " +
                $"ItemizationEvents={itemizationCount}, ValuationEvents={valuationCount}, " +
                $"AnalysisRuns={analysisRunCount}, StatusWorkflows={statusWorkflowCount}.");
        }

        if (statusWorkflow.ListingStatus != ListingStatus.Qualified
            && statusWorkflow.ListingStatus != ListingStatus.Rejected)
        {
            throw new InvalidOperationException(
                $"Listing did not reach a terminal qualification status within 120s. Status={statusWorkflow.ListingStatus}, AnalysisRunId={statusWorkflow.AnalysisRunId}.");
        }

        var analysisRun = statusWorkflow.AnalysisRun
            ?? throw new InvalidOperationException("Listing status workflow has no analysis run.");
        await using var evidenceDb = fixture.CreateDbContext();
        var itemization = await evidenceDb.ListingItemizationEvents
            .Include(e => e.ItemizedProducts)
            .SingleAsync(e => e.ListingId == listingId && e.AnalysisRunId == analysisRun.Id);
        var valuationEvent = await evidenceDb.ListingValuationEvents
            .Include(e => e.ListingValuation)
            .SingleAsync(e => e.ListingId == listingId && e.AnalysisRunId == analysisRun.Id);
        Assert.Equal(expectations.ListingUrl, listing.ListingUrl);
        Assert.Equal(expectations.ExternalListingId, listing.ExternalListingId);
        Assert.Equal(expectations.ItemCount, itemization.ItemizedProducts.Count);
        Assert.NotNull(valuationEvent.ListingValuation);
        Assert.Equal(expectations.ValuationValue, valuationEvent.ListingValuation.Value);
        Assert.Equal(Enum.Parse<ListingStatus>(expectations.Status), statusWorkflow.ListingStatus);
        Assert.Equal((int?)analysisRun.Id, statusWorkflow.AnalysisRunId);
        Assert.Equal(analysisRun.Id, itemization.AnalysisRunId);
        Assert.Equal(analysisRun.Id, valuationEvent.AnalysisRunId);
        Assert.Equal(campaignId, listing.SearchCampaignId);
    }

    private static void SeedAnalysisInstructions(SearchCampaignDbContext db)
    {
        db.AnalysisInstructions.AddRange(
            new AnalysisInstruction
            {
                Name = "Discovery defaults",
                Kind = AnalysisInstructionKind.Discovery,
                PromptTemplate = "Prefer complete lots with multiple handsets and base units.",
                ModelName = "fake",
                Version = 1,
                IsActive = true
            },
            new AnalysisInstruction
            {
                Name = "Itemization defaults",
                Kind = AnalysisInstructionKind.Itemization,
                PromptTemplate = "List every distinct product or component in the listing.",
                ModelName = "fake",
                Version = 1,
                IsActive = true
            },
            new AnalysisInstruction
            {
                Name = "Valuation defaults",
                Kind = AnalysisInstructionKind.Valuation,
                PromptTemplate = "Estimate resale value against comparable sold listings.",
                ModelName = "fake",
                Version = 1,
                IsActive = true
            },
            new AnalysisInstruction
            {
                Name = "Qualification defaults",
                Kind = AnalysisInstructionKind.Qualification,
                PromptTemplate = "Qualify listings that meet the campaign margin and completeness criteria.",
                ModelName = "fake",
                Version = 1,
                IsActive = true
            });
    }
}

public sealed record ScenarioExpectations(
    string ListingUrl,
    string ExternalListingId,
    int ItemCount,
    double ValuationValue,
    string Status);
