using HotChocolate.Types;
using Wolverine;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Operation.Queries;

[QueryType]
public static partial class SearchCampaignQueries
{
    public static Task<IReadOnlyList<SearchCampaignRecord>> GetSearchCampaignsAsync(
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<IReadOnlyList<SearchCampaignRecord>>(
            new SearchCampaignDirectoryQuery(),
            cancellationToken);
    }

    public static Task<SearchCampaignAggregateRecord?> GetSearchCampaignByIdAsync(
        int id,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<SearchCampaignAggregateRecord?>(
            new SearchCampaignDetailsQuery(id),
            cancellationToken);
    }

    public static Task<IReadOnlyList<SourceProviderRecord>> GetSourceProvidersAsync(
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<IReadOnlyList<SourceProviderRecord>>(
            new SourceProviderDirectoryQuery(),
            cancellationToken);
    }

    public static Task<IReadOnlyList<SourceConfigRecord>> GetSourceConfigsAsync(
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<IReadOnlyList<SourceConfigRecord>>(
            new SourceConfigDirectoryQuery(),
            cancellationToken);
    }
}
