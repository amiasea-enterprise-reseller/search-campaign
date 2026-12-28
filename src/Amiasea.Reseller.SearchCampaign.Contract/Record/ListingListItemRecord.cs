namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingListItemRecord(
    int Id,
    string ListingUrl,
    string? ExternalListingId,
    string RawTitle,
    string CurrencyCode,
    decimal? AskingPrice,
    decimal? TotalEstimatedResaleValue,
    ListingStatusRecord? Status,
    DateTime DiscoveredAt);
