namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record AnalysisEventRecord(
    int Id,
    string Kind,
    DateTime OccurredAt,
    string? EvidenceJson,
    int? AnalysisInstructionId,
    IReadOnlyList<ItemizedProductRecord> Items,
    ListingValuationRecord? Valuation);
