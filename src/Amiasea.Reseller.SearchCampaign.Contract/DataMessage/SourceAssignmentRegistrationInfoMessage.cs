namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record SourceAssignmentRegistrationInfoMessage(
    int SearchCampaignId,
    int SourceConfigId,
    string? AssignmentInstructions = null,
    bool IsEnabled = true);
