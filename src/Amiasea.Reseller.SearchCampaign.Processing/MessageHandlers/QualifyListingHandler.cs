using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandlers;

public sealed class QualifyListingHandler(
    ListingQualificationService service,
    ILogger<QualifyListingHandler> logger)
{
    public async Task HandleAsync(QualifyListingMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Qualifying listing. ListingId={ListingId}, CorrelationId={CorrelationId}",
            command.DiscoveredListingId,
            command.CorrelationId);

        await service.QualifyAsync(command.DiscoveredListingId, command.CorrelationId, ct);
    }
}
