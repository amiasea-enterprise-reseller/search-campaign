namespace Amiasea.Reseller.SearchCampaign.Contract.Message;

public sealed record ItemizeListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);
