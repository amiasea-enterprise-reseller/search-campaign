namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

public sealed record ListingValuationRequestMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);
