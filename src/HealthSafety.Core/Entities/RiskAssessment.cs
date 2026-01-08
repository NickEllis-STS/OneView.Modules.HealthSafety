using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// Risk assessment entity
/// </summary>
public class RiskAssessment : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RiskAssessmentType Type { get; set; }
    public RiskAssessmentStatus Status { get; set; }
    
    // Ownership
    public Guid AssessorId { get; set; }  // User who created/completed assessment
    public Guid? ReviewerId { get; set; }  // User who reviewed/approved
    public Guid? DepartmentId { get; set; }  // Department this applies to
    public string? Location { get; set; }
    
    // Dates
    public DateTime AssessmentDate { get; set; }
    public DateTime? ReviewDate { get; set; }
    public DateTime? NextReviewDate { get; set; }
    
    // Versioning
    public int Version { get; set; } = 1;
    public Guid? PreviousVersionId { get; set; }
    
    // Additional info
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    
    // Variant-specific flag (null = applies to both)
    public HealthSafetyVariant? ApplicableVariant { get; set; }
    
    // Navigation properties
    public ICollection<RiskAssessmentHazard> Hazards { get; set; } = new List<RiskAssessmentHazard>();
    public ICollection<RiskAssessmentControl> Controls { get; set; } = new List<RiskAssessmentControl>();
}

/// <summary>
/// Identified hazard within a risk assessment
/// </summary>
public class RiskAssessmentHazard : BaseEntity
{
    public Guid RiskAssessmentId { get; set; }
    public string HazardDescription { get; set; } = string.Empty;
    public string? WhoAtRisk { get; set; }
    
    // Risk rating (5x5 matrix)
    public int Likelihood { get; set; }  // 1-5
    public int Severity { get; set; }    // 1-5
    public int RiskRating => Likelihood * Severity;  // 1-25
    
    // Existing controls
    public string? ExistingControls { get; set; }
    
    // Residual risk after controls
    public int? ResidualLikelihood { get; set; }
    public int? ResidualSeverity { get; set; }
    public int? ResidualRiskRating => ResidualLikelihood.HasValue && ResidualSeverity.HasValue 
        ? ResidualLikelihood * ResidualSeverity 
        : null;
    
    // Navigation
    public RiskAssessment RiskAssessment { get; set; } = null!;
}

/// <summary>
/// Control measure for a risk assessment
/// </summary>
public class RiskAssessmentControl : BaseEntity
{
    public Guid RiskAssessmentId { get; set; }
    public Guid? HazardId { get; set; }  // Link to specific hazard
    
    public string ControlMeasure { get; set; } = string.Empty;
    public ControlType Type { get; set; }  // Hierarchy of controls
    public ControlStatus Status { get; set; }
    
    // Responsibility
    public Guid? OwnerId { get; set; }  // Person responsible for implementation
    
    // Dates
    public DateTime? ImplementationDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    
    // Verification
    public string? VerificationMethod { get; set; }
    public DateTime? VerificationDate { get; set; }
    public Guid? VerifiedById { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Navigation
    public RiskAssessment RiskAssessment { get; set; } = null!;
}
