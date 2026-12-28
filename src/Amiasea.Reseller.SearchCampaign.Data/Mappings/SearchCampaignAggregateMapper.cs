using Riok.Mapperly.Abstractions;
using sc = Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Data.Mappings;

[Mapper]
public static partial class SearchCampaignAggregateMapper
{
    public static SearchCampaignRecord ToRecordCampaign(this sc.SearchCampaign campaign)
    {
        return new SearchCampaignRecord(
            campaign.Id,
            campaign.Name,
            campaign.DiscoveryInstructions,
            campaign.GlobalValuationPrompt,
            campaign.MinimumTargetMargin);
    }

    public static SearchTargetRecord ToRecord(this sc.SearchTarget target)
    {
        return new SearchTargetRecord(
            target.Id,
            target.SearchCampaignId,
            target.FuzzyQuery,
            target.IsPartOrComponent,
            target.EstimatedResaleValue);
    }

    public static SearchSourceRecord ToSourceRecord(this sc.CampaignSourceAssignment assignment)
    {
        return new SearchSourceRecord(
            assignment.SourceConfigId,
            assignment.SourceConfig.SourceProviderId,
            assignment.SourceConfig.SourceProvider.Code,
            assignment.AssignmentInstructions);
    }

    public static SearchCampaignAggregateRecord ToAggregateRecord(this sc.SearchCampaign campaign)
    {
        return new SearchCampaignAggregateRecord(
            campaign.ToRecordCampaign(),
            campaign.IsActive,
            campaign.SourceAssignments.Select(assignment => assignment.ToSourceRecord()).ToList(),
            campaign.Targets.Select(target => target.ToRecord()).ToList());
    }
}
