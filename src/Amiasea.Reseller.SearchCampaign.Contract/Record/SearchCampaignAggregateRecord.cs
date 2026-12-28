namespace Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record SearchCampaignAggregateRecord(
    SearchCampaignRecord Campaign,
    bool IsActive,
    IReadOnlyList<SearchSourceRecord> SourceAssignments,
    IReadOnlyList<SearchTargetRecord> Targets);
