using Microsoft.Extensions.Logging;
using Amiasea.Reseller.SearchCampaign.Contract.Message;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandlers;

public sealed class StartSearchCampaignHandler(
    ILogger<StartSearchCampaignHandler> logger)
{
    public async Task HandleAsync(StartSearchCampaignMessage command, CancellationToken ct)
    {
        logger.LogInformation(
            "Starting search campaign discovery. CampaignId={CampaignId}, CorrelationId={CorrelationId}",
            command.CampaignId,
            command.CorrelationId);
    }
}
