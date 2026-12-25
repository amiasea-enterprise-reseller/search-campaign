namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public sealed class CampaignSourceAssignment
{
    public int Id { get; set; }

    public int SearchCampaignId { get; set; }
    public SearchCampaign SearchCampaign { get; set; } = null!;

    public int SourceConfigId { get; set; }
    public SourceConfig SourceConfig { get; set; } = null!;

    public bool IsEnabled { get; set; } = true;

    public string? AssignmentInstructions { get; set; }
}
