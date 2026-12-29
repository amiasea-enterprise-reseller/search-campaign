using System.Linq.Expressions;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.Common.Contract;
using Amiasea.Reseller.SearchCampaign.Contract;
using Quartz;

namespace Amiasea.Reseller.SearchCampaign.Processing.MessageHandler;

public sealed class SearchCampaignAchievementReactionHandler : ReactionHandler<AchievementLoggedInfoMessage>
{
    public SearchCampaignAchievementReactionHandler(IScheduler scheduler)
        : base(scheduler)
    {
    }

    protected override Expression<Func<AchievementLoggedInfoMessage, bool>> ShouldReact =>
        m => m.SourceCapability == "SearchCampaign";

    protected override JobKey Job => new(SearchCampaignJobKeys.Reconcile);
}
