using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class SourceConfigConfiguration : IEntityTypeConfiguration<SourceConfig>
{
    public void Configure(EntityTypeBuilder<SourceConfig> builder)
    {
        builder.ToTable("SourceConfigs", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Endpoint)
            .HasMaxLength(2048);

        builder.Property(x => x.ConfigurationJson)
            .HasMaxLength(4000);

        builder.Property(x => x.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(x => x.SourceProvider)
            .WithMany(x => x.SourceConfigs)
            .HasForeignKey(x => x.SourceProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
