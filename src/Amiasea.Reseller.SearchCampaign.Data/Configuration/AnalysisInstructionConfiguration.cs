using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Configuration;

public class AnalysisInstructionConfiguration
{
    public void Configure(EntityTypeBuilder<AnalysisInstruction> builder)
    {
        builder.ToTable("AnalysisInstructions", "Campaign");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PromptTemplate)
            .IsRequired();

        builder.Property(x => x.ModelName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Version)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.Kind)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();
    }
}
