namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ItemizedProductRecord(
    int Id,
    int ListingId,
    int ListingItemizationEventId,
    string? PartNumber,
    string? Condition);
