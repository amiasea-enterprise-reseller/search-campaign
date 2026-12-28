namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

public sealed record ListingDraftRequestMessage(
    int DiscoveredListingId,
    int? InventoryProductId = null,
    string? CorrelationId = null);
