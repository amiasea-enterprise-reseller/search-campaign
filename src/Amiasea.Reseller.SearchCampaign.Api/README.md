# Amiasea.Reseller.SearchCampaign.Api

API host integration for the Search Campaign capability. Contains no endpoints
of its own — it configures the shared API host image (`amiasea/aspnetcore-host-api`)
with the capability's GraphQL server, messaging, telemetry, and health checks.

## Contents

- `Properties/AssemblyInfo.cs` — `[assembly: WolverineModule<SearchCampaignWolverineExtension>]`;
  required so the host discovers the extension. Without it the host will not
  register the capability.
- `Extensions/SearchCampaignWolverineExtension.cs` — wires Operations, Data,
  messaging, telemetry (`search-campaign-api`), health checks, and the
  HotChocolate GraphQL server (`search-campaign`).
- `HealthChecks/SearchCampaignDependencyHealthCheck.cs` — checks SQL
  connectivity and Service Bus accessibility with retry; exposed at `/health`.

## Configuration

Key settings come from the host image's configuration:

- `ConnectionStrings:reseller` — SQL database.
- `ConnectionStrings:messaging` — Azure Service Bus (enables transport).
- `Api:GraphQlEndpoint` — consumed by the Ui module, not the API itself.
- Telemetry: `Telemetry__Level` (`Off`/`Basic`/`Detailed`) and OTLP/Azure
  Monitor exporter variables.

## Tests

`Amiasea.Reseller.SearchCampaign.Api.Test` covers the GraphQL feature set
end-to-end against the AppHost workflow.
