using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Amiasea.Reseller.SearchCampaign.Ui.Test.Fixtures;

namespace Amiasea.Reseller.SearchCampaign.Ui.Test;

[Collection(SearchCampaignUiTestCollection.Name)]
public sealed class CampaignsPageTests : PageTest
{
    private readonly SearchCampaignUiTestFixture _fixture;

    public CampaignsPageTests(SearchCampaignUiTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateCampaign_ShowsValidationErrors_WhenRequiredFieldsMissing()
    {
        await Page.GotoAsync($"{_fixture.UiBaseUrl}/search-campaign");

        var createButton = Page.GetByRole(AriaRole.Button, new() { Name = "Create" });
        await Expect(createButton).ToBeVisibleAsync();

        await createButton.ClickAsync();

        await Expect(Page.GetByText("Name is required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Discovery instructions are required.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Global valuation prompt is required.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task CreateCampaign_AddsCampaignToList()
    {
        var campaignName = $"UiTest-{Guid.NewGuid():N}";

        try
        {
            await Page.GotoAsync($"{_fixture.UiBaseUrl}/search-campaign");

            await Page.GetByLabel("Name").FillAsync(campaignName);
            await Page.GetByLabel("Discovery Instructions").FillAsync("Find complete phone systems.");
            await Page.GetByLabel("Global Valuation Prompt").FillAsync("Value based on resale potential.");
            await Page.GetByLabel("Minimum Target Margin").FillAsync("0.25");

            await Page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();

            await Expect(Page.GetByText(campaignName)).ToBeVisibleAsync();
        }
        finally
        {
            await _fixture.ResetAsync();
        }
    }
}
