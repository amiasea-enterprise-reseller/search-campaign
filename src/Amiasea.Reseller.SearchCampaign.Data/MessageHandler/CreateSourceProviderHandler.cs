using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateSourceProviderHandler(SearchCampaignDbContext db)
{
    public async Task<SourceProviderRecord> HandleAsync(
        SourceProviderRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message.Code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message.Name);

        var provider = new SourceProvider
        {
            Code = message.Code,
            Name = message.Name,
            Type = Enum.Parse<SourceProviderType>(message.Type.ToString()),
            WebsiteUrl = message.WebsiteUrl,
            IsEnabled = true
        };

        db.SourceProviders.Add(provider);
        await db.SaveChangesAsync(cancellationToken);

        return new SourceProviderRecord(
            provider.Id,
            provider.Code,
            provider.Name,
            message.Type,
            provider.WebsiteUrl,
            provider.IsEnabled);
    }
}
