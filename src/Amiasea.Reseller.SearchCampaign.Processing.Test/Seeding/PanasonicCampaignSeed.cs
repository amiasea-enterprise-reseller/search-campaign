using Amiasea.Reseller.SearchCampaign.Contract.Record;
using Amiasea.Reseller.SearchCampaign.Data.Entity;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test.Seeding;

public static class PanasonicCampaignSeed
{
    internal static Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign CreateActiveCampaign()
    {
        var sourceConfig = new Amiasea.Reseller.SearchCampaign.Data.Entity.SourceConfig
        {
            Name = "Craigslist",
            IsEnabled = true,
            SourceProvider = new Amiasea.Reseller.SearchCampaign.Data.Entity.SourceProvider
            {
                Code = "craigslist",
                Name = "Craigslist",
                Type = Amiasea.Reseller.SearchCampaign.Data.Entity.SourceProviderType.Classifieds,
                IsEnabled = true
            }
        };

        return new Amiasea.Reseller.SearchCampaign.Data.Entity.SearchCampaign
        {
            Name = "Panasonic Business Phone Systems - Lot Buys",
            IsActive = true,
            DiscoveryInstructions = """
                Prefer complete or near-complete Panasonic business telephone system lots
                (KX-T / KX-TG / KX-NS series). Multiple handsets + base preferred.
                Exclude single consumer handsets and pure scrap parts unless residual value is high.
                """,
            GlobalValuationPrompt = "Estimate resale value against current eBay sold comps for similar complete systems; apply lot discount for incomplete kits.",
            MinimumTargetMargin = 0.35m,
            Targets =
            {
                new Amiasea.Reseller.SearchCampaign.Data.Entity.SearchTarget
                {
                    FuzzyQuery = "Panasonic KX-TDA / KX-NS system lot",
                    IsPartOrComponent = false,
                    EstimatedResaleValue = 450m
                },
                new Amiasea.Reseller.SearchCampaign.Data.Entity.SearchTarget
                {
                    FuzzyQuery = "Panasonic cordless business phone multi-handset kit lot",
                    IsPartOrComponent = false,
                    EstimatedResaleValue = 280m
                }
            },
            SourceAssignments =
            {
                new Amiasea.Reseller.SearchCampaign.Data.Entity.CampaignSourceAssignment
                {
                    IsEnabled = true,
                    AssignmentInstructions = "Search Craigslist for complete Panasonic business phone systems.",
                    SourceConfig = sourceConfig
                }
            },
            Quotas =
            {
                new CampaignQuota
                {
                    Metric = CampaignQuotaMetric.SearchRequests,
                    Window = CampaignQuotaWindow.PerRun,
                    MaximumUnits = 2,
                    SourceConfig = sourceConfig
                },
                new CampaignQuota
                {
                    Metric = CampaignQuotaMetric.CandidateListings,
                    Window = CampaignQuotaWindow.PerRun,
                    MaximumUnits = 2,
                    SourceConfig = sourceConfig
                }
            }
        };
    }

    public static IReadOnlyList<DiscoveredListingRecord> MockAiSearchResults(SearchTargetRecord target) =>
    [
        target.FuzzyQuery.Contains("KX-TDA", StringComparison.OrdinalIgnoreCase)
            ? new DiscoveredListingRecord(
                "https://example.com/listings/panasonic-kx-lot-123",
                "Panasonic KX-TDA100 system + 12 handsets - LOT",
                "Complete office system, working when removed. Includes bases, handsets, power supplies.",
                175m,
                "USD",
                "cl-panasonic-lot-001",
                "OfficeLiquidator")
            : new DiscoveredListingRecord(
                "https://example.com/listings/panasonic-cordless-kit-456",
                "Panasonic business cordless phone multi-handset kit",
                "Four handsets, charging bases, and power supplies included.",
                95m,
                "USD",
                "cl-panasonic-lot-002",
                "OfficeLiquidator")
    ];
}
