using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using SearchCampaignEntity = Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateSearchCampaignHandler(SearchCampaignDbContext db)
{
    public async Task<SearchCampaignRecord> HandleAsync(
        SearchCampaignRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message.Name);

        var campaign = new SearchCampaignEntity
        {
            Name = message.Name,
            DiscoveryInstructions = message.DiscoveryInstructions,
            GlobalValuationPrompt = message.GlobalValuationPrompt,
            MinimumTargetMargin = message.MinimumTargetMargin,
            IsActive = true
        };

        db.SearchCampaigns.Add(campaign);
        await db.SaveChangesAsync(cancellationToken);

        return new SearchCampaignRecord(
            campaign.Id,
            campaign.Name,
            campaign.DiscoveryInstructions,
            campaign.GlobalValuationPrompt,
            campaign.MinimumTargetMargin);
    }
}
