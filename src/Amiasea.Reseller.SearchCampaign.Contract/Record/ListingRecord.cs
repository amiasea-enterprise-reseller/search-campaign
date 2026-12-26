namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingRecord(
    int Id,
    int SearchCampaignId,
    int? SourceConfigId,
    string ListingUrl,
    string? ExternalListingId,
    string RawTitle,
    string? RawDescription,
    string CurrencyCode,
    decimal? AskingPrice,
    DateTime? PostedAt,
    DateTime? EndsAt,
    int Status,
    DateTime StatusChangedAt,
    string? SellerName,
    string? ContactEmail,
    string? ContactPhone,
    string? DirectMessageUrl,
    bool IsDeemedValuable,
    string? AiValuationReasoning,
    decimal? TotalEstimatedResaleValue,
    DateTime DiscoveredAt);
