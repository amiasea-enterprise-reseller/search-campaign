using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class ListingValuation
{
  public int Id { get; set; }
  public int ListingValuationEventId { get; set; }
  public required ListingValuationEvent ListingValuationEvent { get; set; }
  public required double Value { get; set; }
  public required string Justification { get; set; }
}