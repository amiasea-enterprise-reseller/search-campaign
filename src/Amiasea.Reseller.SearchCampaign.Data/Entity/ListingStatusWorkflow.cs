using HotChocolate.Types.Composite;
using Amiasea.Reseller.Common.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class ListingStatusWorkflow : TrackedRecord
{
  public required int Id { get; set; }

  public required ListingStatus ListingStatus { get; set; }
  public required int AnalysisRunId { get; set; }
  public required AnalysisRun AnalysisRun { get; set; }
}