# Amiasea.Reseller.SearchCampaign.Contract

Shared contracts for the Search Campaign capability: messages, records, and AI
contracts used by the Processing, Operation, Data, and Worker projects.

## Contents

- `DataMessage/` — messages handled in-process by the Data project's Wolverine
  handlers (queries, registration/modification payloads, quota records).
- `ProcessingMessage/` — messages that flow across the Azure Service Bus between
  the API/Data side and the Worker hubs (sourcing, itemization, valuation,
  qualification, candidate analysis).
- `Record/` — shared data transfer records used across project boundaries.
- `AI/` — agent contracts (`IListingDiscoveryAgent`, `IListingItemizationAgent`,
  `IListingValuationAgent`, `IListingQualificationAgent`) with their request/result
  payloads. Implemented by the Processing project.

## Conventions

All message and contract types follow the naming convention below. When adding
new messages, follow it; the convention was applied solution-wide in a deliberate
rename pass.

---

## Message naming convention

Message type names describe the **purpose** of the payload, not the imperative
command that triggers it. Avoid command nomenclature such as `Get`, `Fetch`,
`Create`, `Update`, `Delete`, `Response`, or `Request`-as-verb naming. The name
should answer "what is this payload for?" rather than "what action does this
perform?".

### Guidelines

- **Name by purpose.** Prefer nouns that describe the information or intent of
  the payload (for example `CandidateRegistrationInfoMessage`,
  `SearchCampaignDetailsRequest`, `QuotaUsageRecordMessage`).
- **Reads are queries.** Read-only requests use a `Query` suffix
  (`SourceProviderDirectoryQuery`, `SearchCampaignDetailsQuery`).
- **Actions are requests.** Commands that ask another component to do something
  use a `Request` suffix (`SourcingRunRequestMessage`,
  `CandidateEvaluationRequestMessage`).
- **Notifications carry information.** Messages that announce something that
  happened use noun-based names (`ListingItemizedMessage`,
  `ListingValuedMessage`).
- **Avoid verb prefixes.** `Get*`, `Create*`, `Update*`, `Fetch*`, and `*Response`
  names are discouraged; prefer the purpose-styled equivalent.
- **Domain first.** If a concept is not yet defined in the domain model (for
  example, what a *candidate* is), define the concept before finalizing message
  names around it.

### Examples

| Discouraged (imperative) | Purpose-styled | Intent |
| --- | --- | --- |
| `GetSearchCampaignMessage` | `SearchCampaignDetailsQuery` | Request campaign aggregate details |
| `GetSearchCampaignsQuery` | `SearchCampaignDirectoryQuery` | List campaigns |
| `GetSourceProvidersQuery` | `SourceProviderDirectoryQuery` | List available sources |
| `CreateCandidateMessage` | `CandidateRegistrationInfoMessage` | Candidate registered for evaluation |
| `CreateSearchCampaignMessage` | `SearchCampaignRegistrationInfoMessage` | Campaign registration payload |
| `CandidateListingMessage` | `CandidateAnalysisRequestMessage` | Kick off the analysis pipeline |
| `ConsumeQuotaMessage` | `QuotaUsageRecordMessage` | Record quota consumption |
| `StartSearchCampaignMessage` | `CampaignSourcingRequestMessage` | Worker-facing request to source a campaign |
| `StartSourcingRunMessage` | `SourcingRunRequestMessage` | API-facing request to start a sourcing run |
| `ItemizeListingMessage` | `ListingItemizationRequestMessage` | Request listing itemization |
| `DiscoverListingsResponse` | `DiscoverListingsResult` | AI discovery output |

The convention has been applied across the solution; prefer it for all new
messages.
