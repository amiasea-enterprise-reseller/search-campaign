namespace Amiasea.Reseller.SearchCampaign.Contract.Message;

public sealed record QualifyListingMessage(
    int DiscoveredListingId,
    string? CorrelationId = null);
