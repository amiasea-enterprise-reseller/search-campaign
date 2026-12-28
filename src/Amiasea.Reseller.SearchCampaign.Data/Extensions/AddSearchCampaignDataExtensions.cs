using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Data;

public static class AddSearchCampaignDataExtensions
{
    public static WolverineOptions AddSearchCampaignData(this WolverineOptions options)
    {
        options.Discovery.IncludeAssembly(typeof(SearchCampaignDbContext).Assembly);

        options.Services.AddDbContext<SearchCampaignDbContext>((sp, opts) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            opts.UseSqlServer(config.GetConnectionString("reseller"));
        });

        return options;
    }
}
