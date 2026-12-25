using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;
using HotChocolate.Types.Composite;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class AnalysisRun
{
  public required int Id { get; set; }
  public required int ListingItemizationEventId { get; set; }
  public required ListingItemizationEvent ListingItemizationEvent { get; set; }
  public required int ListingValuationEventId { get; set; }
  public required ListingValuationEvent ListingValuationEvent { get; set; }
}