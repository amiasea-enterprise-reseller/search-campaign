using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Amiasea.Reseller.SearchCampaign.Data;

public class SearchCampaignDbContextFactory
    : IDesignTimeDbContextFactory<SearchCampaignDbContext>
{
    public SearchCampaignDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SearchCampaignDbContext>()
            .UseSqlServer(options => {
                options.MigrationsAssembly(typeof(SearchCampaignDbContextFactory).Assembly.GetName().Name);

                options.MigrationsHistoryTable("__EFMigrationsHistory", "SearchCampaign");
            })
            .Options;

        return new SearchCampaignDbContext(options);
    }
}