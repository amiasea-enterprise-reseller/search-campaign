using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class CandidateListingHandler(ILogger<CandidateListingHandler> logger)
{
    public async Task HandleAsync(CandidateAnalysisRequestMessage command, IMessageBus bus, CancellationToken ct)
    {
        logger.LogInformation(
            "Candidate listing received. ListingId={ListingId}, Source={Source}",
            command.DiscoveredListingId, command.Source);

        await bus.PublishAsync(new ListingItemizationRequestMessage(
            command.DiscoveredListingId,
            command.CorrelationId));
    }
}
