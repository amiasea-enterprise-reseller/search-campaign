using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetSourceConfigsHandler(SearchCampaignDbContext db)
{
    public async Task<IReadOnlyList<SourceConfigRecord>> HandleAsync(
        SourceConfigDirectoryQuery message,
        CancellationToken cancellationToken)
    {
        var configs = await db.SourceConfigs
            .AsNoTracking()
            .OrderBy(config => config.Name)
            .ToListAsync(cancellationToken);

        return configs
            .Select(config => new SourceConfigRecord(
                config.Id,
                config.SourceProviderId,
                config.Name,
                config.Endpoint,
                config.ConfigurationJson,
                config.IsEnabled))
            .ToArray();
    }
}
