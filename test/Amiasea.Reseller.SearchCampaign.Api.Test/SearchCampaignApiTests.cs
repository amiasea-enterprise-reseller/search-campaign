using StrawberryShake;
using Amiasea.Reseller.SearchCampaign.Api.Test.Fixtures;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using Client = Amiasea.Reseller.SearchCampaign.GQL.Client.GraphQL;
using Contract = Amiasea.Reseller.SearchCampaign.Contract.Record;
using SearchCampaignEntity = Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign;

namespace Amiasea.Reseller.SearchCampaign.Api.Test;

[Collection(SearchCampaignApiTestCollection.Name)]
public sealed class SearchCampaignApiTests(SearchCampaignApiTestFixture fixture)
{
    [Fact]
    public async Task Campaign_Configuration_Via_Api_Persists_And_Is_Queryable()
    {
        await fixture.ResetAsync();
        var client = fixture.CreateClient();

        var createResult = await client.CreateSearchCampaign.ExecuteAsync(
            "API test campaign",
            "Find listings for API testing.",
            "Value phone systems fairly.",
            0.25m);
        AssertSuccess(createResult);
        var campaign = createResult.Data.CreateSearchCampaign;
        Assert.Equal("API test campaign", campaign.Name);
        Assert.Equal((decimal?)0.25m, campaign.MinimumTargetMargin);

        var targetResult = await client.AddSearchTarget.ExecuteAsync(
            campaign.Id, "Panasonic KX-TDA phone system", false, 450m);
        AssertSuccess(targetResult);
        Assert.Equal(campaign.Id, targetResult.Data.AddSearchTarget.SearchCampaignId);

        var updateResult = await client.UpdateSearchCampaign.ExecuteAsync(
            campaign.Id, "API test campaign (updated)", null, null, null, null);
        AssertSuccess(updateResult);
        Assert.Equal("API test campaign (updated)", updateResult.Data.UpdateSearchCampaign.Name);

        var byIdResult = await client.GetSearchCampaignById.ExecuteAsync(campaign.Id);
        AssertSuccess(byIdResult);
        var aggregate = byIdResult.Data.SearchCampaignById;
        Assert.NotNull(aggregate);
        Assert.Equal("API test campaign (updated)", aggregate.Campaign.Name);
        Assert.True(aggregate.IsActive);
        var target = Assert.Single(aggregate.Targets);
        Assert.Equal("Panasonic KX-TDA phone system", target.FuzzyQuery);
        Assert.Equal((decimal?)450m, target.EstimatedResaleValue);

        var allResult = await client.GetSearchCampaigns.ExecuteAsync();
        AssertSuccess(allResult);
        Assert.Contains(allResult.Data.SearchCampaigns, item => item.Id == campaign.Id);
    }

