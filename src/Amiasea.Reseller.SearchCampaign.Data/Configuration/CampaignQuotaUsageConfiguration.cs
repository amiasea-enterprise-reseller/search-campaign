using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class CampaignQuotaUsageConfiguration : IEntityTypeConfiguration<CampaignQuotaUsage>
{
    public void Configure(EntityTypeBuilder<CampaignQuotaUsage> builder)
    {
        builder.ToTable("QuotaUsages", "Campaign", table => table.HasCheckConstraint(
            "CK_CampaignQuotaUsage_UnitsConsumed",
            "[UnitsConsumed] >= 0"));
        builder.HasIndex(x => new { x.CampaignQuotaId, x.WindowStartsAt }).IsUnique();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}

