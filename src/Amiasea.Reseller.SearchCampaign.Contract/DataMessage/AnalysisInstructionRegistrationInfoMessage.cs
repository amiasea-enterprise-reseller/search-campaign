using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

/// <summary>
/// Creates a new version of an analysis instruction for the given kind and
/// deactivates the previously active instruction of that kind.
/// </summary>
public sealed record AnalysisInstructionRegistrationInfoMessage(
    string Name,
    string PromptTemplate,
    string ModelName,
    AnalysisInstructionKind Kind);