    [Fact]
    public async Task Source_And_Instruction_Configuration_Via_Api()
    {
        await fixture.ResetAsync();
        var client = fixture.CreateClient();

        var campaignResult = await client.CreateSearchCampaign.ExecuteAsync(
            "Source configuration test", "Discover listings.", "Value listings.", null);
        AssertSuccess(campaignResult);
        var campaign = campaignResult.Data.CreateSearchCampaign;

        var providerResult = await client.CreateSourceProvider.ExecuteAsync(
            "craigslist", "Craigslist", Client.SourceProviderTypeRecord.Classifieds, "https://www.craigslist.org");
        AssertSuccess(providerResult);
        var provider = providerResult.Data.CreateSourceProvider;
        Assert.Equal("craigslist", provider.Code);
        Assert.Equal(Client.SourceProviderTypeRecord.Classifieds, provider.Type);

        var configResult = await client.CreateSourceConfig.ExecuteAsync(
            provider.Id, "Craigslist US", null, null, true);
        AssertSuccess(configResult);
        var config = configResult.Data.CreateSourceConfig;
        Assert.Equal(provider.Id, config.SourceProviderId);

        var assignmentResult = await client.AssignSourceToCampaign.ExecuteAsync(
            campaign.Id, config.Id, "Search Craigslist for phone systems.", true);
        AssertSuccess(assignmentResult);
        Assert.Equal("craigslist", assignmentResult.Data.AssignSourceToCampaign.SourceProviderCode);

        var instructionResult = await client.CreateAnalysisInstruction.ExecuteAsync(
            "Itemization instructions",
            "List every distinct product or component.",
            "fake",
            Client.AnalysisInstructionKind.Itemization);
        AssertSuccess(instructionResult);
        var instruction = instructionResult.Data.CreateAnalysisInstruction;
        Assert.Equal(Client.AnalysisInstructionKind.Itemization, instruction.Kind);
        Assert.Equal(1, instruction.Version);

        var providersResult = await client.GetSourceProviders.ExecuteAsync();
        AssertSuccess(providersResult);
        Assert.Contains(providersResult.Data.SourceProviders, item => item.Id == provider.Id);

        var configsResult = await client.GetSourceConfigs.ExecuteAsync();
        AssertSuccess(configsResult);
        var configItem = Assert.Single(configsResult.Data.SourceConfigs, item => item.Id == config.Id);
        Assert.Equal(provider.Id, configItem.SourceProviderId);
        Assert.Equal("Craigslist US", configItem.Name);
        Assert.True(configItem.IsEnabled);

        var instructionsResult = await client.GetAnalysisInstructions.ExecuteAsync(
            Client.AnalysisInstructionKind.Itemization);
        AssertSuccess(instructionsResult);
        Assert.Contains(instructionsResult.Data.AnalysisInstructions, item => item.Id == instruction.Id);

        var aggregateResult = await client.GetSearchCampaignById.ExecuteAsync(campaign.Id);
        AssertSuccess(aggregateResult);
        var aggregate = aggregateResult.Data.SearchCampaignById;
        Assert.NotNull(aggregate);
        var assignment = Assert.Single(aggregate.SourceAssignments);
        Assert.Equal(config.Id, assignment.Id);
        Assert.Equal("Search Craigslist for phone systems.", assignment.SearchInstructions);
    }

    [Fact]
    public async Task Seeded_Listing_And_Analysis_Are_Visible_Via_Api()
    {
        await fixture.ResetAsync();

        int campaignId;
        int listingId;

        await using (var db = fixture.CreateDbContext())
        {
            var campaign = new SearchCampaignEntity
            {
                Name = "Seeded listing test",
                IsActive = true,
                DiscoveryInstructions = "Seeded directly through the Data project.",
                GlobalValuationPrompt = "Seeded valuation prompt."
            };
            db.SearchCampaigns.Add(campaign);

            var listing = new Listing
            {
                SearchCampaign = campaign,
                ListingUrl = "https://example.test/listings/seeded-1",
                ExternalListingId = "seeded-1",
                RawTitle = "Seeded Panasonic phone system",
                RawDescription = "Seeded description",
                CurrencyCode = "USD",
                AskingPrice = 100m,
                TotalEstimatedResaleValue = 450m
            };
            db.Listings.Add(listing);
            await db.SaveChangesAsync();

            var run = new AnalysisRun();
            db.AnalysisRuns.Add(run);

            var itemizationEvent = new ListingItemizationEvent
            {
                ListingId = listing.Id,
                Listing = listing,
                OccurredAt = DateTime.UtcNow,
                EvidenceJson = "{\"items\":[{\"partNumber\":\"PN-100\"}]}",
                AnalysisRunId = 0,
                AnalysisRun = run
            };
            db.ListingItemizationEvents.Add(itemizationEvent);

            db.ItemizedProducts.Add(new ItemizedProduct
            {
                ListingId = listing.Id,
                Listing = listing,
                PartNumber = "PN-100",
                Condition = "Used",
                ListingItemizationEvent = itemizationEvent
            });

            var valuation = new ListingValuation
            {
                Value = 450.0,
                Justification = "Seeded comparable sales analysis."
            };
            db.ListingValuations.Add(valuation);

            db.ListingValuationEvents.Add(new ListingValuationEvent
            {
                ListingId = listing.Id,
                Listing = listing,
                OccurredAt = DateTime.UtcNow,
                AnalysisRunId = 0,
                AnalysisRun = run,
                ListingValuationId = 0,
                ListingValuation = valuation
            });

            await db.SaveChangesAsync();

            var workflow = new ListingStatusWorkflow
            {
                Id = 0,
                ListingId = listing.Id,
                ListingStatus = ListingStatus.Qualified,
                AnalysisRunId = run.Id
            };
            db.ListingStatusWorkflows.Add(workflow);
            await db.SaveChangesAsync();

            listing.ListingStatusWorkflowId = workflow.Id;
            await db.SaveChangesAsync();

            campaignId = campaign.Id;
            listingId = listing.Id;
        }

        var client = fixture.CreateClient();

        var listingsResult = await client.GetListings.ExecuteAsync(campaignId);
        AssertSuccess(listingsResult);
        var listItem = Assert.Single(listingsResult.Data.Listings);
        Assert.Equal(listingId, listItem.Id);
        Assert.Equal("Seeded Panasonic phone system", listItem.RawTitle);
        Assert.Equal(Client.ListingStatusRecord.Qualified, listItem.Status);
        Assert.Equal((decimal?)100m, listItem.AskingPrice);
        Assert.Equal((decimal?)450m, listItem.TotalEstimatedResaleValue);

        var detailResult = await client.GetListingById.ExecuteAsync(listingId);
        AssertSuccess(detailResult);
        var detail = detailResult.Data.ListingById;
        Assert.NotNull(detail);
        Assert.Equal("Seeded Panasonic phone system", detail.Listing.RawTitle);
        Assert.Equal(Client.ListingStatusRecord.Qualified, detail.Status);

        var analysisRun = Assert.Single(detail.AnalysisRuns);
        Assert.Equal(2, analysisRun.Events.Count);

        var itemization = Assert.Single(analysisRun.Events, e => e.Kind == "Itemization");
        var item = Assert.Single(itemization.Items);
        Assert.Equal("PN-100", item.PartNumber);
        Assert.Equal("Used", item.Condition);

        var valuationEvent = Assert.Single(analysisRun.Events, e => e.Kind == "Valuation");
        Assert.NotNull(valuationEvent.Valuation);
        Assert.Equal(450m, valuationEvent.Valuation.Value);
        Assert.Equal("Seeded comparable sales analysis.", valuationEvent.Valuation.Justification);
    }

