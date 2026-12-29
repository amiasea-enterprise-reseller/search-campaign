# Search Campaign — Discussion Notepad

> Free-form working notes for feature comprehension and open questions.
> This file is **not** the formal spec and is not validated by tooling.
>
> Rules:
> - Do not restate decisions already recorded in the formal spec
>   (workspace-root `openspec/specs/search-campaign/spec.md`).
> - When a discussion point is settled, promote it into the formal spec
>   (or an OpenSpec change proposal) and remove it from this notepad.
> - Technical conventions and project references live in each project's
>   README, not here.

## Purpose

Help a reseller discover business listings from configured sources, analyze and
value them with LLM assistance, and qualify them against campaign criteria —
with visibility into every step.

## User stories

1. **As a reseller, I want to configure a search campaign** (name, discovery
   instructions, global valuation prompt, minimum target margin, active flag)
   **so that sourcing runs follow my criteria.**
2. **I want to define campaign targets** (fuzzy query, part/component flag,
   estimated resale value) **and assign source providers and configs to the
   campaign** so discovery knows what and where to search.
3. **I want to manage source providers and their configurations** so I can add
   or disable sources without code changes.
4. **I want to manage analysis instructions** (name, kind, model, prompt
   template) **and choose which instruction is active** for each analysis kind.
5. **I want to start a sourcing run** so discovered listings are registered
   (with duplicate detection against known identities).
6. **I want to see each listing's analysis** — itemized products, valuation,
   qualification status, and the evidence behind each — so I can trust the
   outcome.
7. **I want quotas to bound LLM usage** per campaign so costs stay controlled.

## Current feature inventory

- Campaign management: create/edit/list campaigns; settings, targets, source
  assignments.
- Source management: providers and configs (endpoint, configuration JSON,
  enabled flag).
- Analysis instructions: create/list; active instruction resolution by kind.
- Sourcing: start run → discovery agent → discovered listings (identity dedup).
- Processing pipeline: itemization → valuation → qualification, with listing
  status workflows, analysis runs, events, and quota consumption.
- Surfaces: GraphQL API (Operation), Blazor UI pages for all of the above,
  worker hubs consuming Service Bus queues.
- Tests: Processing (integration), Api (GraphQL E2E), Worker (workflow E2E),
  Ui (Playwright E2E) — all against the AppHost workflow.

## Open questions to discuss

- **Qualification control:** qualification is LLM-driven; how much rule
  influence do we want without falling back to deterministic code rules?
- **Instruction lifecycle:** active flag for new agent instantiations, history
  of previous instructions, delete or reactivate — capability-local now, but
  what belongs in shared schemas when capability domains overlap at handoff
  edges?
- **Event ordering:** analysis events may occur out of logical sequence;
  itemization is input to valuation, but events can arrive in any order.
- **Domain language:** what exactly is a "candidate" in this domain? Message
  names depend on it.
- **Next feature work:** what should SearchCampaign flesh out next — deeper UI,
  more source types, scheduling, reporting?
