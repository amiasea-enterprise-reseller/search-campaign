namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

/// <summary>
/// Requests a search campaign and its enabled source assignments/targets for discovery.
/// </summary>
public sealed record SearchCampaignDetailsQuery(
    int CampaignId,
    string? CorrelationId = null);
