namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

/// <summary>
/// Triggers campaign listing discovery for an active search campaign.
/// </summary>
public sealed record CampaignSourcingRequestMessage(
    int CampaignId,
    string? CorrelationId = null);

