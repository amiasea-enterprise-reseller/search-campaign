using System.Text.Json;
using Amiasea.Reseller.Common.ServiceDefaults;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Microsoft.Extensions.AI;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class OpenAiListingValuationAgent(
    IChatClient chatClient,
    AgentInstructions instructions) : IListingValuationAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);


    public async Task<ListingValuationRecord> ValuateAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        CancellationToken cancellationToken)
    {
        var systemPrompt = instructions.GetPromptTemplate(
            AnalysisInstructionKind.Valuation.ToString());

        var options = new ChatOptions { ResponseFormat = ChatResponseFormat.Json };

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, JsonSerializer.Serialize(
                new ValuateListingRequest(listing, campaign, itemizedProducts), JsonOptions))
        };

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        var content = ExtractJson(response.Text ?? throw new JsonException("The LLM returned an empty message."));

        return JsonSerializer.Deserialize<ValuateListingResult>(content, JsonOptions)
            is { } valuation
            ? new ListingValuationRecord(
                Id: 0,
                Value: valuation.Value,
                Justification: valuation.Justification)
            : throw new JsonException("The LLM returned a null response.");
    }

    private static string ExtractJson(string content)
    {
        content = content.Trim();
        if (content.StartsWith("```"))
        {
            var firstNl = content.IndexOf('\n');
            var lastFence = content.LastIndexOf("```", StringComparison.Ordinal);
            if (firstNl >= 0 && lastFence > firstNl)
                content = content[(firstNl + 1)..lastFence].Trim();
        }
        return content;
    }
}
