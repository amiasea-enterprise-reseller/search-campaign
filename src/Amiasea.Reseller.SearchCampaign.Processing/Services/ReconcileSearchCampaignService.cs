using Microsoft.Extensions.Logging;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Services;

public sealed class ReconcileSearchCampaignService(
    IMessageBus messageBus,
    ILogger<ReconcileSearchCampaignService> logger)
{
    public async Task ReconcileAsync(CancellationToken cancellationToken)
    {
        var achievements = await messageBus.InvokeAsync<IReadOnlyList<QualifiedListingAchievementRecord>>(
            new AchievementLedgerQuery(),
            cancellationToken);

        // Stub reconciliation: listing statuses are already set during
        // qualification; this verifies the ledger view of our own achievements.
        var own = achievements.Count(a => a.SourceCapability == "SearchCampaign");

        logger.LogInformation(
            "Reconciled {Count} search campaign achievements.",
            own);
    }
}
