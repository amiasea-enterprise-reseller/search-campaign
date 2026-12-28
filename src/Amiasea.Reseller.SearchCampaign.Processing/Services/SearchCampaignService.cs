using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class SearchCampaignService(
    IListingDiscoveryAgent discoveryAgent,
    IMessageBus messageBus)
{
    public async Task<IReadOnlyList<DiscoveredListingRecord>> DiscoverAsync(
        int campaignId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        var campaign = await messageBus.InvokeAsync<SearchCampaignAggregateRecord>(
            new SearchCampaignDetailsQuery(campaignId, correlationId),
            cancellationToken)
            ?? throw new KeyNotFoundException($"Search campaign {campaignId} was not found.");

        if (!campaign.IsActive)
        {
            throw new InvalidOperationException($"Search campaign {campaignId} is inactive.");
        }

        var assignments = campaign.SourceAssignments.ToArray();
        if (assignments.Length == 0)
        {
            throw new InvalidOperationException(
                $"Search campaign {campaignId} has no enabled source assignments.");
        }

        var sourceConfigIds = assignments
            .Select(assignment => assignment.Id)
            .Distinct()
            .ToArray();

        var listingIdentities = (await messageBus.InvokeAsync<ListingIdentitySet>(
                new ExistingListingIdentitiesQuery(sourceConfigIds, correlationId),
                cancellationToken))
            .Identities
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var discovered = new List<(DiscoveredListingRecord Record, int SourceConfigId, string SourceCode, string Identity)>();
        var runStartedAt = DateTime.UtcNow;

        foreach (var assignment in assignments)
        {
            foreach (var target in campaign.Targets)
            {
                await messageBus.PublishAsync(
                    new QuotaUsageRecordMessage(
                        campaign.Campaign.Id,
                        assignment.Id,
                        CampaignQuotaMetricRecord.SearchRequests,
                        1,
                        runStartedAt,
                        correlationId));

                var campaignRecord = campaign.Campaign;
                var targetRecord = target;
                var sourceRecord = assignment;

                var results = await discoveryAgent.SearchAsync(
                    campaignRecord,
                    targetRecord,
                    sourceRecord,
                    cancellationToken);

                foreach (var result in results)
                {
                    var identity = GetIdentity(
                        assignment.SourceProviderId,
                        result.ExternalListingId,
                        result.ListingUrl);

                    if (!listingIdentities.Add(identity))
                    {
                        continue;
                    }

                    discovered.Add((result, assignment.Id, assignment.SourceProviderCode, identity));
                }
            }
        }

        foreach (var sourceGroup in discovered.GroupBy(item => item.SourceConfigId))
        {
            await messageBus.PublishAsync(
                new QuotaUsageRecordMessage(
                    campaign.Campaign.Id,
                    sourceGroup.Key,
                    CampaignQuotaMetricRecord.CandidateListings,
                    sourceGroup.Count(),
                    runStartedAt,
                    correlationId));
        }

        var messageCorrelationId = correlationId ?? Guid.NewGuid().ToString("N");

        foreach (var (record, sourceConfigId, sourceCode, _) in discovered)
        {
            var listingId = await messageBus.InvokeAsync<int>(
                new DiscoveredListingRegistrationInfoMessage(
                    campaign.Campaign.Id,
                    record,
                    messageCorrelationId,
                    sourceConfigId),
                cancellationToken);

            await messageBus.PublishAsync(
                new CandidateRegistrationInfoMessage(listingId, sourceCode, record.ExternalListingId, messageCorrelationId));
            await messageBus.PublishAsync(
                new CandidateAnalysisRequestMessage(
                    listingId,
                    sourceCode,
                    record.ExternalListingId,
                    messageCorrelationId));
        }

        return discovered.Select(item => item.Record).ToArray();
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
