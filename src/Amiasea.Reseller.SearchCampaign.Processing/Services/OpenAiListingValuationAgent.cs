using System.Text.Json;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Microsoft.Extensions.AI;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class OpenAiListingValuationAgent(
    IChatClient chatClient,
    AnalysisInstructionProvider instructions) : IListingValuationAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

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
        var instruction = await instructions.GetPromptTemplateAsync(
            AnalysisInstructionKind.Valuation, cancellationToken);
        var systemPrompt = string.IsNullOrWhiteSpace(instruction)
            ? SchemaInstruction
            : instruction + "\n\n" + SchemaInstruction;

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
