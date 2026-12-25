using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class CampaignSourceAssignmentConfiguration : IEntityTypeConfiguration<CampaignSourceAssignment>
{
    public void Configure(EntityTypeBuilder<CampaignSourceAssignment> builder)
    {
        builder.ToTable("CampaignSourceAssignments", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.AssignmentInstructions)
            .HasMaxLength(4000);

        builder.HasOne(x => x.SearchCampaign)
            .WithMany(x => x.SourceAssignments)
            .HasForeignKey(x => x.SearchCampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SourceConfig)
            .WithMany(x => x.CampaignAssignments)
            .HasForeignKey(x => x.SourceConfigId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.SearchCampaignId, x.SourceConfigId }).IsUnique();
    }
}
