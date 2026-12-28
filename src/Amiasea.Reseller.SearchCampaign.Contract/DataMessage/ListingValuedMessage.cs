namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ListingValuedMessage(
    int ListingId,
    ListingValuationRecord Valuation,
    string? CorrelationId = null);
