using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class GetSourceProvidersHandler(SearchCampaignDbContext db)
{
    public async Task<IReadOnlyList<SourceProviderRecord>> HandleAsync(
        SourceProviderDirectoryQuery message,
        CancellationToken cancellationToken)
    {
        var providers = await db.SourceProviders
            .AsNoTracking()
            .OrderBy(provider => provider.Code)
            .ToListAsync(cancellationToken);

        return providers
            .Select(provider => new SourceProviderRecord(
                provider.Id,
                provider.Code,
                provider.Name,
                Enum.Parse<SourceProviderTypeRecord>(provider.Type.ToString()),
                provider.WebsiteUrl,
                provider.IsEnabled))
            .ToArray();
    }
}
