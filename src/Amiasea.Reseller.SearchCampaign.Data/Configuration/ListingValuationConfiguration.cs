using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ListingValuationConfiguration : IEntityTypeConfiguration<ListingValuation>
{
    public void Configure(EntityTypeBuilder<ListingValuation> builder)
    {
        builder.ToTable("ListingValuations", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Value)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Justification)
            .IsRequired();

        builder.HasOne(x => x.ListingValuationEvent)
            .WithOne()
            .HasForeignKey<ListingValuation>(x => x.ListingValuationEventId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
