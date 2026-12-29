using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Job;
using Quartz;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Worker.Test;

public sealed class ReconcileSearchCampaignJobTests
{
    [Fact]
    public async Task Scheduler_Picks_Up_Reconcile_Job_Naturally()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Quartz:SearchCampaign:ReconcileCron"] = "0/1 * * * * ?"
            })
            .Build();

        var published = new List<ReconcileSearchCampaignRequestMessage>();
        var bus = new Mock<IMessageBus>();
        bus.Setup(b => b.PublishAsync(
                It.IsAny<ReconcileSearchCampaignRequestMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((ReconcileSearchCampaignRequestMessage message, DeliveryOptions _) =>
            {
                lock (published)
                {
                    published.Add(message);
                }
                return new ValueTask();
            });

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(bus.Object);
        services.AddQuartz();
        services.AddSearchCampaignJobs(configuration);

        await using var provider = services.BuildServiceProvider();
        var scheduler = provider.GetRequiredService<IScheduler>();
        await scheduler.Start();

        try
        {
            // The cron fires every second; the scheduler picks the job up naturally.
            await Task.Delay(TimeSpan.FromSeconds(3));

            lock (published)
            {
                Assert.NotEmpty(published);
            }
        }
        finally
        {
            await scheduler.Shutdown();
        }
    }
}
