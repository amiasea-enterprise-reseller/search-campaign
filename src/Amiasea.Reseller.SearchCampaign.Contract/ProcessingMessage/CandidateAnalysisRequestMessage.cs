namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

/// <summary>
/// Entry-point message after a listing has been discovered and persisted.
/// </summary>
public sealed record CandidateAnalysisRequestMessage(
    int DiscoveredListingId,
    string Source,                          // "craigslist", "ebay", etc.
    string? ExternalListingId = null,
    string? CorrelationId = null);
