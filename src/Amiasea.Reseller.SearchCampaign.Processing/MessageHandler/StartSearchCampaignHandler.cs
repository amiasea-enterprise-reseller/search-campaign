using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class StartSearchCampaignHandler(
    SearchCampaignService service,
    ILogger<StartSearchCampaignHandler> logger)
{
    public async Task HandleAsync(CampaignSourcingRequestMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Starting search campaign discovery. CampaignId={CampaignId}, CorrelationId={CorrelationId}",
            command.CampaignId,
            command.CorrelationId);

        await service.DiscoverAsync(command.CampaignId, command.CorrelationId, ct);
    }
}
