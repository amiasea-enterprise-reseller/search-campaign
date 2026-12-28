using Microsoft.Extensions.Configuration;
using Wolverine;
using Wolverine.AzureServiceBus;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;

namespace Microsoft.Extensions.DependencyInjection;

public static class SearchCampaignMessagingExtensions
{
    /// <summary>
    /// Configures Azure Service Bus transport for processing messages when a
    /// "messaging" connection string is present. Without it, the host runs in
    /// data-only mode and operations invoke Data handlers in-process.
    /// </summary>
    public static WolverineOptions AddSearchCampaignMessaging(
        this WolverineOptions options,
        IConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration.GetConnectionString("messaging")))
        {
            return options;
        }

        options.UseAzureServiceBusUsingNamedConnection("messaging")
            .SystemQueuesAreEnabled(false);

        options.PublishMessage<CampaignSourcingRequestMessage>()
            .ToAzureServiceBusQueue("sourcing");

        return options;
    }
}
