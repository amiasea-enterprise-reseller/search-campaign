namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record AnalysisInstructionRecord(
    int Id,
    string Name,
    string PromptTemplate,
    string ModelName,
    int Version,
    DateTime CreatedAt,
    bool IsActive);
