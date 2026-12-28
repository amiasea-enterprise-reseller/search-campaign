using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class AnalysisInstruction
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PromptTemplate { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public AnalysisInstructionKind Kind { get; set; }
}
