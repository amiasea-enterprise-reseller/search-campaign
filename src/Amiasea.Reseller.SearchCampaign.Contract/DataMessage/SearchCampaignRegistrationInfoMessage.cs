namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record SearchCampaignRegistrationInfoMessage(
    string Name,
    string DiscoveryInstructions,
    string GlobalValuationPrompt,
    decimal? MinimumTargetMargin);
