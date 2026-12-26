using Aspire.Hosting;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.Common.Test;
using Amiasea.Reseller.SearchCampaign.Data;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test.Fixtures;

public sealed class SearchCampaignDiscoveryTestFixture
    : DatabaseTestFixture<Projects.Amiasea_Aspire_Capability_Architect_AppHost, TestInfrastructureOutput, SearchCampaignDbContext>
{
    private const string WorkflowResourceName = "search-campaign";

    protected override string[] GetAppHostArgs(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        return ["Testing:StartMessagingAndHub=false"];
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

        return await AspireWorkflowTestFixture.StartAsync<TestInfrastructureOutput>(
            app,
            WorkflowResourceName,
            cancellationToken,
            arguments);
    }

    protected override string GetConnectionString(TestInfrastructureOutput output) =>
        output.ConnectionString;

    protected override void ConfigureDbContext(
        DbContextOptionsBuilder<SearchCampaignDbContext> options,
        string connectionString)
    {
        options.UseSqlServer(connectionString);
    }

    protected override SearchCampaignDbContext CreateDbContext(
        DbContextOptions<SearchCampaignDbContext> options) => new(options);

    protected override async Task StopAsync(
        DistributedApplication app,
        CancellationToken cancellationToken) =>
        await AspireWorkflowTestFixture.StopAsync(app, WorkflowResourceName, cancellationToken);
}
