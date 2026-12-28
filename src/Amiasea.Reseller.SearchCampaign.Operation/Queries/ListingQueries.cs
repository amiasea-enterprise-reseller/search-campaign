using HotChocolate.Types;
using Wolverine;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Operation.Queries;

[QueryType]
public static partial class ListingQueries
{
    public static Task<IReadOnlyList<ListingListItemRecord>> GetListingsAsync(
        int searchCampaignId,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<IReadOnlyList<ListingListItemRecord>>(
            new ListingDirectoryQuery(searchCampaignId),
            cancellationToken);
    }

    public static Task<ListingDetailRecord?> GetListingByIdAsync(
        int id,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<ListingDetailRecord?>(
            new ListingDetailsQuery(id),
            cancellationToken);
    }

    public static Task<IReadOnlyList<AnalysisInstructionRecord>> GetAnalysisInstructionsAsync(
        AnalysisInstructionKind? kind,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<IReadOnlyList<AnalysisInstructionRecord>>(
            new AnalysisInstructionDirectoryQuery(kind),
            cancellationToken);
    }
}
