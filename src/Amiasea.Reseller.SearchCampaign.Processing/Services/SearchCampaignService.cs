using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Processing.Mappings;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

    public sealed class SearchCampaignService(
        SearchCampaignDbContext db,
        IListingDiscoveryAgent discoveryAgent,
        IMessageBus messageBus,
        ContractEntityMapper mapper,
        CampaignQuotaService quotaService)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<Listing>> DiscoverAsync(
        int campaignId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        var campaign = await db.SearchCampaigns
            .Include(item => item.Targets)
            .Include(item => item.SourceAssignments)
                .ThenInclude(source => source.SourceConfig)
                    .ThenInclude(config => config.SourceProvider)
            .SingleOrDefaultAsync(item => item.Id == campaignId, cancellationToken)
            ?? throw new KeyNotFoundException($"Search campaign {campaignId} was not found.");

        if (!campaign.IsActive)
        {
            throw new InvalidOperationException($"Search campaign {campaignId} is inactive.");
        }

        var assignments = campaign.SourceAssignments
            .Where(assignment => assignment.IsEnabled &&
                                 assignment.SourceConfig.IsEnabled &&
                                 assignment.SourceConfig.SourceProvider.IsEnabled)
            .ToArray();

        if (assignments.Length == 0)
        {
            throw new InvalidOperationException(
                $"Search campaign {campaignId} has no enabled source assignments.");
        }

        var sourceConfigLookup = assignments
            .ToDictionary(assignment => assignment.SourceConfigId,
                          assignment => assignment.SourceConfig);

        var sourceConfigIds = assignments
            .Select(assignment => assignment.SourceConfigId)
            .Distinct()
            .ToArray();

        var existingListings = await db.Listings
            .AsNoTracking()
            .Where(listing => sourceConfigIds.Contains(listing.SourceConfigId.Value))
            .Select(listing => new
            {
                listing.SourceConfigId,
                listing.ExternalListingId,
                listing.ListingUrl
            })
            .ToArrayAsync(cancellationToken);

        var listingIdentities = existingListings
            .Select(listing => GetIdentity(
                sourceConfigLookup[listing.SourceConfigId.Value].SourceProviderId,
                listing.ExternalListingId,
                listing.ListingUrl))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var discovered = new List<(Listing Listing, string SourceCode)>();
        var runStartedAt = DateTime.UtcNow;

        foreach (var assignment in assignments)
        {
            foreach (var target in campaign.Targets)
            {
                await quotaService.ConsumeAsync(
                    campaign.Id,
                    assignment.SourceConfigId,
                    CampaignQuotaMetric.SearchRequests,
                    1,
                    runStartedAt,
                    cancellationToken);

                var campaignRecord = mapper.ToRecord(campaign);
                var targetRecord = mapper.ToRecord(target);
                var sourceRecord = new SearchSourceRecord(
                    assignment.SourceConfig.Id,
                    assignment.SourceConfig.SourceProviderId,
                    assignment.SourceConfig.SourceProvider.Code,
                    assignment.AssignmentInstructions);

                var results = await discoveryAgent.SearchAsync(
                    campaignRecord,
                    targetRecord,
                    sourceRecord,
                    cancellationToken);

                foreach (var result in results)
                {
                    if (!listingIdentities.Add(GetIdentity(
                            assignment.SourceConfig.SourceProviderId,
                            result.ExternalListingId,
                            result.ListingUrl)))
                    {
                        continue;
                    }

                    discovered.Add((
                        MapListing(result, campaign.Id, assignment.SourceConfigId),
                        assignment.SourceConfig.SourceProvider.Code));
                }
            }
        }

        foreach (var sourceGroup in discovered.GroupBy(item => item.Listing.SourceConfigId.Value))
        {
            await quotaService.ConsumeAsync(
                campaign.Id,
                sourceGroup.Key,
                CampaignQuotaMetric.CandidateListings,
                sourceGroup.Count(),
                runStartedAt,
                cancellationToken);
        }

        db.Listings.AddRange(discovered.Select(item => item.Listing));
        await db.SaveChangesAsync(cancellationToken);

        var messageCorrelationId = correlationId ?? Guid.NewGuid().ToString("N");
        foreach (var (listing, sourceCode) in discovered)
        {
            await messageBus.PublishAsync(new CandidateListingMessage(
                listing.Id,
                sourceCode,
                listing.ExternalListingId,
                messageCorrelationId));
        }

        return discovered.Select(item => item.Listing).ToArray();
    }

    private static Listing MapListing(
        DiscoveredListingRecord result,
        int campaignId,
        int sourceConfigId)
    {
        return new Listing
        {
            Id = 0,
            SearchCampaignId = campaignId,
            SourceConfigId = sourceConfigId,
            ListingUrl = result.ListingUrl,
            ExternalListingId = result.ExternalListingId,
            RawTitle = result.RawTitle,
            RawDescription = result.RawDescription,
            CurrencyCode = result.CurrencyCode,
            AskingPrice = result.AskingPrice,
            Status = ListingStatus.Discovered,
            StatusChangedAt = DateTime.UtcNow,
            SellerName = result.SellerName,
            DiscoveredAt = DateTime.UtcNow,
        };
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
