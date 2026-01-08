using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// Inspection or audit
/// </summary>
public class Inspection : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public InspectionType Type { get; set; }
    public string? ReferenceNumber { get; set; }
    
    // Scheduling
    public DateTime ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public InspectionStatus Status { get; set; }
    
    // Location
    public string? Location { get; set; }
    public Guid? DepartmentId { get; set; }
    
    // Inspector
    public Guid InspectorId { get; set; }
    
    // Results
    public int? OverallScore { get; set; }
    public int? MaxScore { get; set; }
    public string? OverallRating { get; set; }  // Satisfactory, Needs Improvement, Unsatisfactory
    public string? Notes { get; set; }
    public string? Recommendations { get; set; }
    
    // Follow-up
    public bool RequiresFollowUp { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public bool FollowUpComplete { get; set; }
    
    // Template reference
    public Guid? TemplateId { get; set; }
    
    // Variant-specific
    public HealthSafetyVariant? ApplicableVariant { get; set; }
    
    // Navigation
    public ICollection<InspectionChecklistItem> ChecklistItems { get; set; } = new List<InspectionChecklistItem>();
    public ICollection<InspectionFinding> Findings { get; set; } = new List<InspectionFinding>();
}

/// <summary>
/// Checklist item within an inspection
/// </summary>
public class InspectionChecklistItem : BaseEntity
{
    public Guid InspectionId { get; set; }
    public int ItemOrder { get; set; }
    
    public string Category { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    
    // Response
    public bool? IsCompliant { get; set; }  // null = not applicable
    public string? Response { get; set; }
    public int? Score { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    public string? PhotoUrls { get; set; }  // JSON array of photo URLs
    
    // Navigation
    public Inspection Inspection { get; set; } = null!;
}

/// <summary>
/// Finding or issue identified during inspection
/// </summary>
public class InspectionFinding : BaseEntity
{
    public Guid InspectionId { get; set; }
    
    public string FindingDescription { get; set; } = string.Empty;
    public string? Location { get; set; }
    public IncidentSeverity Severity { get; set; }
    
    // Action required
    public string? RecommendedAction { get; set; }
    public Guid? AssignedToId { get; set; }
    public DateTime? ActionDueDate { get; set; }
    
    // Resolution
    public bool IsResolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public string? ResolutionNotes { get; set; }
    
    // Additional info
    public string? PhotoUrls { get; set; }  // JSON array of photo URLs
    
    // Navigation
    public Inspection Inspection { get; set; } = null!;
}

/// <summary>
/// Inspection template for reusable checklists
/// </summary>
public class InspectionTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public InspectionType Type { get; set; }
    
    public bool IsActive { get; set; } = true;
    public HealthSafetyVariant? ApplicableVariant { get; set; }
    
    // Frequency
    public int? FrequencyDays { get; set; }
    
    // Template items (JSON)
    public string ChecklistItemsJson { get; set; } = string.Empty;
    
    // Additional info
    public string? Notes { get; set; }
}

/// <summary>
/// Emergency procedure documentation
/// </summary>
public class EmergencyProcedure : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string EmergencyType { get; set; } = string.Empty;  // Fire, Flood, Chemical Spill, etc.
    public string ProcedureSteps { get; set; } = string.Empty;  // Markdown or HTML
    
    // Contacts
    public string? EmergencyContacts { get; set; }  // JSON
    public string? AssemblyPoints { get; set; }  // JSON
    
    // Documents
    public string? AttachedDocumentIds { get; set; }  // JSON array of document IDs
    
    // Review
    public DateTime? LastReviewDate { get; set; }
    public DateTime? NextReviewDate { get; set; }
    public Guid? ReviewedById { get; set; }
    
    // Applicability
    public Guid? DepartmentId { get; set; }
    public string? LocationApplicable { get; set; }
    
    // Status
    public bool IsActive { get; set; } = true;
    public HealthSafetyVariant? ApplicableVariant { get; set; }
}

/// <summary>
/// Fire drill record
/// </summary>
public class FireDrill : BaseEntity
{
    public DateTime DrillDate { get; set; }
    public TimeSpan DrillTime { get; set; }
    public string? Location { get; set; }
    
    // Timing
    public int EvacuationTimeSeconds { get; set; }
    public int TargetTimeSeconds { get; set; } = 180;  // 3 minutes typical
    
    // Participation
    public int EmployeesPresent { get; set; }
    public int EmployeesEvacuated { get; set; }
    public string? AbsentEmployees { get; set; }
    
    // Observations
    public string? AlarmAudible { get; set; }
    public bool ExitsAccessible { get; set; }
    public bool AssemblyPointReached { get; set; }
    public string? IssuesIdentified { get; set; }
    public string? ActionsRequired { get; set; }
    
    // Conducted by
    public Guid ConductedById { get; set; }
    
    // Overall result
    public bool Satisfactory { get; set; }
    public string? Notes { get; set; }
}
