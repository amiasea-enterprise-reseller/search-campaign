using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Amiasea.Reseller.Common.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class Listing : Amiasea.Reseller.Common.Data.Entity.Listing
{
    public int SearchCampaignId { get; set; }
    public SearchCampaign SearchCampaign { get; set; } = null!;

    public int? SourceConfigId { get; set; }
    public SourceConfig? SourceConfig { get; set; }

    [Required]
    public string ListingUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ExternalListingId { get; set; }

    [MaxLength(300)]
    public string RawTitle { get; set; } = string.Empty;

    public string? RawDescription { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [Column(TypeName = "decimal(18,2)")]
    public decimal? AskingPrice { get; set; }

    public DateTime? PostedAt { get; set; }
    public DateTime? EndsAt { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.Discovered;
    public DateTime StatusChangedAt { get; set; } = DateTime.UtcNow;

    // Seller & Contact Information
    [MaxLength(150)]
    public string? SellerName { get; set; }
    [MaxLength(150)]
    public string? ContactEmail { get; set; }
    [MaxLength(50)]
    public string? ContactPhone { get; set; }
    public string? DirectMessageUrl { get; set; }

    // AI Evaluation Summary
    public bool IsDeemedValuable { get; set; }
    public string? AiValuationReasoning { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? TotalEstimatedResaleValue { get; set; }

    public DateTime DiscoveredAt { get; set; } = DateTime.UtcNow;

    // Campaign-domain instances only (types defined in Common.Data)
    public ICollection<ListingMedia> Media { get; set; } = [];
    public ICollection<ItemizedProduct> ItemizedProducts { get; set; } = [];
}
