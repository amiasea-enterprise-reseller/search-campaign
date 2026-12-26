namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record CampaignSourceAssignmentRecord(
    int Id,
    int SearchCampaignId,
    int SourceConfigId,
    bool IsEnabled,
    string? AssignmentInstructions);
