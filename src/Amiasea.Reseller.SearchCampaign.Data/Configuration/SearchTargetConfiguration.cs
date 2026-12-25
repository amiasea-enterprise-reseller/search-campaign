using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class SearchTargetConfiguration : IEntityTypeConfiguration<SearchTarget>
{
    public void Configure(EntityTypeBuilder<SearchTarget> builder)
    {
        builder.ToTable("SearchTargets", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.FuzzyQuery)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.IsPartOrComponent)
            .IsRequired();

        builder.Property(x => x.EstimatedResaleValue)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.SearchCampaign)
            .WithMany(x => x.Targets)
            .HasForeignKey(x => x.SearchCampaignId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
