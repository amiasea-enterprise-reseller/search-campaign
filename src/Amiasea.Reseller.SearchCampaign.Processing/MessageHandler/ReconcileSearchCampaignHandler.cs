using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.Services;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class ReconcileSearchCampaignHandler(ReconcileSearchCampaignService service)
{
    public async Task HandleAsync(
        ReconcileSearchCampaignRequestMessage message,
        CancellationToken cancellationToken) =>
        await service.ReconcileAsync(cancellationToken);
}
