namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record SourceProviderRecord(
    int Id,
    string Code,
    string Name,
    SourceProviderTypeRecord Type,
    string? WebsiteUrl,
    bool IsEnabled);

public enum SourceProviderTypeRecord
{
    Marketplace,
    Classifieds,
    Reseller,
    Other
}
