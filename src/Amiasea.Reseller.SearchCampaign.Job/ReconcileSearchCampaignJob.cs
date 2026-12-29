using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Quartz;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Job;

public sealed class ReconcileSearchCampaignJob(IMessageBus messageBus) : IJob
{
    // Thin job: only publishes the reconcile message. The reconciliation
    // logic lives in the processing layer.
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        await messageBus.PublishAsync(new ReconcileSearchCampaignRequestMessage());
    }
}
