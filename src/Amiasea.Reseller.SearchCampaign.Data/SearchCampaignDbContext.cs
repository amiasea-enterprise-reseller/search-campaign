using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.Common.Data;
using Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data;

public class SearchCampaignDbContext(DbContextOptions<SearchCampaignDbContext> options)
    : DataDbContext(options)
{
    public DbSet<Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign> SearchCampaigns => Set<Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign>();

    public DbSet<CampaignQuota> CampaignQuotas => Set<CampaignQuota>();

    public DbSet<CampaignQuotaUsage> CampaignQuotaUsages => Set<CampaignQuotaUsage>();

    public DbSet<Listing> Listings => Set<Listing>();

    public DbSet<ItemizedProduct> ItemizedProducts => Set<ItemizedProduct>();

    public DbSet<AnalysisInstruction> AnalysisInstructions => Set<AnalysisInstruction>();

    public DbSet<AnalysisRun> AnalysisRuns => Set<AnalysisRun>();

    public DbSet<ListingValuation> ListingValuations => Set<ListingValuation>();

    public DbSet<ListingStatusWorkflow> ListingStatusWorkflows => Set<ListingStatusWorkflow>();

    public DbSet<SourceConfig> SourceConfigs => Set<SourceConfig>();

    public DbSet<CampaignSourceAssignment> CampaignSourceAssignments => Set<CampaignSourceAssignment>();

    public DbSet<SearchTarget> SearchTargets => Set<SearchTarget>();

    public DbSet<SourceProvider> SourceProviders => Set<SourceProvider>();

    public DbSet<ListingAnalysisEvent> ListingAnalysisEvents => Set<ListingAnalysisEvent>();

    public DbSet<ListingItemizationEvent> ListingItemizationEvents => Set<ListingItemizationEvent>();

    public DbSet<ListingValuationEvent> ListingValuationEvents => Set<ListingValuationEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("search-campaign");

        // TPC mapping for common base types implemented in campaign domain
        modelBuilder.Entity<Listing>().UseTpcMappingStrategy().ToTable("Listings", "Campaign");
        modelBuilder.Entity<ItemizedProduct>().UseTpcMappingStrategy().ToTable("ItemizedProducts", "Campaign");

        // ListingMedia belongs in Campaign schema alongside Listings
        modelBuilder.Entity<Amiasea.Reseller.Common.Data.Entity.ListingMedia>().ToTable("ListingMedia", "Campaign");

        // TPT mapping for event hierarchy (same domain)
        modelBuilder.Entity<ListingAnalysisEvent>().UseTptMappingStrategy();

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SearchCampaignDbContext).Assembly);
    }
}
