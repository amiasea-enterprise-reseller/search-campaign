using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ItemizedProductConfiguration : IEntityTypeConfiguration<ItemizedProduct>
{
    public void Configure(EntityTypeBuilder<ItemizedProduct> builder)
    {
        builder.ToTable("ItemizedProducts", "Campaign");

        builder.HasOne(x => x.ListingItemizationEvent)
            .WithMany(x => x.ItemizedProducts)
            .HasForeignKey(x => x.ListingItemizationEventId)
            .OnDelete(DeleteBehavior.Cascade);

        // ListingId and Listing navigation are inherited from the Common.Data base type
        // and are configured in the Common.Data project TPT base mapping.
    }
}
