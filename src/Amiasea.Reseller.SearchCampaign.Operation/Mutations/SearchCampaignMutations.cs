using HotChocolate.Types;
using Microsoft.Extensions.Configuration;
using Wolverine;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Processing;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Operation.Mutations;

[MutationType]
public static partial class SearchCampaignMutations
{
    public static Task<SearchCampaignRecord> CreateSearchCampaignAsync(
        string name,
        string discoveryInstructions,
        string globalValuationPrompt,
        decimal? minimumTargetMargin,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return bus.InvokeAsync<SearchCampaignRecord>(
            new SearchCampaignRegistrationInfoMessage(
                name,
                discoveryInstructions,
                globalValuationPrompt,
                minimumTargetMargin),
            cancellationToken);
    }

    public static Task<SearchCampaignRecord?> UpdateSearchCampaignAsync(
        int id,
        string? name,
        string? discoveryInstructions,
        string? globalValuationPrompt,
        decimal? minimumTargetMargin,
        bool? isActive,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<SearchCampaignRecord?>(
            new SearchCampaignModificationInfoMessage(
                id,
                name,
                discoveryInstructions,
                globalValuationPrompt,
                minimumTargetMargin,
                isActive),
            cancellationToken);
    }

    public static Task<SearchTargetRecord> AddSearchTargetAsync(
        int searchCampaignId,
        string fuzzyQuery,
        bool isPartOrComponent,
        decimal? estimatedResaleValue,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fuzzyQuery);

        return bus.InvokeAsync<SearchTargetRecord>(
            new SearchTargetRegistrationInfoMessage(
                searchCampaignId,
                fuzzyQuery,
                isPartOrComponent,
                estimatedResaleValue),
            cancellationToken);
    }

    public static async Task<bool> StartSourcingRunAsync(
        int searchCampaignId,
        IMessageBus bus,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(configuration.GetConnectionString("messaging")))
        {
            throw new InvalidOperationException(
                "Messaging is not configured. Set ConnectionStrings:messaging to start a sourcing run.");
        }

        await bus.PublishAsync(
            new CampaignSourcingRequestMessage(searchCampaignId));

        return true;
    }
}
