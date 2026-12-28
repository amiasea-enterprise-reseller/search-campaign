namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingStatusModificationInfoMessage(
    int ListingId,
    ListingStatusRecord Status,
    int? AnalysisRunId = null,
    string? CorrelationId = null);
