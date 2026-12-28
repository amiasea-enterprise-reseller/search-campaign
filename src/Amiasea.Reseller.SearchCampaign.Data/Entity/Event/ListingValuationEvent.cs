using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

public class ListingValuationEvent : ListingAnalysisEvent
{
  public required int ListingValuationId { get; set; }
  public required ListingValuation ListingValuation { get; set; }
}
