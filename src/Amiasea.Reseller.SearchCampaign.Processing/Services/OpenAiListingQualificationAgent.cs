using System.Text.Json;
using Amiasea.Reseller.Common.ServiceDefaults;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Microsoft.Extensions.AI;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class OpenAiListingQualificationAgent(
    IChatClient chatClient,
    AgentInstructions instructions) : IListingQualificationAgent
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);


    public async Task<QualificationResult> QualifyAsync(
        ListingRecord listing,
        SearchCampaignRecord campaign,
        IReadOnlyList<ItemizedProductRecord> itemizedProducts,
        ListingValuationRecord? valuation,
        CancellationToken cancellationToken)
    {
        var systemPrompt = instructions.GetPromptTemplate(
            AnalysisInstructionKind.Qualification.ToString());

        var options = new ChatOptions { ResponseFormat = ChatResponseFormat.Json };

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, JsonSerializer.Serialize(
                new QualifyListingRequest(listing, campaign, itemizedProducts, valuation), JsonOptions))
        };

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        var content = ExtractJson(response.Text ?? throw new JsonException("The LLM returned an empty message."));

        return JsonSerializer.Deserialize<QualifyListingResult>(content, JsonOptions) is { } qualification
            ? new QualificationResult(qualification.IsQualified, qualification.Reason)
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
