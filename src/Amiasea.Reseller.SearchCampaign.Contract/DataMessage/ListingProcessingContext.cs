namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingProcessingContext(int ListingId);

public sealed record ListingProcessingResult(
    ListingRecord? Listing,
    SearchCampaignRecord? Campaign,
    IReadOnlyList<ItemizedProductRecord> Items,
    ListingValuationRecord? Valuation,
    int? AnalysisRunId);
