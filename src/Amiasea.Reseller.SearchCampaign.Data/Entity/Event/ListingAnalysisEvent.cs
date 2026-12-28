namespace Amiasea.Reseller.SearchCampaign.Data.Entity.Event;

public abstract class ListingAnalysisEvent
{
    public int Id { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    public string? EvidenceJson { get; set; }
    public int? AnalysisInstructionId { get; set; }
    public AnalysisInstruction? AnalysisInstruction { get; set; }
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
    public required int AnalysisRunId { get; set; }
    public required AnalysisRun AnalysisRun { get; set; }
}
