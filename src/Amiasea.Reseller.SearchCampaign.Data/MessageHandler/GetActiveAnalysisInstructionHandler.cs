using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetActiveAnalysisInstructionHandler(SearchCampaignDbContext db)
{
    public async Task<AnalysisInstructionRecord?> HandleAsync(
        ActiveAnalysisInstructionQuery message,
        CancellationToken ct)
    {
        var instruction = await db.AnalysisInstructions
            .AsNoTracking()
            .Where(i => i.Kind == message.Kind && i.IsActive)
            .OrderByDescending(i => i.Version)
            .FirstOrDefaultAsync(ct);

        return instruction is null
            ? null
            : new AnalysisInstructionRecord(
                instruction.Id,
                instruction.Name,
                instruction.PromptTemplate,
                instruction.ModelName,
                instruction.Version,
                instruction.Kind);
    }
}
