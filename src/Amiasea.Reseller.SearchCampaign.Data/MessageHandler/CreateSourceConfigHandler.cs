using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.MessageHandler;

public sealed class CreateSourceConfigHandler(SearchCampaignDbContext db)
{
    public async Task<SourceConfigRecord> HandleAsync(
        SourceConfigRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message.Name);

        var providerExists = await db.SourceProviders
            .AnyAsync(item => item.Id == message.SourceProviderId, cancellationToken);

        if (!providerExists)
        {
            throw new KeyNotFoundException($"Source provider {message.SourceProviderId} was not found.");
        }

        var config = new SourceConfig
        {
            SourceProviderId = message.SourceProviderId,
            Name = message.Name,
            Endpoint = message.Endpoint,
            ConfigurationJson = message.ConfigurationJson,
            IsEnabled = message.IsEnabled
        };

        db.SourceConfigs.Add(config);
        await db.SaveChangesAsync(cancellationToken);

        return new SourceConfigRecord(
            config.Id,
            config.SourceProviderId,
            config.Name,
            config.Endpoint,
            config.ConfigurationJson,
            config.IsEnabled);
    }
}
