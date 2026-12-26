using Amiasea.Reseller.Common.Provider.AI;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class LiteLlmListingItemizationAgent(
    LiteLlmProvider<ItemizeListingRequest, ItemizeListingResponse> provider) : IListingItemizationAgent
{
    private const string AgentKey = "ListingItemization";

    private static readonly string SchemaInstruction = """
        You are an itemization assistant. Given a listing and its search campaign, break the listing down into the individual products/items it contains.
        Return a JSON object with a single "items" array. Each item must have: "partNumber" (string or null), "condition" (string or null).
        Do not include any other fields or commentary.
        """;

    public async Task<IReadOnlyList<ItemizedProductDto>> ItemizeAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        CancellationToken cancellationToken)
    {
        var response = await provider.QueryAsync(
            SchemaInstruction,
            new ItemizeListingRequest(listing, campaign),
            AgentKey,
            cancellationToken);

        return response.Items;
    }
}
