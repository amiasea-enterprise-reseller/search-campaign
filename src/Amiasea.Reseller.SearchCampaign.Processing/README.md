# Amiasea.Reseller.SearchCampaign.Processing

Business logic and AI agent implementations for the Search Campaign capability.
Runs inside both the Worker hubs and (in-process) wherever processing services
are hosted.

## Contents

- `Services/` —
  - `SearchCampaignService` — orchestrates campaign sourcing: discovery,
    candidate registration, quota usage, downstream processing messages.
  - `ListingQualificationService` — qualification workflow across the
    itemization/valuation/qualification pipeline.
  - `AnalysisInstructionProvider` — resolves the active analysis instruction
    prompt template for a given kind.
  - `OpenAiListingDiscoveryAgent`, `OpenAiListingItemizationAgent`,
    `OpenAiListingValuationAgent`, `OpenAiListingQualificationAgent` —
    implementations of the Contract `AI/` agent interfaces over the configured
    LLM clients.
  - `ListingDiscoveryTypes.cs` — discovery result types.
- `MessageHandler/` — Wolverine handlers for Contract `ProcessingMessage` types
  (sourcing runs, itemization, valuation, qualification, candidate analysis).
- `SearchCampaignProcessingExtension.cs` — Wolverine assembly discovery.
- `SearchCampaignProcessingServiceCollectionExtensions.cs` —
  `AddSearchCampaignProcessing(configuration)`: registers LLM clients, agents,
  and services.

## Conventions

- Agents are LLM-driven but instructed through `AnalysisInstruction` records;
  instruction selection goes through `AnalysisInstructionProvider`.
- Processing messages follow the Contract naming convention (`*RequestMessage`
  for actions, noun-based notifications like `ListingItemizedMessage`).
- Business workflows belong here or in Operation — not in the Data project.

## Dependencies

References `Amiasea.Reseller.SearchCampaign.Data`, `.Contract`, and
`Amiasea.Reseller.Common.Provider.AI`.
