using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// HACCP Critical Control Point
/// </summary>
public class HaccpCriticalControlPoint : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ProcessStep { get; set; } = string.Empty;
    public int StepNumber { get; set; }
    
    // Hazard identification
    public HazardType HazardType { get; set; }
    public string HazardDescription { get; set; } = string.Empty;
    
    // Critical limits
    public string CriticalLimit { get; set; } = string.Empty;
    public decimal? MinTemperature { get; set; }
    public decimal? MaxTemperature { get; set; }
    public decimal? MinPh { get; set; }
    public decimal? MaxPh { get; set; }
    public int? MinTime { get; set; }
    public int? MaxTime { get; set; }
    
    // Monitoring
    public string MonitoringProcedure { get; set; } = string.Empty;
    public int MonitoringFrequencyMinutes { get; set; }
    public string? MonitoringMethod { get; set; }
    public Guid? ResponsiblePersonId { get; set; }
    
    // Corrective action
    public string CorrectiveAction { get; set; } = string.Empty;
    
    // Verification
    public string VerificationProcedure { get; set; } = string.Empty;
    public int? VerificationFrequencyDays { get; set; }
    
    // Record keeping
    public string RecordKeepingProcedure { get; set; } = string.Empty;
    
    // Status
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    
    // Navigation
    public ICollection<CcpMonitoringRecord> MonitoringRecords { get; set; } = new List<CcpMonitoringRecord>();
}

/// <summary>
/// CCP monitoring record
/// </summary>
public class CcpMonitoringRecord : BaseEntity
{
    public Guid CcpId { get; set; }
    public DateTime RecordedAt { get; set; }
    public Guid RecordedById { get; set; }
    
    // Measurements
    public decimal? Temperature { get; set; }
    public decimal? Ph { get; set; }
    public int? TimeDuration { get; set; }
    public string? OtherMeasurement { get; set; }
    
    // Compliance
    public bool WithinCriticalLimits { get; set; }
    public bool IsDeviation { get; set; }
    
    // Deviation handling
    public string? DeviationDescription { get; set; }
    public string? CorrectiveActionTaken { get; set; }
    public Guid? CorrectiveActionById { get; set; }
    public DateTime? CorrectiveActionDate { get; set; }
    
    // Product disposition
    public string? ProductDisposition { get; set; }  // Released, Quarantined, Destroyed
    public string? BatchNumbers { get; set; }
    
    // Verification
    public bool Verified { get; set; }
    public Guid? VerifiedById { get; set; }
    public DateTime? VerifiedDate { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Navigation
    public HaccpCriticalControlPoint Ccp { get; set; } = null!;
}

/// <summary>
/// Temperature monitoring log
/// </summary>
public class TemperatureLog : BaseEntity
{
    public string EquipmentName { get; set; } = string.Empty;
    public TemperaturePointType PointType { get; set; }
    public string Location { get; set; } = string.Empty;
    
    // Reading
    public DateTime RecordedAt { get; set; }
    public decimal Temperature { get; set; }
    public string Unit { get; set; } = "°C";
    
    // Limits
    public decimal? MinLimit { get; set; }
    public decimal? MaxLimit { get; set; }
    public bool IsOutOfRange { get; set; }
    
    // Recorded by
    public Guid RecordedById { get; set; }
    
    // CCP link
    public Guid? CcpId { get; set; }
    
    // Corrective action
    public string? CorrectiveAction { get; set; }
    public Guid? ActionTakenById { get; set; }
    public DateTime? ActionTakenDate { get; set; }
    
    // Product disposition
    public string? ProductDisposition { get; set; }
    public string? BatchNumbers { get; set; }
    
    // Calibration
    public bool ProbeCalibrated { get; set; }
    public DateTime? LastCalibrationDate { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
}

/// <summary>
/// Allergen management
/// </summary>
public class AllergenMatrix : BaseEntity
{
    public string ProductName { get; set; } = string.Empty;
    public string? ProductCode { get; set; }
    
    // Allergens present
    public AllergenType Allergens { get; set; }  // Flags enum
    
    // May contain
    public AllergenType MayContainAllergens { get; set; }
    
    // Cross-contamination risk
    public AllergenType CrossContaminationRisk { get; set; }
    
    // Declaration
    public string AllergenDeclaration { get; set; } = string.Empty;
    
    // Controls
    public string? CrossContaminationControls { get; set; }
    public string? CleaningProcedures { get; set; }
    
    // Ingredients
    public string IngredientsWithAllergens { get; set; } = string.Empty;
    
    // Review
    public DateTime LastReviewDate { get; set; }
    public DateTime? NextReviewDate { get; set; }
    public Guid ReviewedById { get; set; }
    
    // Status
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

/// <summary>
/// Allergen incident
/// </summary>
public class AllergenIncident : BaseEntity
{
    public DateTime IncidentDate { get; set; }
    public string? ReferenceNumber { get; set; }
    
    // Incident details
    public string IncidentDescription { get; set; } = string.Empty;
    public AllergenType AllergenInvolved { get; set; }
    public string? ProductInvolved { get; set; }
    public string? BatchNumber { get; set; }
    
