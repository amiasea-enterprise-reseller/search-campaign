namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record DiscoveredListingRegistrationInfoMessage(
    int SearchCampaignId,
    DiscoveredListingRecord Listing,
    string? CorrelationId = null,
    int? SourceConfigId = null);
