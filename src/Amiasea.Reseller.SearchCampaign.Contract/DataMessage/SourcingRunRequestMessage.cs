namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record SourcingRunRequestMessage(
    int SearchCampaignId,
    string? CorrelationId = null);
