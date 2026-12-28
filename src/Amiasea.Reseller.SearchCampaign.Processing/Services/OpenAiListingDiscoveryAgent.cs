using System.Text.Json;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Microsoft.Extensions.AI;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class OpenAiListingDiscoveryAgent(
    IChatClient chatClient,
    AnalysisInstructionProvider instructions) : IListingDiscoveryAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly string SchemaInstruction = """
        You are a listing discovery assistant. Given a search campaign, target, and source, find matching listings.
        Return a JSON object with a single "listings" array. Each listing must have: "listingUrl", "rawTitle",
        "rawDescription", "askingPrice", "currencyCode", "externalListingId", "sellerName".
        Do not include any other fields or commentary.
        """;

    public async Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken)
    {
        var instruction = await instructions.GetPromptTemplateAsync(
            AnalysisInstructionKind.Discovery, cancellationToken);
        var systemPrompt = string.IsNullOrWhiteSpace(instruction)
            ? SchemaInstruction
            : instruction + "\n\n" + SchemaInstruction;

        var options = new ChatOptions { ResponseFormat = ChatResponseFormat.Json };

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, JsonSerializer.Serialize(
                new DiscoverListingsRequest(campaign, target, source), JsonOptions))
        };

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        var content = ExtractJson(response.Text ?? throw new JsonException("The LLM returned an empty message."));

        return JsonSerializer.Deserialize<DiscoverListingsResult>(content, JsonOptions)?.Listings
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
