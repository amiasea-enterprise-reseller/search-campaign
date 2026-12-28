using Amiasea.Reseller.Common.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

public class ListingItemizationEvent : ListingAnalysisEvent
{
  public ICollection<ItemizedProduct> ItemizedProducts = [];
}
