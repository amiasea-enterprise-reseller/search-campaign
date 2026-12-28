namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record AnalysisRunDetailRecord(
    int Id,
    IReadOnlyList<AnalysisEventRecord> Events);
