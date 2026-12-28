namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record SourceConfigRegistrationInfoMessage(
    int SourceProviderId,
    string Name,
    string? Endpoint = null,
    string? ConfigurationJson = null,
    bool IsEnabled = true);
