using System.Text.Json;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class ListingQualificationService(
    IListingQualificationAgent qualificationAgent,
    IMessageBus? messageBus = null)
{
    public async Task<QualificationResult> QualifyAsync(
        int listingId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        if (messageBus is null)
        {
            throw new InvalidOperationException("IMessageBus is required.");
        }

        var context = await messageBus.InvokeAsync<ListingProcessingResult>(
            new ListingProcessingContext(listingId), cancellationToken);
        if (context.Listing is null || context.Campaign is null)
        {
            throw new KeyNotFoundException($"Listing {listingId} was not found.");
        }

        var result = await qualificationAgent.QualifyAsync(
            context.Listing,
            context.Campaign,
            context.Items,
            context.Valuation,
            cancellationToken);

        await messageBus.PublishAsync(
            new ListingStatusModificationInfoMessage(
                listingId,
                result.IsQualified ? ListingStatusRecord.Qualified : ListingStatusRecord.Rejected,
                context.AnalysisRunId,
                correlationId));

        if (result.IsQualified)
        {
            await messageBus.InvokeAsync<QualifiedListingAchievementRecord>(
                new QualifiedListingAchievementRegistrationInfoMessage(
                    listingId,
                    context.Campaign.Id,
                    result.Reason,
                    "SearchCampaign",
                    DateTime.UtcNow,
                    correlationId,
                    context.Items is null ? null : JsonSerializer.Serialize(context.Items)),
                cancellationToken);
        }

        return result;
    }
}
