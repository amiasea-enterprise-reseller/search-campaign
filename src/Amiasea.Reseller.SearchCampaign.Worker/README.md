# Amiasea.Reseller.SearchCampaign.Worker

Worker host integration for the Search Campaign capability. Runs inside the
shared worker-hub image (`amiasea/netcore-host-worker`) and consumes processing
messages from Azure Service Bus queues.

## Contents

- `Properties/AssemblyInfo.cs` — Wolverine module registration for the extension.
- `WolverineExtensions.cs` — `WolverineExtension`: configures Azure Service Bus
  transport, publishes processing messages to their queues (`sourcing`,
  `listing-qualification`, `listing-itemization`, `listing-valuation`,
  `candidate-listings`), registers the hosted workers, telemetry
  (`search-campaign-worker`), and processing services.
- `SourcingWorker.cs`, `CandidateListingsWorker.cs`, `QualifyListingWorker.cs`,
  `ItemizeListingWorker.cs`, `ValuateListingWorker.cs` — hosted services that
  read messages from their Service Bus queues and dispatch them through
  Wolverine.
- `ServiceBusMessageSerializer.cs` — Serializes/deserializes contract messages
  for Service Bus transport.
- `Program.cs` — host bootstrap: service defaults, Service Bus client, processing
  services, Wolverine, DbContext.

## Queues

| Queue | Message |
| --- | --- |
| `sourcing` | `CampaignSourcingRequestMessage` |
| `listing-qualification` | `ListingQualificationRequestMessage` |
| `listing-itemization` | `ListingItemizationRequestMessage` |
| `listing-valuation` | `ListingValuationRequestMessage` |
| `candidate-listings` | `CandidateAnalysisRequestMessage` |

## Tests

`Amiasea.Reseller.SearchCampaign.Worker.Test` runs end-to-end workflow tests
against the AppHost, including this worker hub.
