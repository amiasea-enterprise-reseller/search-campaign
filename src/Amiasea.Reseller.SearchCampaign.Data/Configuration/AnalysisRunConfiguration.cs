using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class AnalysisRunConfiguration : IEntityTypeConfiguration<AnalysisRun>
{
    public void Configure(EntityTypeBuilder<AnalysisRun> builder)
    {
        builder.ToTable("AnalysisRuns", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.HasOne(x => x.ListingItemizationEvent)
            .WithOne()
            .HasForeignKey<AnalysisRun>(x => x.ListingItemizationEventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ListingValuationEvent)
            .WithOne()
            .HasForeignKey<AnalysisRun>(x => x.ListingValuationEventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
