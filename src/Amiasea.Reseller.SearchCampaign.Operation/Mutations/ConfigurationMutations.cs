using HotChocolate.Types;
using Wolverine;
using Amiasea.Reseller.SearchCampaign.Contract.Message.Data;
using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Operation.Mutations;

[MutationType]
public static partial class ConfigurationMutations
{
    public static Task<SourceProviderRecord> CreateSourceProviderAsync(
        string code,
        string name,
        SourceProviderTypeRecord type,
        string? websiteUrl,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return bus.InvokeAsync<SourceProviderRecord>(
            new SourceProviderRegistrationInfoMessage(code, name, type, websiteUrl),
            cancellationToken);
    }

    public static Task<SourceConfigRecord> CreateSourceConfigAsync(
        int sourceProviderId,
        string name,
        string? endpoint,
        string? configurationJson,
        bool isEnabled,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return bus.InvokeAsync<SourceConfigRecord>(
            new SourceConfigRegistrationInfoMessage(
                sourceProviderId,
                name,
                endpoint,
                configurationJson,
                isEnabled),
            cancellationToken);
    }

    public static Task<SearchSourceRecord> AssignSourceToCampaignAsync(
        int searchCampaignId,
        int sourceConfigId,
        string? assignmentInstructions,
        bool isEnabled,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return bus.InvokeAsync<SearchSourceRecord>(
            new SourceAssignmentRegistrationInfoMessage(
                searchCampaignId,
                sourceConfigId,
                assignmentInstructions,
                isEnabled),
            cancellationToken);
    }

    public static Task<AnalysisInstructionRecord> CreateAnalysisInstructionAsync(
        string name,
        string promptTemplate,
        string modelName,
        AnalysisInstructionKind kind,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(promptTemplate);

        return bus.InvokeAsync<AnalysisInstructionRecord>(
            new AnalysisInstructionRegistrationInfoMessage(name, promptTemplate, modelName, kind),
            cancellationToken);
    }
}
