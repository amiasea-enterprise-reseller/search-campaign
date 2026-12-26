namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record CampaignQuotaUsageRecord(
    int Id,
    int CampaignQuotaId,
    DateTime WindowStartsAt,
    int UnitsConsumed,
    DateTime UpdatedAt);
