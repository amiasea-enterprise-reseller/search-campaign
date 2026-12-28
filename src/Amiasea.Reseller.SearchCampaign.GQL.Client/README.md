# Amiasea.Reseller.SearchCampaign.GQL.Client

Generated GraphQL client for the Search Campaign capability, built with
StrawberryShake.

## Contents

- `Schemas/` — the GraphQL schema (`SearchCampaign.graphql`), synced from the
  running API host by the AppHost `SchemaGenWorkflow` (development-time tool;
  re-run it after changing Operation types).
- `Operations/` — StrawberryShake operation documents used by the Ui and tests.

## Conventions

- Generated namespace: `Amiasea.Reseller.SearchCampaign.GL.Client.GraphQL`
  (note: `GL`, despite the `GQL` folder/project name).
- Do not hand-edit generated code; change Operation types or operation documents
  and regenerate the schema.
- Enum values in the schema are uppercase (e.g. `CLASSIFIEDS`).

## Used by

`Amiasea.Reseller.SearchCampaign.Ui` and `Amiasea.Reseller.SearchCampaign.Api.Test`.
