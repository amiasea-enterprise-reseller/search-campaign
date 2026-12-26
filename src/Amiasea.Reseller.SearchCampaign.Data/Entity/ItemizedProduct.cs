using Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

namespace Amiasea.Reseller.SearchCampaign.Data.Entity;

public class ItemizedProduct : Amiasea.Reseller.Common.Data.Entity.ItemizedProduct
{
  public new Listing Listing { get; set; } = null!;

  public string? PartNumber { get; set; }
  public string? Condition { get; set; }

  public int ListingItemizationEventId { get; set; }
  public required ListingItemizationEvent ListingItemizationEvent { get; set; }
}
