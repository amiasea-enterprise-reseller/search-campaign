using System.Reflection;
using Amiasea.Blazor.Contract.Ui;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Amiasea.Reseller.SearchCampaign.Ui;

public sealed class SearchCampaignUiModule : IUiModule
{
    public string DisplayName => "Search Campaign";
    public string BaseRoute => "/search-campaign";
    public string IconCss => "bi bi-search";
    public int Order => 1;
    public Assembly ComponentAssembly => typeof(SearchCampaignUiModule).Assembly;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var graphQlEndpoint = new Uri(
            configuration["Api:GraphQlEndpoint"]
            ?? throw new InvalidOperationException("Api:GraphQlEndpoint is not configured."));

        services
            .AddSearchCampaignClient()
            .ConfigureHttpClient(client => client.BaseAddress = graphQlEndpoint);
    }
}
