using System.Text.Json;
using Amiasea.Reseller.Common.Provider.AI;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class LiteLlmListingValuationAgent(
    LiteLlmProvider<ValuateListingRequest, ValuateListingResponse> provider) : IListingValuationAgent
{
    private const string AgentKey = "ListingValuation";

    private static readonly string SchemaInstruction = """
        You are a valuation assistant. Given a listing, its search campaign, and its itemized products, estimate the total resale value.
        Return a JSON object with: "value" (number) and "justification" (string). Do not include any other fields or commentary.
        """;

    public async Task<ListingValuationRecord> ValuateAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        CancellationToken cancellationToken)
    {
        var response = await provider.QueryAsync(
            SchemaInstruction,
            new ValuateListingRequest(listing, campaign, itemizedProducts),
            AgentKey,
            cancellationToken);

        return new ListingValuationRecord(
            Id: 0,
            Value: response.Value,
            Justification: response.Justification);
    }
}
