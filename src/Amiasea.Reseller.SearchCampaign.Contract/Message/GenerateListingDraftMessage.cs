namespace Amiasea.Reseller.SearchCampaign.Contract.Message;

public sealed record GenerateListingDraftMessage(
    int DiscoveredListingId,
    int? InventoryProductId = null,
    string? CorrelationId = null);
