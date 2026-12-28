# Amiasea.Reseller.SearchCampaign.Data.Migration

EF Core migrations assembly for `SearchCampaignDbContext`.

## Purpose

Holds the migrations (`Migrations/`) and the design-time factory
(`SearchCampaignDbContextFactory`) used by `dotnet ef` tooling. The factory
points migrations at the `Campaign` schema history table.

## How migrations run

Migrations are applied by the `migrations-data` resource in the AppHost
(`aspire-capability-architect`), which builds and runs this project inside a
container with the capability source bind-mounted. The Aspire DataWorkflow uses
a non-persistent SQL store locally, so migrations are freshly applied each run.

## Workflow

1. Change an entity/configuration in `Amiasea.Reseller.SearchCampaign.Data`.
2. Add a migration: `dotnet ef migrations add <Name> --project .Migration --context SearchCampaignDbContext`.
3. The AppHost applies it on next workflow start.
