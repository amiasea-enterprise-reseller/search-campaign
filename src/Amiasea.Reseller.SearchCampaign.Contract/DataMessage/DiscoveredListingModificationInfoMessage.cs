namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record DiscoveredListingModificationInfoMessage(
    int Id,
    DiscoveredListingRecord Listing,
    string? CorrelationId = null);