    [Fact]
    public async Task StartSourcingRun_Via_Api_Produces_Discovered_Listings()
    {
        await fixture.ResetAsync();
        var client = fixture.CreateClient();

        var campaignResult = await client.CreateSearchCampaign.ExecuteAsync(
            "API discovery test",
            "Invent fictional listings on example.test.",
            "Value phone systems fairly.",
            450m);
        AssertSuccess(campaignResult);
        var campaign = campaignResult.Data.CreateSearchCampaign;

        AssertSuccess(await client.AddSearchTarget.ExecuteAsync(
            campaign.Id, "Panasonic KX-TDA business phone system lot", false, 450m));

        var providerResult = await client.CreateSourceProvider.ExecuteAsync(
            "example-test", "Example Test Source", Client.SourceProviderTypeRecord.Classifieds, "https://example.test");
        AssertSuccess(providerResult);
        var provider = providerResult.Data.CreateSourceProvider;

        var configResult = await client.CreateSourceConfig.ExecuteAsync(
            provider.Id, "Example Config", null, null, true);
        AssertSuccess(configResult);
        var config = configResult.Data.CreateSourceConfig;

        AssertSuccess(await client.AssignSourceToCampaign.ExecuteAsync(
            campaign.Id, config.Id, null, true));

        var startResult = await client.StartSourcingRun.ExecuteAsync(campaign.Id);
        AssertSuccess(startResult);
        Assert.True(startResult.Data.StartSourcingRun);

        var timeoutAt = DateTime.UtcNow.AddSeconds(120);
        var discovered = new List<(string Url, string Title)>();
        while (DateTime.UtcNow < timeoutAt)
        {
            var listingsResult = await client.GetListings.ExecuteAsync(campaign.Id);
            AssertSuccess(listingsResult);
            discovered = listingsResult.Data.Listings
                .Select(item => (item.ListingUrl, item.RawTitle))
                .ToList();
            if (discovered.Count > 0)
            {
                break;
            }
            await Task.Delay(500);
        }

        Assert.NotEmpty(discovered);
        Assert.All(discovered, item =>
        {
            Assert.Contains("example.test", item.Url, StringComparison.OrdinalIgnoreCase);
            Assert.False(string.IsNullOrWhiteSpace(item.Title));
        });
    }

    private static void AssertSuccess<T>(IOperationResult<T> result) where T : class
    {
        var details = result.Errors is { Count: > 0 }
            ? string.Join(" | ", result.Errors.Select(error => error.Exception is { } exception
                ? $"{error.Message}: {exception}"
                : error.Message))
            : "The GraphQL operation failed without error details.";

        Assert.True(result.Errors is null || result.Errors.Count == 0, details);
    }
}
