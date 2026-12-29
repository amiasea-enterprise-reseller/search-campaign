using System.Text.Json;
using Amiasea.Reseller.Common.ServiceDefaults;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Microsoft.Extensions.AI;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class OpenAiListingItemizationAgent(
    IChatClient chatClient,
    AgentInstructions instructions) : IListingItemizationAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);


    public async Task<IReadOnlyList<ItemizedProductDto>> ItemizeAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        CancellationToken cancellationToken)
    {
        var systemPrompt = instructions.GetPromptTemplate(
            AnalysisInstructionKind.Itemization.ToString());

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
