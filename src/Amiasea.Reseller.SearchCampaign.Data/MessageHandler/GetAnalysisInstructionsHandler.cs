using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetAnalysisInstructionsHandler(SearchCampaignDbContext db)
{
    public async Task<IReadOnlyList<AnalysisInstructionRecord>> HandleAsync(
        AnalysisInstructionDirectoryQuery message,
        CancellationToken cancellationToken)
    {
        var query = db.AnalysisInstructions.AsNoTracking().AsQueryable();

        if (message.Kind is { } kind)
        {
            query = query.Where(instruction => instruction.Kind == kind);
        }

        var instructions = await query
            .OrderBy(instruction => instruction.Kind)
            .ThenByDescending(instruction => instruction.Version)
            .ToListAsync(cancellationToken);

        return instructions
            .Select(instruction => new AnalysisInstructionRecord(
                instruction.Id,
                instruction.Name,
                instruction.PromptTemplate,
                instruction.ModelName,
                instruction.Version,
                instruction.Kind))
            .ToArray();
    }
}
