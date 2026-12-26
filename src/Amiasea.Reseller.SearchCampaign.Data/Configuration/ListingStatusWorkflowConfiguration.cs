using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ListingStatusWorkflowConfiguration : IEntityTypeConfiguration<ListingStatusWorkflow>
{
    public void Configure(EntityTypeBuilder<ListingStatusWorkflow> builder)
    {
        builder.ToTable("ListingStatusWorkflows", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.HasOne(x => x.Listing)
            .WithMany()
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.AnalysisRun)
            .WithMany()
            .HasForeignKey(x => x.AnalysisRunId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.ListingStatus)
            .IsRequired();

        // Status progression rules (declarative only — no decision logic here):
        // Discovered -> Qualified  (listing passed campaign qualification criteria)
        // Discovered -> Rejected   (listing failed campaign qualification criteria)
        // Qualified -> immutable   (terminal state, no further progression)
        // Rejected  -> immutable   (terminal state, no further progression)
        // These rules are enforced by the domain service layer when writing new rows.
    }
}
