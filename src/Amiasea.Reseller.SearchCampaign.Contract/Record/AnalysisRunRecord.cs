namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record AnalysisRunRecord(
    int Id,
    int ListingItemizationEventId,
    int ListingValuationEventId);
