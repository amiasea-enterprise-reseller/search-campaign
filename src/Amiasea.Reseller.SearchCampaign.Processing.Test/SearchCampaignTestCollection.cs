namespace Amiasea.Reseller.SearchCampaign.Processing.Test;

[CollectionDefinition(Name)]
public class SearchCampaignTestCollection
    : ICollectionFixture<Fixtures.SearchCampaignDiscoveryTestFixture>
{
    public const string Name = "Search Campaign Tests";
}
