namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

/// <summary>
/// Requests the set of existing listing identities for the given source configs, used to
/// de-duplicate discovered listings against what has already been sourced.
/// </summary>
public sealed record ExistingListingIdentitiesQuery(
    IReadOnlyList<int> SourceConfigIds,
    string? CorrelationId = null);

/// <summary>
/// Response returned by <see cref="ExistingListingIdentitiesQuery"/>.
/// </summary>
public sealed record ListingIdentitySet(IReadOnlyList<string> Identities);