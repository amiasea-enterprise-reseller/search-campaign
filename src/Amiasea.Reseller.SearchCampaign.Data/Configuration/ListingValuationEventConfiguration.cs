using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ListingValuationEventConfiguration : IEntityTypeConfiguration<ListingValuationEvent>
{
    public void Configure(EntityTypeBuilder<ListingValuationEvent> builder)
    {
        builder.ToTable("ListingValuationEvents", "Campaign");

        // Key is configured on the root ListingAnalysisEvent type (TPT).

        builder.HasOne(x => x.ListingValuation)
            .WithOne()
            .HasForeignKey<ListingValuationEvent>(x => x.ListingValuationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
