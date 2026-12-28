namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingItemizedMessage(
    int ListingId,
    IReadOnlyList<ItemizedProductRecord> Items,
    string? CorrelationId = null);
