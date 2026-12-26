namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record SourceConfigRecord(
    int Id,
    int SourceProviderId,
    string Name,
    string? Endpoint,
    string? ConfigurationJson,
    bool IsEnabled);
