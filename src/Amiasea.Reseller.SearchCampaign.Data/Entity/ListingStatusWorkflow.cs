using HotChocolate.Types.Composite;
using Amiasea.Reseller.Common.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class ListingStatusWorkflow : TrackedRecord
{
  public required int Id { get; set; }

  public int ListingId { get; set; }
  public Listing Listing { get; set; } = null!;

  public required ListingStatus ListingStatus { get; set; }
  public int? AnalysisRunId { get; set; }
  public AnalysisRun? AnalysisRun { get; set; }
}
