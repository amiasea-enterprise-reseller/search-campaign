namespace Amiasea.Reseller.SearchCampaign.Contract.Message;

public sealed record ValuateListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);
