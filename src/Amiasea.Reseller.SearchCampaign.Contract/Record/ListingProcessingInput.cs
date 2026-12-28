namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingProcessingInput(
    ListingRecord Listing,
    SearchCampaignRecord Campaign,
    IReadOnlyList<ItemizedProductRecord> ItemizedProducts,
    ListingValuationRecord? Valuation,
    ListingStatusRecord? CurrentStatus,
    bool CampaignIsActive,
    int? AnalysisRunId);
