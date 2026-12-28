using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Amiasea.Reseller.SearchCampaign.Ui.Test.Fixtures;

namespace Amiasea.Reseller.SearchCampaign.Ui.Test;

[Collection(SearchCampaignUiTestCollection.Name)]
public sealed class NavigationTests : PageTest
{
    private readonly SearchCampaignUiTestFixture _fixture;

    public NavigationTests(SearchCampaignUiTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CampaignsPage_RendersHeading()
    {
        await Page.GotoAsync($"{_fixture.UiBaseUrl}/search-campaign");

        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Search Campaigns" }))
            .ToBeVisibleAsync();
    }

    [Fact]
    public async Task SubNav_NavigatesBetweenCapabilityPages()
    {
        await Page.GotoAsync($"{_fixture.UiBaseUrl}/search-campaign");

        var nav = Page.GetByRole(AriaRole.Navigation, new() { Name = "Search campaign" });
        await Expect(nav).ToBeVisibleAsync();

        await nav.GetByRole(AriaRole.Link, new() { Name = "Listings" }).ClickAsync();
        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Discovered Listings" }))
            .ToBeVisibleAsync();

        await nav.GetByRole(AriaRole.Link, new() { Name = "Sources" }).ClickAsync();
        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Source Providers" }))
            .ToBeVisibleAsync();

        await nav.GetByRole(AriaRole.Link, new() { Name = "Instructions" }).ClickAsync();
        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Analysis Instructions" }))
            .ToBeVisibleAsync();

        await nav.GetByRole(AriaRole.Link, new() { Name = "Campaigns" }).ClickAsync();
        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Search Campaigns" }))
            .ToBeVisibleAsync();
    }
}
