namespace Amiasea.Reseller.SearchCampaign.Worker.Test;

[CollectionDefinition(Name)]
public class SearchCampaignWorkerTestCollection
    : ICollectionFixture<Fixtures.SearchCampaignDiscoveryTestFixture>
{
    public const string Name = "Search Campaign Worker Tests";
}
