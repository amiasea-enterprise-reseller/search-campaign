# Amiasea.Reseller.SearchCampaign.Data

Entity Framework Core data layer for the Search Campaign capability. Owns the
`Campaign` schema: entities, configurations, mappings, and the Wolverine message
handlers that persist them.

## Contents

- `Entity/` — domain entities (`SearchCampaign`, `SearchTarget`, `Listing`,
  `SourceProvider`, `SourceConfig`, `CampaignSourceAssignment`, `AnalysisInstruction`,
  `AnalysisRun`, `ListingValuation`, `ItemizedProduct`, quotas, and the `Event/`
  analysis-event hierarchy).
- `Configuration/` — EF Core entity configurations (one per entity).
- `Mappings/` — aggregate mappers between entities and contract records.
- `MessageHandler/` — Wolverine handlers for the Contract `DataMessage` types
  (queries, registration/modification payloads). These handlers contain the
  persistence logic; business workflows live in Processing/Operation.
- `SearchCampaignDbContext.cs` — the DbContext.
- `Extensions/AddSearchCampaignDataExtensions.cs` — `WolverineOptions.AddSearchCampaignData()`:
  includes the handler assembly and registers the DbContext using the
  `reseller` connection string.

## Conventions

- All tables live in the `Campaign` schema; the EF migrations history table is
  `Campaign.__EFMigrationsHistory`.
- Message handler names follow the Contract naming convention (see the Contract
  README): handler for `XxxQuery` reads, `XxxRegistrationInfoMessage` creates,
  `XxxModificationInfoMessage` updates.
- Events derived from `ListingAnalysisEvent` may occur out of order; do not
  assume a sequence when reading event history (itemization precedes valuation
  as input, but events can arrive in any order).

## Dependencies

References `Amiasea.Reseller.SearchCampaign.Contract`. Referenced by Operation,
Processing, Worker, Api, and the test projects.
