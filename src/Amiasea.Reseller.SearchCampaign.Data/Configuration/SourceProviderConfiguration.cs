using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class SourceProviderConfiguration : IEntityTypeConfiguration<SourceProvider>
{
    public void Configure(EntityTypeBuilder<SourceProvider> builder)
    {
        builder.ToTable("SourceProviders", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.WebsiteUrl)
            .HasMaxLength(2048);

        builder.Property(x => x.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasMany(x => x.SourceConfigs)
            .WithOne(x => x.SourceProvider)
            .HasForeignKey(x => x.SourceProviderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
