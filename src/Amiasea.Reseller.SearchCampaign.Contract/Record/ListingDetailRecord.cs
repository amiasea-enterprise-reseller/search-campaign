namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingDetailRecord(
    ListingRecord Listing,
    ListingStatusRecord? Status,
    IReadOnlyList<AnalysisRunDetailRecord> AnalysisRuns);
