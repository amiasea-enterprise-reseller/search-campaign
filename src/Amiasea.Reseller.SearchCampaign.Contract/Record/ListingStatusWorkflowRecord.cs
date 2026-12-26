namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingStatusWorkflowRecord(
    int Id,
    int ListingStatus,
    int AnalysisRunId);
