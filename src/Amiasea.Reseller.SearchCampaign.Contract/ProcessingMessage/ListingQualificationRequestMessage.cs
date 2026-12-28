namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

public sealed record ListingQualificationRequestMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);
