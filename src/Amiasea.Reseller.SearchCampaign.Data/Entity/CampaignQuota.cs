using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public enum CampaignQuotaMetric
{
    SearchRequests,
    CandidateListings,
    ProcessingRuns
}

public enum CampaignQuotaWindow
{
    PerRun,
    Hourly,
    Daily,
    Weekly
}

public sealed class CampaignQuota
{
    public int Id { get; set; }
    public int SearchCampaignId { get; set; }
    public SearchCampaign SearchCampaign { get; set; } = null!;

    public int? SourceConfigId { get; set; }
    public SourceConfig? SourceConfig { get; set; }

    public CampaignQuotaMetric Metric { get; set; }
    public CampaignQuotaWindow Window { get; set; }
    public int MaximumUnits { get; set; }

    public ICollection<CampaignQuotaUsage> Usages { get; set; } = new List<CampaignQuotaUsage>();
}

