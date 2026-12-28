using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateSearchTargetHandler(SearchCampaignDbContext db)
{
    public async Task<SearchTargetRecord> HandleAsync(
        SearchTargetRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message.FuzzyQuery);

        var campaignExists = await db.SearchCampaigns
            .AnyAsync(item => item.Id == message.SearchCampaignId, cancellationToken);

        if (!campaignExists)
        {
            throw new KeyNotFoundException($"Search campaign {message.SearchCampaignId} was not found.");
        }

        var target = new SearchTarget
        {
            SearchCampaignId = message.SearchCampaignId,
            FuzzyQuery = message.FuzzyQuery,
            IsPartOrComponent = message.IsPartOrComponent,
            EstimatedResaleValue = message.EstimatedResaleValue
        };

        db.SearchTargets.Add(target);
        await db.SaveChangesAsync(cancellationToken);

        return new SearchTargetRecord(
            target.Id,
            target.SearchCampaignId,
            target.FuzzyQuery,
            target.IsPartOrComponent,
            target.EstimatedResaleValue);
    }
}
