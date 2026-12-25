using System.ComponentModel.DataAnnotations;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public sealed class SourceConfig
{
    public int Id { get; set; }

    public int SourceProviderId { get; set; }
    public SourceProvider SourceProvider { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2048)]
    public string? Endpoint { get; set; }

    public string? ConfigurationJson { get; set; }

    public bool IsEnabled { get; set; } = true;

    public ICollection<CampaignSourceAssignment> CampaignAssignments { get; set; } = new List<CampaignSourceAssignment>();
}
