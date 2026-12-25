using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("Listings", "Campaign");

        builder.Property(x => x.ListingUrl)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(x => x.ExternalListingId)
            .HasMaxLength(200);

        builder.Property(x => x.RawTitle)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.RawDescription)
            .HasMaxLength(4000);

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");

        builder.Property(x => x.AskingPrice)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.StatusChangedAt)
            .IsRequired();

        builder.Property(x => x.IsDeemedValuable)
            .IsRequired();

        builder.Property(x => x.AiValuationReasoning)
            .HasMaxLength(4000);

        builder.Property(x => x.TotalEstimatedResaleValue)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.DiscoveredAt)
            .IsRequired();

        builder.HasOne(x => x.SearchCampaign)
            .WithMany(x => x.Listings)
            .HasForeignKey(x => x.SearchCampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SourceConfig)
            .WithMany()
            .HasForeignKey(x => x.SourceConfigId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.ItemizedProducts)
            .WithOne(x => x.Listing)
            .HasForeignKey(x => x.ListingId);
    }
}
