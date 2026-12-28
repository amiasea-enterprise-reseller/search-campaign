namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

public sealed record ListingItemizationRequestMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);
