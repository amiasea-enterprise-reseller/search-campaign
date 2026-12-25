using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ListingAnalysisEventConfiguration : IEntityTypeConfiguration<ListingAnalysisEvent>
{
    public void Configure(EntityTypeBuilder<ListingAnalysisEvent> builder)
    {
        builder.ToTable("ListingAnalysisEvents", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.OccurredAt)
            .IsRequired();

        builder.Property(x => x.EvidenceJson)
            .HasMaxLength(4000);

        builder.Property(x => x.ListingId)
            .IsRequired();

        builder.Property(x => x.AnalysisRunId)
            .IsRequired();

        builder.HasOne(x => x.Listing)
            .WithMany()
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AnalysisInstruction)
            .WithMany()
            .HasForeignKey(x => x.AnalysisInstructionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.AnalysisRun)
            .WithMany()
            .HasForeignKey(x => x.AnalysisRunId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
