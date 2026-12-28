namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

/// <summary>
/// Requests consumption of a campaign quota unit. Scaffolded: the Data handler is not
/// </summary>
public sealed record QuotaUsageRecordMessage(
    int CampaignId,
    int? SourceConfigId,
    CampaignQuotaMetricRecord Metric,
    int Units,
    DateTime PerRunWindowStart,
    string? CorrelationId = null);
