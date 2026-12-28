namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public enum AnalysisInstructionKind
{
    Discovery,
    Itemization,
    Valuation,
    Qualification
}

public sealed record AnalysisInstructionRecord(
    int Id,
    string Name,
    string PromptTemplate,
    string ModelName,
    int Version,
    AnalysisInstructionKind Kind);
