namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

using Amiasea.Reseller.SearchCampaign.Contract.Record;

public sealed record ActiveAnalysisInstructionQuery(
    AnalysisInstructionKind Kind,
    string? CorrelationId = null);
