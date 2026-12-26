using Riok.Mapperly.Abstractions;
using sc = Amiasea.Reseller.SearchCampaign.Data.Entity;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Processing.Mappings;

[Mapper]
public partial class ContractEntityMapper
{
    public partial SearchCampaignRecord ToRecord(sc.SearchCampaign entity);

    public partial SearchTargetRecord ToRecord(sc.SearchTarget entity);

    public partial SourceConfigRecord ToRecord(sc.SourceConfig entity);

    public partial SourceProviderRecord ToRecord(sc.SourceProvider entity);

    public partial CampaignSourceAssignmentRecord ToRecord(sc.CampaignSourceAssignment entity);

    public partial CampaignQuotaRecord ToRecord(sc.CampaignQuota entity);

    public partial CampaignQuotaUsageRecord ToRecord(sc.CampaignQuotaUsage entity);

    public partial ListingRecord ToRecord(sc.Listing entity);

    public partial ItemizedProductRecord ToRecord(sc.ItemizedProduct entity);

    public partial ListingValuationRecord ToRecord(sc.ListingValuation entity);

    public partial AnalysisInstructionRecord ToRecord(sc.AnalysisInstruction entity);

    public partial AnalysisRunRecord ToRecord(sc.AnalysisRun entity);

    public partial ListingStatusWorkflowRecord ToRecord(sc.ListingStatusWorkflow entity);
}
