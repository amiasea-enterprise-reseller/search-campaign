namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record SearchTargetRecord(
    int Id,
    int SearchCampaignId,
    string FuzzyQuery,
    bool IsPartOrComponent,
    decimal? EstimatedResaleValue);
