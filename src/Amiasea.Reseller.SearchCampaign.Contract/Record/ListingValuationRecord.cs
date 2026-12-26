namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingValuationRecord(
    int Id,
    decimal Value,
    string Justification);
