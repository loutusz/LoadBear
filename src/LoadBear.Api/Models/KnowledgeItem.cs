using LoadBear.Api.Models.Enums;

namespace LoadBear.Api.Models;

public class KnowledgeItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string OwnerName { get; set; } = string.Empty;

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

    public int ImpactLevel { get; set; }
    public int DepartureRisk { get; set; }
    public BackupCoverage BackupCoverage { get; set; }

    // Server-computed by the risk scoring engine — never client-editable (PRD Section 9.2/9.7).
    public double RiskScore { get; set; }
    public RiskLevel RiskLevel { get; set; }

    public string? Notes { get; set; }

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
