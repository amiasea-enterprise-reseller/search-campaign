using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetExistingListingIdentitiesHandler(SearchCampaignDbContext db)
{
    public async Task<ListingIdentitySet> HandleAsync(
        ExistingListingIdentitiesQuery message,
        CancellationToken cancellationToken)
    {
        if (message.SourceConfigIds is not { Count: > 0 })
        {
            return new ListingIdentitySet([]);
        }

        var listings = await db.Listings
            .AsNoTracking()
            .Where(listing =>
                listing.SourceConfigId.HasValue &&
                message.SourceConfigIds.Contains(listing.SourceConfigId.Value))
            .Select(listing => new
            {
                SourceProviderId = listing.SourceConfig!.SourceProviderId,
                listing.ExternalListingId,
                listing.ListingUrl
            })
            .ToArrayAsync(cancellationToken);

        var identities = listings
            .Select(listing => GetIdentity(
                listing.SourceProviderId,
                listing.ExternalListingId,
                listing.ListingUrl))
            .ToArray();

        return new ListingIdentitySet(identities);
    }

    private static string GetIdentity(
        int sourceProviderId,
        string? externalListingId,
        string listingUrl)
    {
        if (!string.IsNullOrWhiteSpace(externalListingId))
        {
            return $"provider:{sourceProviderId}:id:{externalListingId.Trim()}";
        }

        if (!Uri.TryCreate(listingUrl, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException(
                $"Listing URL '{listingUrl}' is not an absolute URI.");
        }

        var path = uri.AbsolutePath.TrimEnd('/');
        var builder = new UriBuilder(uri)
        {
            Fragment = string.Empty,
            Path = string.IsNullOrEmpty(path) ? "/" : path
        };
        var normalized = builder.Uri;
        var canonicalPath = normalized.AbsolutePath.TrimEnd('/');
        var canonicalUrl = string.Concat(
            normalized.GetLeftPart(UriPartial.Authority),
            canonicalPath,
            normalized.Query);
        return $"provider:{sourceProviderId}:url:{canonicalUrl}";
    }
}
