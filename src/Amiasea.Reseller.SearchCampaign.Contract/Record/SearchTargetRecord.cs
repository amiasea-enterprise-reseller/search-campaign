namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record SearchTargetRecord(
    int Id,
    string FuzzyQuery,
    string SearchInstructions,
    bool IsPartOrComponent,
    decimal? EstimatedResaleValue);

