using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandlers;

public sealed class CandidateListingHandler(ILogger<CandidateListingHandler> logger)
{
    public async Task HandleAsync(CandidateListingMessage command, IMessageBus bus, CancellationToken ct)
    {
        logger.LogInformation(
            "Candidate listing received. ListingId={ListingId}, Source={Source}",
            command.DiscoveredListingId, command.Source);

        await bus.PublishAsync(new QualifyListingMessage(
            command.DiscoveredListingId,
            command.CorrelationId));
    }
}