    // Customer
    public string? CustomerName { get; set; }
    public string? CustomerContact { get; set; }
    
    // Impact
    public bool CustomerInjured { get; set; }
    public string? InjuryDetails { get; set; }
    public bool MedicalTreatmentRequired { get; set; }
    
    // Investigation
    public string? RootCause { get; set; }
    public string? CorrectiveActions { get; set; }
    public string? PreventiveMeasures { get; set; }
    
    // Reporting
    public bool ReportedToAuthority { get; set; }
    public string? AuthorityReference { get; set; }
    public bool ProductRecall { get; set; }
    
    // Resolution
    public bool Resolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
    
    // Additional info
    public Guid ReportedById { get; set; }
    public Guid? InvestigatorId { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Pest control management
/// </summary>
public class PestControlVisit : BaseEntity
{
    public DateTime VisitDate { get; set; }
    public string? ReferenceNumber { get; set; }
    
    // Contractor
    public string ContractorName { get; set; } = string.Empty;
    public string? TechnicianName { get; set; }
    public string? ContractorContact { get; set; }
    
    // Visit details
    public string VisitType { get; set; } = string.Empty;  // Routine, Callout, Emergency
    public string AreasInspected { get; set; } = string.Empty;
    
    // Findings
    public bool ActivityDetected { get; set; }
    public string? PestType { get; set; }
    public string? LocationOfActivity { get; set; }
    public string? SeverityLevel { get; set; }
    
    // Actions taken
    public string ActionsTaken { get; set; } = string.Empty;
    public string? BaitStationsChecked { get; set; }
    public string? TrapsChecked { get; set; }
    public string? BaitConsumed { get; set; }
    
    // Recommendations
    public string? Recommendations { get; set; }
    public bool FollowUpRequired { get; set; }
    public DateTime? NextVisitDate { get; set; }
    
    // Documentation
    public Guid? ReportDocumentId { get; set; }
    
    // Cost
    public decimal? Cost { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
}

/// <summary>
/// Pest sighting log
/// </summary>
public class PestSighting : BaseEntity
{
    public DateTime SightingDate { get; set; }
    public TimeSpan SightingTime { get; set; }
    public string Location { get; set; } = string.Empty;
    
    public string PestType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Evidence
    public string? EvidenceType { get; set; }  // Live pest, droppings, damage, etc.
    public string? PhotoUrls { get; set; }  // JSON array
    
    // Action
    public string? ImmediateAction { get; set; }
    public bool ContractorNotified { get; set; }
    public DateTime? ContractorNotifiedDate { get; set; }
    
    // Resolution
    public bool Resolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public string? ResolutionNotes { get; set; }
    
    // Reported by
    public Guid ReportedById { get; set; }
}

/// <summary>
/// Contractor management
/// </summary>
public class Contractor : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    
    // Business details
    public string? Address { get; set; }
    public string? CompanyRegistrationNumber { get; set; }
    
    // Competency
    public string? TradeSkills { get; set; }  // JSON array
    public string? Accreditations { get; set; }  // JSON array
    public bool CompetencyVerified { get; set; }
    public DateTime? CompetencyVerifiedDate { get; set; }
    
    // Insurance
    public bool HasPublicLiability { get; set; }
    public decimal? PublicLiabilityCover { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public Guid? InsuranceCertificateDocumentId { get; set; }
    
    public bool HasEmployersLiability { get; set; }
    public DateTime? EmployersLiabilityExpiryDate { get; set; }
    
    // Risk assessment
    public Guid? RiskAssessmentDocumentId { get; set; }
    public DateTime? RiskAssessmentDate { get; set; }
    
    // Method statements
    public string? MethodStatementDocumentIds { get; set; }  // JSON array
    
    // Status
    public bool IsApproved { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    
    // Navigation
    public ICollection<ContractorVisit> Visits { get; set; } = new List<ContractorVisit>();
}

/// <summary>
/// Contractor visit/work record
/// </summary>
public class ContractorVisit : BaseEntity
{
    public Guid ContractorId { get; set; }
    public DateTime VisitDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    
    // Purpose
    public string WorkDescription { get; set; } = string.Empty;
    public string? Location { get; set; }
    
    // Permit to work
    public bool PermitRequired { get; set; }
    public Guid? PermitDocumentId { get; set; }
    public Guid? PermitIssuedById { get; set; }
    
    // Induction
    public bool InductionCompleted { get; set; }
    public Guid? InductionCompletedById { get; set; }
    public DateTime? InductionDate { get; set; }
    
    // Personnel
    public string ContractorPersonnel { get; set; } = string.Empty;  // Names of people on site
    
    // Site rules
    public bool SiteRulesAcknowledged { get; set; }
    
    // Supervision
    public Guid? SiteContactId { get; set; }
    
    // Completion
    public bool WorkCompleted { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string? CompletionNotes { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Navigation
    public Contractor Contractor { get; set; } = null!;
}
