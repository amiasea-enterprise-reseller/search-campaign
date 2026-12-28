# Amiasea.Reseller.SearchCampaign.Ui

Blazor UI contribution for the Search Campaign capability. A Razor class library
that plugs into the shared Blazor host UI image (`amiasea/blazor-host-ui`) through
the `IUiModule` contract — it supplies routes, navigation, and pages; the shell
layout stays in the host.

## Contents

- `SearchCampaignUiModule.cs` — `IUiModule` implementation: base route
  `/search-campaign`, nav icon/order, and GraphQL client registration against
  `Api:GraphQlEndpoint`.
- `Pages/` — campaigns, campaign detail/configuration, listings, listing detail,
  sources, instructions.
- `SearchCampaignLayout.razor` — capability sub-navigation (aria-labelled).
- `SearchCampaignPageBase.cs` — base class for API-backed pages: deferred data
  loading after the interactive circuit starts, with non-catastrophic polling
  fallback when the API is unreachable.
- `Components/` — `PageHeading`, `LoadingSpinner` (role="status").
- `Models/InputModels.cs` — input models with DataAnnotations validation.

## Conventions

- Semantic HTML and ARIA: headings for structure, labelled form controls
  (`for`/`id`), aria-labels on navigation, `role="status"` on loading indicators.
  Playwright tests locate elements by role/label — prefer these over test ids.
- Pages inherit `SearchCampaignPageBase`; data loads are deferred and retried,
  never thrown as catastrophic errors.
- References `Amiasea.Reseller.SearchCampaign.GQL.Client` for API access.

## Tests

`Amiasea.Reseller.SearchCampaign.Ui.Test` (Playwright) covers navigation and
components end-to-end against the AppHost workflow.
