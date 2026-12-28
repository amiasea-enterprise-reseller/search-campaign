namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record SearchTargetRegistrationInfoMessage(
    int SearchCampaignId,
    string FuzzyQuery,
    bool IsPartOrComponent,
    decimal? EstimatedResaleValue);
