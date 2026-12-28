using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record SourceProviderRegistrationInfoMessage(
    string Code,
    string Name,
    SourceProviderTypeRecord Type,
    string? WebsiteUrl);
