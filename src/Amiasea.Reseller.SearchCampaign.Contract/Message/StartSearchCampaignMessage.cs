namespace Amiasea.Reseller.SearchCampaign.Contract.Message;

/// <summary>
/// Triggers campaign listing discovery for an active search campaign.
/// </summary>
public sealed record StartSearchCampaignMessage(
    int CampaignId,
    string? CorrelationId = null);

