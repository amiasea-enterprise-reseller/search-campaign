using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.AzureServiceBus;
using Amiasea.Reseller.SearchCampaign.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.AI;
using Amiasea.Reseller.SearchCampaign.Processing;
using Amiasea.Reseller.SearchCampaign.Processing.Services;
using Amiasea.Reseller.SearchCampaign.Worker;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddAzureServiceBusClient("messaging");

builder.Services.AddSearchCampaignProcessing(builder.Configuration);

builder.Services.AddOptions<SearchCampaignSection>()
    .Bind(builder.Configuration.GetSection("SearchCampaign"))
    .ValidateOnStart();

builder.UseWolverine(opts => { });

builder.AddQuartz();
builder.AddQuartzHostedService();

builder.Services.AddDbContext<SearchCampaignDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("search-campaign-db")));

builder.Build().Run();
