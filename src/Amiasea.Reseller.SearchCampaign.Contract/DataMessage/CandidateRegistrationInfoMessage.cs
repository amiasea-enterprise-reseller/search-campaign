namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record CandidateRegistrationInfoMessage(
    int ListingId,
    string Source,
    string? ExternalListingId = null,
    string? CorrelationId = null);
