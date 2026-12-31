# search-campaign

Active capability. OpenSpec id `search-campaign`. Workspace context: `workbench/AGENTS.md`. Architecture: `reseller/README.md` (Worker → Processing → Data, and the API + UI stack).

Discovers listings from configured sources, itemizes them, estimates resale value, and qualifies them against cost and margin. A qualified listing is recorded by invoking achievement-exchange, not by writing that capability's database.

## What this repo owns

Vertical slice under `src/` and `test/`: `contract`, `data` (schema `Campaign`), `migration`, `job`, `processing`, `worker`, `operation`, `api` (GraphQL schema `search-campaign`), `client`, `ui` (`/search-campaign`), and Api / Processing / Ui / Worker tests.

The worker hub loads `WolverineExtension`, which pulls processing, data, five Service Bus workers, and Quartz reconcile. Queue names and message types are listed in `reseller/README.md`.

`processing` may reference `AchievementExchange.Contract`. It must not reference `AchievementExchange.Data` in production. The processing test project does, only to host the ledger handler in integration tests.

## Assistant notes

- Inference fulfillers are the `OpenAi*Agent` types behind domain agent interfaces, called through LiteLLM. Swap the fulfiller in the processing DI registration; do not bury provider calls in handlers.
- `ReactionHandler<AchievementLoggedInfoMessage>` triggers `SearchCampaignJobKeys.Reconcile` when `SourceCapability` is `SearchCampaign`. The job only publishes a reconcile request.
- UI pages should expose real labels and roles. Playwright and the planned workflow actions locate controls that way.
- After GraphQL `Operation` edits, regenerate `client/Schemas/search-campaign.graphql` from `SchemaGenWorkflow`. Do not hand-edit StrawberryShake output.
- Seeding of campaigns and instructions is planned in `dev-seeding`, not in this DbContext (`HasData` / `UseSeeding` stay unused).
