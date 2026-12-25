using System.ComponentModel.DataAnnotations;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public enum SourceProviderType
{
    Marketplace,
    Classifieds,
    Reseller,
    Other
}

public sealed class SourceProvider
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public SourceProviderType Type { get; set; }

    [MaxLength(2048)]
    public string? WebsiteUrl { get; set; }

    public bool IsEnabled { get; set; } = true;

    public ICollection<SourceConfig> SourceConfigs { get; set; } = new List<SourceConfig>();
}
