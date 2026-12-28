using Amiasea.Reseller.SearchCampaign.Contract.Record;

namespace Amiasea.Reseller.SearchCampaign.Contract.Message.Data;

public sealed record AnalysisInstructionDirectoryQuery(AnalysisInstructionKind? Kind = null);
