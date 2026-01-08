using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// Incident or accident report
/// </summary>
public class Incident : BaseEntity
{
    // Reference
    public string ReferenceNumber { get; set; } = string.Empty;  // Auto-generated
    
    // When and where
    public DateTime IncidentDate { get; set; }
    public TimeSpan IncidentTime { get; set; }
    public string Location { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    
    // Classification
    public IncidentType Type { get; set; }
    public IncidentSeverity Severity { get; set; }
    public IncidentStatus Status { get; set; }
    
    // People involved
    public Guid? AffectedPersonId { get; set; }  // User ID if employee
    public string? AffectedPersonName { get; set; }  // If non-employee (contractor, visitor)
    public string? AffectedPersonType { get; set; }  // Employee, Contractor, Visitor, Member of Public
    public Guid ReportedById { get; set; }  // User who reported the incident
    public DateTime ReportedDate { get; set; }
    public string? WitnessNames { get; set; }
    public string? WitnessStatements { get; set; }
    
    // Incident details
    public string Description { get; set; } = string.Empty;
    public string? ImmediateAction { get; set; }
    public string? EquipmentInvolved { get; set; }
    public string? SubstanceInvolved { get; set; }
    
    // Injury details
    public string? InjuryType { get; set; }
    public string? BodyPartAffected { get; set; }
    public string? BodyMapData { get; set; }  // JSON for body map visualization
    public string? TreatmentGiven { get; set; }
    public string? TreatmentBy { get; set; }
    public bool RequiredHospitalTreatment { get; set; }
    public int? DaysAbsence { get; set; }
    
    // RIDDOR
    public bool IsRiddorReportable { get; set; }
    public RiddorCategory? RiddorCategory { get; set; }
    public DateTime? RiddorReportDate { get; set; }
    public string? RiddorReferenceNumber { get; set; }
    public DateTime? RiddorReportDeadline { get; set; }
    public string? RiddorReportedBy { get; set; }
    
    // Investigation
    public Guid? InvestigatorId { get; set; }
    public DateTime? InvestigationStartDate { get; set; }
    public DateTime? InvestigationCompleteDate { get; set; }
    public string? ImmediateCauses { get; set; }
    public string? RootCauses { get; set; }
    public string? ContributingFactors { get; set; }
    public string? CorrectiveActions { get; set; }
    public string? PreventiveMeasures { get; set; }
    
    // Closure
    public DateTime? ClosedDate { get; set; }
    public Guid? ClosedById { get; set; }
    public string? ClosureNotes { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    public bool NotifyHSE { get; set; }
    public bool NotifyInsurer { get; set; }
    
    // Navigation properties
    public ICollection<IncidentAction> Actions { get; set; } = new List<IncidentAction>();
}

/// <summary>
/// Action arising from an incident
/// </summary>
public class IncidentAction : BaseEntity
{
    public Guid IncidentId { get; set; }
    public string ActionDescription { get; set; } = string.Empty;
    public ActionPriority Priority { get; set; }
    public ActionStatus Status { get; set; }
    
    public Guid? AssignedToId { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    
    public string? Notes { get; set; }
    
    // Navigation
    public Incident Incident { get; set; } = null!;
}
