using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using sc = Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class SearchCampaignConfiguration : IEntityTypeConfiguration<sc.SearchCampaign>
{
    public void Configure(EntityTypeBuilder<sc.SearchCampaign> builder)
    {
        builder.ToTable("SearchCampaigns", "Campaign");
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.DiscoveryInstructions).IsRequired();
        builder.Property(x => x.GlobalValuationPrompt).IsRequired();
        builder.Property(x => x.MinimumTargetMargin).HasPrecision(18, 2);
        builder.HasMany(x => x.Targets).WithOne(x => x.SearchCampaign).HasForeignKey(x => x.SearchCampaignId);
        builder.HasMany(x => x.SourceAssignments).WithOne(x => x.SearchCampaign).HasForeignKey(x => x.SearchCampaignId);
        builder.HasMany(x => x.Quotas).WithOne(x => x.SearchCampaign).HasForeignKey(x => x.SearchCampaignId);
    }
}
