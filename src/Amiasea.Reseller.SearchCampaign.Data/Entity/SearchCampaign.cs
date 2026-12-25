using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class SearchCampaign
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string DiscoveryInstructions { get; set; } = string.Empty;

    // General baseline instructions for the AI agent on resale valuation
    public string GlobalValuationPrompt { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinimumTargetMargin { get; set; }

    // Navigation properties
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<CampaignSourceAssignment> SourceAssignments { get; set; } = new List<CampaignSourceAssignment>();
    public ICollection<SearchTarget> Targets { get; set; } = new List<SearchTarget>();
    public ICollection<CampaignQuota> Quotas { get; set; } = new List<CampaignQuota>();
}
