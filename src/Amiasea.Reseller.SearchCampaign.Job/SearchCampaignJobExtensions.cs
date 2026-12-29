using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Amiasea.Reseller.SearchCampaign.Contract;
using Quartz;

namespace Amiasea.Reseller.SearchCampaign.Job;

public static class SearchCampaignJobExtensions
{
    /// <summary>
    /// Registers the capability's Quartz jobs with the schedulers hosted by
    /// the worker host. The host owns scheduler registration; jobs are
    /// attached to every scheduler in the container. Cron schedules come from
    /// the capability's child section of the Quartz configuration section
    /// (seeded from App Configuration by the AppHost); no values are
    /// hard-coded.
    /// </summary>
    public static IServiceCollection AddSearchCampaignJobs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.ConfigureAllQuartzSchedulers(q =>
        {
            q.AddJob<ReconcileSearchCampaignJob>(opts =>
                opts.WithIdentity(new JobKey(SearchCampaignJobKeys.Reconcile)));

            var cron = configuration["Quartz:SearchCampaign:ReconcileCron"];
            if (!string.IsNullOrWhiteSpace(cron))
            {
                q.AddTrigger(t => t
                    .ForJob(new JobKey(SearchCampaignJobKeys.Reconcile))
                    .WithCronSchedule(cron));
            }
        });

        return services;
    }
}
