using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class ItemizeListingHandler(
    IListingItemizationAgent itemizationAgent,
    IMessageBus messageBus,
    ILogger<ItemizeListingHandler> logger)
{
    public async Task HandleAsync(ListingItemizationRequestMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Itemizing listing. ListingId={ListingId}, CorrelationId={CorrelationId}",
            command.DiscoveredListingId,
            command.CorrelationId);

        var context = await messageBus.InvokeAsync<ListingProcessingResult>(
            new ListingProcessingContext(command.DiscoveredListingId), ct);
        if (context.Listing is null || context.Campaign is null)
        {
            throw new KeyNotFoundException($"Listing {command.DiscoveredListingId} was not found.");
        }

        var items = await itemizationAgent.ItemizeAsync(context.Listing, context.Campaign, ct);

        var correlationId = command.CorrelationId ?? Guid.NewGuid().ToString("N");
        await messageBus.PublishAsync(new ListingItemizedMessage(
            command.DiscoveredListingId,
            items.Select(item => new ItemizedProductRecord(
                0,
                command.DiscoveredListingId,
                0,
                item.PartNumber,
                item.Condition)).ToArray(),
            correlationId));
    }
}
