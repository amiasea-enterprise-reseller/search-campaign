using System.ComponentModel.DataAnnotations;
using Amiasea.Reseller.SearchCampaign.GQL.Client.GraphQL;

namespace Amiasea.Reseller.SearchCampaign.Ui.Models;

public sealed class CampaignInputModel
{
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(200, ErrorMessage = "Name must be 200 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Discovery instructions are required.")]
    public string DiscoveryInstructions { get; set; } = string.Empty;

    [Required(ErrorMessage = "Global valuation prompt is required.")]
    public string GlobalValuationPrompt { get; set; } = string.Empty;

    [Range(0, 1, ErrorMessage = "Minimum target margin must be between 0 and 1.")]
    public decimal? MinimumTargetMargin { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class TargetInputModel
{
    [Required(ErrorMessage = "Fuzzy query is required.")]
    public string FuzzyQuery { get; set; } = string.Empty;

    public bool IsPartOrComponent { get; set; }

    public decimal? EstimatedResaleValue { get; set; }
}

public sealed class SourceProviderInputModel
{
    [Required(ErrorMessage = "Code is required.")]
    [MaxLength(50, ErrorMessage = "Code must be 50 characters or fewer.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    public SourceProviderTypeRecord Type { get; set; } = SourceProviderTypeRecord.Classifieds;

    [Url(ErrorMessage = "Website must be a valid URL.")]
    public string? WebsiteUrl { get; set; }
}

public sealed class SourceConfigInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a source provider.")]
    public int SourceProviderId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    public string? Endpoint { get; set; }

    public string? ConfigurationJson { get; set; }

    public bool IsEnabled { get; set; } = true;
}

public sealed class AssignSourceInputModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a source provider.")]
    public int SourceProviderId { get; set; }

    public int SourceConfigId { get; set; }

    public string? Instructions { get; set; }
}

public sealed class AnalysisInstructionInputModel
{
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Prompt template is required.")]
    public string PromptTemplate { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model name is required.")]
    public string ModelName { get; set; } = string.Empty;

    public AnalysisInstructionKind Kind { get; set; } = AnalysisInstructionKind.Itemization;
}
