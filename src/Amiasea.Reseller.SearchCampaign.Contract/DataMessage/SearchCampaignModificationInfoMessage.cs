namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

/// <summary>
/// Updates a search campaign. Null values leave the existing field unchanged.
/// </summary>
public sealed record SearchCampaignModificationInfoMessage(
    int Id,
    string? Name = null,
    string? DiscoveryInstructions = null,
    string? GlobalValuationPrompt = null,
    decimal? MinimumTargetMargin = null,
    bool? IsActive = null);
