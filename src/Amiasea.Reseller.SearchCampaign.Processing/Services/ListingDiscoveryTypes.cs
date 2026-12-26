using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed record ListingDiscoveryRequest(
    SearchCampaignRecord Campaign,
    SearchTargetRecord Target,
    SourceConfigRecord Source);

public sealed record ListingDiscoveryResponse(
    IReadOnlyList<ListingDiscoveryResult> Listings);

public sealed record ListingDiscoveryResult(
    string ListingUrl,
    string RawTitle,
    string? RawDescription,
    decimal? AskingPrice,
    string CurrencyCode,
    string? ExternalListingId,
    string? SellerName);
