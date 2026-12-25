using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ListingItemizationEventConfiguration : IEntityTypeConfiguration<ListingItemizationEvent>
{
    public void Configure(EntityTypeBuilder<ListingItemizationEvent> builder)
    {
        builder.ToTable("ListingItemizationEvents", "Campaign");

        // Key is configured on the root ListingAnalysisEvent type (TPT).
        // ItemizedProducts navigation is configured via ItemizedProductConfiguration
        // which maps the foreign key ListingItemizationEventId on ItemizedProduct.
    }
}
