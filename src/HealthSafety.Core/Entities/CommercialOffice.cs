using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// DSE (Display Screen Equipment) Assessment - Commercial/Office variant
/// </summary>
public class DseAssessment : BaseEntity
{
    public Guid UserId { get; set; }
    public string? WorkstationLocation { get; set; }
    public bool IsHomeWorker { get; set; }
    
    // Assessment details
    public DateTime AssessmentDate { get; set; }
    public Guid? AssessorId { get; set; }  // null if self-assessment
    public bool IsSelfAssessment { get; set; }
    
    // Display screen
    public bool? ScreenPositionCorrect { get; set; }
    public bool? ScreenBrightnessAdjustable { get; set; }
    public bool? NoGlareOrReflections { get; set; }
    public string? ScreenIssues { get; set; }
    
    // Keyboard and mouse
    public bool? KeyboardSeparateFromScreen { get; set; }
    public bool? KeyboardPositionCorrect { get; set; }
    public bool? MousePositionCorrect { get; set; }
    public bool? WristSupported { get; set; }
    public string? KeyboardMouseIssues { get; set; }
    
    // Desk
    public bool? DeskSpaceSufficient { get; set; }
    public bool? DeskHeightCorrect { get; set; }
    public bool? DeskClutterFree { get; set; }
    public string? DeskIssues { get; set; }
    
    // Chair
    public bool? ChairAdjustable { get; set; }
    public bool? ChairHeightCorrect { get; set; }
    public bool? BackrestSupportsLumbar { get; set; }
    public bool? FeetFlatOnFloor { get; set; }
    public bool? FootrestRequired { get; set; }
    public string? ChairIssues { get; set; }
    
    // Environment
    public bool? LightingAdequate { get; set; }
    public bool? NoiseAcceptable { get; set; }
    public bool? TemperatureComfortable { get; set; }
    public bool? VentilationAdequate { get; set; }
    public string? EnvironmentIssues { get; set; }
    
    // Work patterns
    public bool? RegularBreaksTaken { get; set; }
    public bool? TaskVariety { get; set; }
    public string? WorkPatternIssues { get; set; }
    
    // Individual factors
    public bool? EyesightAdequate { get; set; }
    public bool? EyeTestRequired { get; set; }
    public DateTime? LastEyeTestDate { get; set; }
    public bool? ExperiencingDiscomfort { get; set; }
    public string? DiscomfortDetails { get; set; }
    
    // Overall assessment
    public bool Satisfactory { get; set; }
    public string? ActionsRequired { get; set; }
    public string? EquipmentRequested { get; set; }
    
    // Review
    public DateTime? NextReviewDate { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Navigation
    public ICollection<DseAction> Actions { get; set; } = new List<DseAction>();
}

/// <summary>
/// Action arising from DSE assessment
/// </summary>
public class DseAction : BaseEntity
{
    public Guid DseAssessmentId { get; set; }
    public string ActionDescription { get; set; } = string.Empty;
    public ActionPriority Priority { get; set; }
    public ActionStatus Status { get; set; }
    
    public Guid? AssignedToId { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    
    public string? Notes { get; set; }
    
    // Navigation
    public DseAssessment DseAssessment { get; set; } = null!;
}

/// <summary>
/// Workplace comfort complaint/issue
/// </summary>
public class WorkplaceComfortIssue : BaseEntity
{
    public DateTime ReportedDate { get; set; }
    public Guid ReportedById { get; set; }
    
    public string Location { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    
    // Issue type
    public string IssueType { get; set; } = string.Empty;  // Temperature, Lighting, Noise, Ventilation, etc.
    public string Description { get; set; } = string.Empty;
    
    // Temperature specific
    public decimal? ReportedTemperature { get; set; }
    public string? TemperatureType { get; set; }  // Too Hot, Too Cold
    
    // Impact
    public int AffectedPeopleCount { get; set; }
    public string? ImpactDescription { get; set; }
    
    // Investigation
    public Guid? InvestigatedById { get; set; }
    public DateTime? InvestigationDate { get; set; }
    public string? Findings { get; set; }
    
    // Resolution
    public bool IsResolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public string? ActionTaken { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
}

/// <summary>
/// Lone worker register
/// </summary>
public class LoneWorker : BaseEntity
{
    public Guid UserId { get; set; }
    public string JobRole { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    
    // Risk assessment
    public Guid? RiskAssessmentId { get; set; }
    public DateTime? RiskAssessmentDate { get; set; }
    public DateTime? RiskAssessmentReviewDate { get; set; }
    
    // Contact details
    public string EmergencyContact { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    
    // Check-in procedures
    public string CheckInProcedure { get; set; } = string.Empty;
    public int CheckInFrequencyMinutes { get; set; }
    
    // Equipment
    public bool MobilePhoneProvided { get; set; }
    public string? MobilePhoneNumber { get; set; }
    public bool PersonalAlarmProvided { get; set; }
    public bool GPSTrackingEnabled { get; set; }
    
    // Training
    public DateTime? TrainingDate { get; set; }
    public DateTime? TrainingExpiryDate { get; set; }
    
    // Status
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    
    // Navigation
    public ICollection<LoneWorkerCheckIn> CheckIns { get; set; } = new List<LoneWorkerCheckIn>();
}

/// <summary>
/// Lone worker check-in record
/// </summary>
public class LoneWorkerCheckIn : BaseEntity
{
    public Guid LoneWorkerId { get; set; }
    public DateTime CheckInDateTime { get; set; }
    public string? Location { get; set; }
    
    // GPS coordinates
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    
    // Status
    public bool SafetyConfirmed { get; set; }
    public string? Status { get; set; }
    
    // Escalation
    public bool EscalationRequired { get; set; }
    public string? EscalationReason { get; set; }
    public DateTime? EscalationTime { get; set; }
    public Guid? EscalatedToId { get; set; }
    
    // Resolution
    public bool Resolved { get; set; }
    public DateTime? ResolvedDateTime { get; set; }
    public string? ResolutionNotes { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Navigation
    public LoneWorker LoneWorker { get; set; } = null!;
}
