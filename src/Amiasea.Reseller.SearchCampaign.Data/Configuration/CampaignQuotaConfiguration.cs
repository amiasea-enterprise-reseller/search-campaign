using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class CampaignQuotaConfiguration : IEntityTypeConfiguration<CampaignQuota>
{
    public void Configure(EntityTypeBuilder<CampaignQuota> builder)
    {
        builder.ToTable("Quotas", "Campaign", table => table.HasCheckConstraint(
            "CK_CampaignQuota_MaximumUnits",
            "[MaximumUnits] > 0"));
        builder.Property(x => x.Metric).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.Window).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(x => new { x.SearchCampaignId, x.SourceConfigId, x.Metric, x.Window }).IsUnique();
        builder.HasMany(x => x.Usages).WithOne(x => x.CampaignQuota).HasForeignKey(x => x.CampaignQuotaId);
    }
}

