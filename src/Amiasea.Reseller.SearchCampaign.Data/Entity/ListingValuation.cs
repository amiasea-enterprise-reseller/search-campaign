using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class ListingValuation
{
  public int Id { get; set; }
  public required double Value { get; set; }
  public required string Justification { get; set; }
}
