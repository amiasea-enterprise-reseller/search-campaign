using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class AnalysisInstructionProvider(IMessageBus messageBus)
{
    public async Task<string?> GetPromptTemplateAsync(
        AnalysisInstructionKind kind,
        CancellationToken cancellationToken)
    {
        var instruction = await messageBus.InvokeAsync<AnalysisInstructionRecord>(
            new ActiveAnalysisInstructionQuery(kind),
            cancellationToken);
        return instruction?.PromptTemplate;
    }
}
