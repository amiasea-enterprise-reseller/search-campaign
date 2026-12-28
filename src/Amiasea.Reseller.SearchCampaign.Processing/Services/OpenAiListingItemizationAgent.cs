using System.Text.Json;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Microsoft.Extensions.AI;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class OpenAiListingItemizationAgent(
    IChatClient chatClient,
    AnalysisInstructionProvider instructions) : IListingItemizationAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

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
        var instruction = await instructions.GetPromptTemplateAsync(
            AnalysisInstructionKind.Itemization, cancellationToken);
        var systemPrompt = string.IsNullOrWhiteSpace(instruction)
            ? SchemaInstruction
            : instruction + "\n\n" + SchemaInstruction;

        var options = new ChatOptions { ResponseFormat = ChatResponseFormat.Json };

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, JsonSerializer.Serialize(new ItemizeListingRequest(listing, campaign), JsonOptions))
        };

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        var content = ExtractJson(response.Text ?? throw new JsonException("The LLM returned an empty message."));

        return JsonSerializer.Deserialize<ItemizeListingResult>(content, JsonOptions)?.Items
            ?? throw new JsonException("The LLM returned a null response.");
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
