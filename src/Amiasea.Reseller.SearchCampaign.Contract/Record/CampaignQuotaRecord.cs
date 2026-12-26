namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record CampaignQuotaRecord(
    int Id,
    int SearchCampaignId,
    int? SourceConfigId,
    CampaignQuotaMetricRecord Metric,
    CampaignQuotaWindowRecord Window,
    int MaximumUnits);

public enum CampaignQuotaMetricRecord
{
    SearchRequests,
    CandidateListings,
    ProcessingRuns
}

public enum CampaignQuotaWindowRecord
{
    PerRun,
    Hourly,
    Daily,
    Weekly
}
