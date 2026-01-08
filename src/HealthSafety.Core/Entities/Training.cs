using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// Training type/course definition
/// </summary>
public class TrainingType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Code { get; set; }
    
    // Validity
    public int? ValidityMonths { get; set; }  // null = no expiry
    public bool RequiresCertificate { get; set; }
    
    // Requirements
    public bool IsMandatory { get; set; }
    public string? RequiredForRoles { get; set; }  // JSON array of role names/IDs
    public string? RequiredForDepartments { get; set; }  // JSON array of department IDs
    
    // Variant-specific
    public HealthSafetyVariant? ApplicableVariant { get; set; }
    
    // Provider info
    public string? TypicalProvider { get; set; }
    public decimal? TypicalCost { get; set; }
    public int? TypicalDurationHours { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public ICollection<TrainingRecord> TrainingRecords { get; set; } = new List<TrainingRecord>();
}

/// <summary>
/// Individual training record
/// </summary>
public class TrainingRecord : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid TrainingTypeId { get; set; }
    
    // Training details
    public DateTime TrainingDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public TrainingStatus Status { get; set; }
    
    // Provider
    public string? Provider { get; set; }
    public string? TrainerName { get; set; }
    public string? Location { get; set; }
    
    // Certification
    public string? CertificateNumber { get; set; }
    public Guid? CertificateDocumentId { get; set; }  // Link to Documents module
    
    // Pass/completion
    public bool Passed { get; set; }
    public int? Score { get; set; }
    public string? Grade { get; set; }
    
    // Cost
    public decimal? Cost { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Reminders
    public DateTime? ReminderSentDate { get; set; }
    
    // Navigation
    public TrainingType TrainingType { get; set; } = null!;
}

/// <summary>
/// First aider register
/// </summary>
public class FirstAider : BaseEntity
{
    public Guid UserId { get; set; }
    public string QualificationType { get; set; } = string.Empty;  // FAW, EFAW, etc.
    
    public DateTime QualificationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? CertificateNumber { get; set; }
    public Guid? CertificateDocumentId { get; set; }
    
    // Availability
    public bool IsActive { get; set; } = true;
    public string? PrimaryLocation { get; set; }
    public string? WorkingHours { get; set; }
    
    // Contact
    public string? ContactNumber { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
}

/// <summary>
/// First aid kit location and contents
/// </summary>
public class FirstAidKit : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? LocationDetails { get; set; }
    
    // Kit details
    public string? KitType { get; set; }  // Standard, Travel, Vehicle, etc.
    public DateTime? PurchaseDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    // Inspection
    public int InspectionFrequencyDays { get; set; } = 30;
    public DateTime? LastInspectionDate { get; set; }
    public DateTime? NextInspectionDue { get; set; }
    public Guid? ResponsiblePersonId { get; set; }
    
    // Status
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    
    // Navigation
    public ICollection<FirstAidKitInspection> Inspections { get; set; } = new List<FirstAidKitInspection>();
}

/// <summary>
/// First aid kit inspection record
/// </summary>
public class FirstAidKitInspection : BaseEntity
{
    public Guid FirstAidKitId { get; set; }
    public Guid InspectorId { get; set; }
    public DateTime InspectionDate { get; set; }
    
    public bool AllItemsPresent { get; set; }
    public bool NoExpiredItems { get; set; }
    public bool KitInGoodCondition { get; set; }
    
    public string? MissingItems { get; set; }
    public string? ExpiredItems { get; set; }
    public string? IssuesFound { get; set; }
    public string? ActionTaken { get; set; }
    
    public bool Satisfactory { get; set; }
    
    // Navigation
    public FirstAidKit FirstAidKit { get; set; } = null!;
}

/// <summary>
/// First aid incident log
/// </summary>
public class FirstAidIncident : BaseEntity
{
    // When and where
    public DateTime IncidentDate { get; set; }
    public TimeSpan IncidentTime { get; set; }
    public string Location { get; set; } = string.Empty;
    
    // Patient
    public Guid? PatientUserId { get; set; }  // If employee
    public string? PatientName { get; set; }  // If non-employee
    public string? PatientType { get; set; }  // Employee, Contractor, Visitor
    
    // Incident details
    public string InjuryIllnessDescription { get; set; } = string.Empty;
    public string TreatmentGiven { get; set; } = string.Empty;
    
    // First aider
    public Guid FirstAiderId { get; set; }
    
    // Outcome
    public bool ReturnedToWork { get; set; }
    public bool SentHome { get; set; }
    public bool CalledAmbulance { get; set; }
    public bool ReferredToHospital { get; set; }
    
    // Follow-up
    public bool FollowUpRequired { get; set; }
    public string? FollowUpNotes { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
}
