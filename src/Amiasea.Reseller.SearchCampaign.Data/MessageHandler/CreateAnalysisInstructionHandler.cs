using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateAnalysisInstructionHandler(SearchCampaignDbContext db)
{
    public async Task<AnalysisInstructionRecord> HandleAsync(
        AnalysisInstructionRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(message.PromptTemplate);

        var maxVersion = await db.AnalysisInstructions
            .Where(instruction => instruction.Kind == message.Kind)
            .Select(instruction => (int?)instruction.Version)
            .MaxAsync(cancellationToken) ?? 0;

        var previouslyActive = await db.AnalysisInstructions
            .Where(instruction => instruction.Kind == message.Kind && instruction.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var instruction in previouslyActive)
        {
            instruction.IsActive = false;
        }

        var newInstruction = new AnalysisInstruction
        {
            Name = message.Name,
            PromptTemplate = message.PromptTemplate,
            ModelName = message.ModelName,
            Kind = message.Kind,
            Version = maxVersion + 1,
            IsActive = true
        };

        db.AnalysisInstructions.Add(newInstruction);
        await db.SaveChangesAsync(cancellationToken);

        return new AnalysisInstructionRecord(
            newInstruction.Id,
            newInstruction.Name,
            newInstruction.PromptTemplate,
            newInstruction.ModelName,
            newInstruction.Version,
            newInstruction.Kind);
    }
}
