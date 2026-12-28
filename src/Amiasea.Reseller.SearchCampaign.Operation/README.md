# Amiasea.Reseller.SearchCampaign.Operation

GraphQL operations (HotChocolate) and messaging wiring for the Search Campaign
capability. This is the API-facing surface: queries and mutations that the UI
and API tests consume.

## Contents

- `Queries/` — `SearchCampaignQueries` (campaign details/directory) and
  `ListingQueries` (listing directory/details).
- `Mutations/` — `SearchCampaignMutations` (create campaign, start sourcing run)
  and `ConfigurationMutations` (sources, configs, assignments, instructions,
  campaign settings, targets).
- `Extensions/OperationSearchCampaignServiceCollectionExtensions.cs` —
  `WolverineOptions.AddSearchCampaignOperations()`: includes Data handlers so
  operations resolve through the Wolverine message bus.
- `Extensions/SearchCampaignMessagingExtensions.cs` —
  `AddSearchCampaignMessaging(configuration)`: when a `messaging` connection
  string is present, configures Azure Service Bus transport and routes
  processing messages to their queues; otherwise the host runs data-only with
  in-process handler invocation.

## Conventions

- Operations invoke Data handlers via Wolverine `IMessageBus`; they do not
  contain persistence logic.
- GraphQL schema is generated from these operation types by the AppHost
  SchemaGenWorkflow and synced to `Amiasea.Reseller.SearchCampaign.GQL.Client`.

## Dependencies

References `Amiasea.Reseller.SearchCampaign.Data` and `.Contract`. Loaded by the
Api project through its Wolverine extension.
