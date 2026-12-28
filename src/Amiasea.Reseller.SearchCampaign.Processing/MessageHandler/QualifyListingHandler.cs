using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class QualifyListingHandler(
    ListingQualificationService service,
    ILogger<QualifyListingHandler> logger)
{
    public async Task HandleAsync(ListingQualificationRequestMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Qualifying listing. ListingId={ListingId}, CorrelationId={CorrelationId}",
            command.DiscoveredListingId,
            command.CorrelationId);

        var result = await service.QualifyAsync(command.DiscoveredListingId, command.CorrelationId, ct);

        if (result.IsQualified)
        {
            logger.LogInformation(
                "Qualification completed. ListingId={ListingId}, CorrelationId={CorrelationId}, Reason={Reason}",
                command.DiscoveredListingId,
                command.CorrelationId,
                result.Reason);
        }
        else
        {
            logger.LogWarning(
                "Qualification rejected listing. ListingId={ListingId}, CorrelationId={CorrelationId}, Reason={Reason}",
                command.DiscoveredListingId,
                command.CorrelationId,
                result.Reason);
        }
    }
}
