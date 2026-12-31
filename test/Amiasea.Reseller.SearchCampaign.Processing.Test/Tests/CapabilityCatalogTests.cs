using Amiasea.Aspire.Workflow.Contract;
using Amiasea.Reseller.SearchCampaign.Processing.Test.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test.Tests;

[Collection(SearchCampaignTestCollection.Name)]
public sealed class CapabilityCatalogTests(SearchCampaignDiscoveryTestFixture fixture)
{
    [Fact]
    public void Capability_Catalog_Is_Limited_To_Search_Campaign()
    {
        var catalog = fixture.App.Services.GetRequiredService<CapabilityCatalog>();

        Assert.Contains(catalog.ApiReferences, reference => reference.Contains("/search-campaign/", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(catalog.ApiReferences, reference => reference.Contains("capability-achievement-exchange", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(catalog.WorkerReferences, reference => reference.Contains("capability-achievement-exchange", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(catalog.MigrationReferences, reference => reference.Contains("capability-achievement-exchange", StringComparison.OrdinalIgnoreCase));
    }
}