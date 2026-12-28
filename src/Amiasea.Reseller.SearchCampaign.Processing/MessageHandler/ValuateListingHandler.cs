using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class ValuateListingHandler(
    IListingValuationAgent valuationAgent,
    IMessageBus messageBus,
    ILogger<ValuateListingHandler> logger)
{
    public async Task HandleAsync(ListingValuationRequestMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Valuating listing. ListingId={ListingId}, CorrelationId={CorrelationId}",
            command.DiscoveredListingId,
            command.CorrelationId);

        var context = await messageBus.InvokeAsync<ListingProcessingResult>(
            new ListingProcessingContext(command.DiscoveredListingId), ct);
        if (context.Listing is null || context.Campaign is null)
        {
            throw new KeyNotFoundException($"Listing {command.DiscoveredListingId} was not found.");
        }

        var valuation = await valuationAgent.ValuateAsync(context.Listing, context.Campaign, context.Items, ct);

        var correlationId = command.CorrelationId ?? Guid.NewGuid().ToString("N");
        await messageBus.PublishAsync(new ListingValuedMessage(
            command.DiscoveredListingId,
            valuation,
            correlationId));
    }
}
