using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.Common.Test;
using Amiasea.Reseller.SearchCampaign.Data;

namespace Amiasea.Reseller.SearchCampaign.Ui.Test.Fixtures;

public sealed class SearchCampaignUiTestFixture
    : DatabaseTestFixture<Projects.Amiasea_Aspire_Capability_Architect_AppHost, TestInfrastructureOutput, SearchCampaignDbContext>
{
    private const string WorkflowResourceName = "reseller-workflow";

    protected override string CapabilityFilterPattern => "^search-campaign$";

    protected override string[] GetAppHostArgs(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        return [.. base.GetAppHostArgs(configuration), "--Parameters:start-reseller-workflow=false"];
    }

    protected override async Task<TestInfrastructureOutput> StartWithOutputAsync(
        DistributedApplication app,
        CancellationToken cancellationToken)
    {
        var arguments = new InteractionInputCollection([
            new InteractionInput
            {
                Name = "isolation-level-read-uncommitted",
                InputType = InputType.Boolean,
                Value = "true"
            }
        ]);

        var output = await AspireWorkflowTestFixture.StartAsync<TestInfrastructureOutput>(
            app,
            WorkflowResourceName,
            cancellationToken,
            arguments);

        // The API reports healthy once its database and messaging dependencies
        // respond on /health; the UI has no health check, so wait for Running.
        await app.ResourceNotifications.WaitForResourceHealthyAsync(
            "api",
            WaitBehavior.WaitOnResourceUnavailable,
            cancellationToken);

        await app.ResourceNotifications.WaitForResourceAsync(
            "ui",
            KnownResourceStates.Running,
            cancellationToken);

        return output;
    }

    public string UiBaseUrl => Output.UiUrl
        ?? throw new InvalidOperationException("The UI URL was not provided by the workflow output.");

    protected override string GetConnectionString(TestInfrastructureOutput output) =>
        output.ConnectionString;

    protected override void ConfigureDbContext(
        DbContextOptionsBuilder<SearchCampaignDbContext> options,
        string connectionString) =>
        options.UseSqlServer(connectionString);

    protected override SearchCampaignDbContext CreateDbContext(
        DbContextOptions<SearchCampaignDbContext> options) => new(options);

    public async Task ResetAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.ExecuteSqlRawAsync(
            """
            UPDATE Campaign.Listings SET ListingStatusWorkflowId = NULL;
            DELETE FROM Campaign.ListingStatusWorkflows;
            DELETE FROM Campaign.ListingItemizationEvents;
            DELETE FROM Campaign.ListingValuationEvents;
            DELETE FROM Campaign.ListingAnalysisEvents;
            DELETE FROM Campaign.ListingValuations;
            DELETE FROM Campaign.ItemizedProducts;
            DELETE FROM Campaign.Listings;
            DELETE FROM Campaign.AnalysisRuns;
            DELETE FROM Campaign.AnalysisInstructions;
            DELETE FROM Campaign.CampaignSourceAssignments;
            DELETE FROM Campaign.QuotaUsages;
            DELETE FROM Campaign.Quotas;
            DELETE FROM Campaign.SourceConfigs;
            DELETE FROM Campaign.SourceProviders;
            DELETE FROM Campaign.SearchCampaigns;
            """);
    }

    protected override async Task StopAsync(
        DistributedApplication app,
        CancellationToken cancellationToken) =>
        await AspireWorkflowTestFixture.StopAsync(app, WorkflowResourceName, cancellationToken);
}
