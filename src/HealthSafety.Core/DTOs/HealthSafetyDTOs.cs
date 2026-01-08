using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.DTOs;

// ==================== RISK ASSESSMENT DTOs ====================

public record RiskAssessmentListResponse(
    Guid Id,
    string Title,
    RiskAssessmentType Type,
    RiskAssessmentStatus Status,
    string AssessorName,
    DateTime AssessmentDate,
    DateTime? NextReviewDate,
    int HazardCount,
    int HighRiskCount
);

public record RiskAssessmentResponse(
    Guid Id,
    string Title,
    string? Description,
    RiskAssessmentType Type,
    RiskAssessmentStatus Status,
    Guid AssessorId,
    string AssessorName,
    Guid? ReviewerId,
    string? ReviewerName,
    Guid? DepartmentId,
    string? DepartmentName,
    string? Location,
    DateTime AssessmentDate,
    DateTime? ReviewDate,
    DateTime? NextReviewDate,
    int Version,
    string? ReferenceNumber,
    string? Notes,
    HealthSafetyVariant? ApplicableVariant,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IEnumerable<RiskAssessmentHazardResponse> Hazards,
    IEnumerable<RiskAssessmentControlResponse> Controls
);

public record RiskAssessmentHazardResponse(
    Guid Id,
    string HazardDescription,
    string? WhoAtRisk,
    int Likelihood,
    int Severity,
    int RiskRating,
    string? ExistingControls,
    int? ResidualLikelihood,
    int? ResidualSeverity,
    int? ResidualRiskRating
);

public record RiskAssessmentControlResponse(
    Guid Id,
    string ControlMeasure,
    ControlType Type,
    ControlStatus Status,
    Guid? OwnerId,
    string? OwnerName,
    DateTime? ImplementationDate,
    DateTime? DueDate,
    DateTime? CompletionDate,
    string? Notes
);

public record RiskAssessmentCreateRequest(
    string Title,
    string? Description,
    RiskAssessmentType Type,
    Guid? DepartmentId,
    string? Location,
    DateTime AssessmentDate,
    DateTime? NextReviewDate,
    string? Notes,
    IEnumerable<RiskAssessmentHazardCreateRequest> Hazards,
    IEnumerable<RiskAssessmentControlCreateRequest> Controls
);

public record RiskAssessmentHazardCreateRequest(
    string HazardDescription,
    string? WhoAtRisk,
    int Likelihood,
    int Severity,
    string? ExistingControls,
    int? ResidualLikelihood,
    int? ResidualSeverity
);

public record RiskAssessmentControlCreateRequest(
    Guid? HazardId,
    string ControlMeasure,
    ControlType Type,
    Guid? OwnerId,
    DateTime? DueDate,
    string? Notes
);

public record RiskAssessmentUpdateRequest(
    string Title,
    string? Description,
    RiskAssessmentType Type,
    Guid? DepartmentId,
    string? Location,
    DateTime AssessmentDate,
    DateTime? NextReviewDate,
    string? Notes
);

public record RiskAssessmentFilterRequest(
    RiskAssessmentStatus? Status,
    RiskAssessmentType? Type,
    Guid? DepartmentId,
    Guid? AssessorId,
    DateTime? AssessmentDateFrom,
    DateTime? AssessmentDateTo,
    DateTime? ReviewDueBefore,
    HealthSafetyVariant? Variant,
    int Page = 1,
    int PageSize = 20
);

// ==================== INCIDENT DTOs ====================

public record IncidentListResponse(
    Guid Id,
    string ReferenceNumber,
    DateTime IncidentDate,
    string Location,
    IncidentType Type,
    IncidentSeverity Severity,
    IncidentStatus Status,
    string? AffectedPersonName,
    bool IsRiddorReportable,
    DateTime ReportedDate
);

public record IncidentResponse(
    Guid Id,
    string ReferenceNumber,
    DateTime IncidentDate,
    TimeSpan IncidentTime,
    string Location,
    Guid? DepartmentId,
    string? DepartmentName,
    IncidentType Type,
    IncidentSeverity Severity,
    IncidentStatus Status,
    Guid? AffectedPersonId,
    string? AffectedPersonName,
    string? AffectedPersonType,
    Guid ReportedById,
    string ReportedByName,
    DateTime ReportedDate,
    string? WitnessNames,
    string Description,
    string? ImmediateAction,
    string? InjuryType,
    string? BodyPartAffected,
    string? TreatmentGiven,
    bool RequiredHospitalTreatment,
    int? DaysAbsence,
    bool IsRiddorReportable,
    RiddorCategory? RiddorCategory,
    DateTime? RiddorReportDate,
    string? RiddorReferenceNumber,
    string? RootCauses,
    string? CorrectiveActions,
    DateTime CreatedAt,
    IEnumerable<IncidentActionResponse> Actions
);

public record IncidentActionResponse(
    Guid Id,
    string ActionDescription,
    ActionPriority Priority,
    ActionStatus Status,
    Guid? AssignedToId,
    string? AssignedToName,
    DateTime? DueDate,
    DateTime? CompletedDate
);

public record IncidentCreateRequest(
    DateTime IncidentDate,
    TimeSpan IncidentTime,
    string Location,
    Guid? DepartmentId,
    IncidentType Type,
    IncidentSeverity Severity,
    Guid? AffectedPersonId,
    string? AffectedPersonName,
    string? AffectedPersonType,
    string? WitnessNames,
    string Description,
    string? ImmediateAction,
    string? InjuryType,
    string? BodyPartAffected,
    string? TreatmentGiven,
    bool RequiredHospitalTreatment,
    int? DaysAbsence
);

public record IncidentUpdateRequest(
    DateTime IncidentDate,
    TimeSpan IncidentTime,
    string Location,
    Guid? DepartmentId,
    IncidentType Type,
    IncidentSeverity Severity,
    IncidentStatus Status,
    string Description,
    string? ImmediateAction,
    string? RootCauses,
    string? CorrectiveActions
);

public record IncidentFilterRequest(
    IncidentType? Type,
    IncidentSeverity? Severity,
    IncidentStatus? Status,
    Guid? DepartmentId,
    DateTime? IncidentDateFrom,
    DateTime? IncidentDateTo,
    bool? IsRiddorReportable,
    int Page = 1,
    int PageSize = 20
);

// ==================== TRAINING DTOs ====================

public record TrainingTypeListResponse(
    Guid Id,
    string Name,
    string? Code,
    int? ValidityMonths,
    bool IsMandatory,
    bool IsActive
);

public record TrainingRecordListResponse(
    Guid Id,
    Guid UserId,
    string UserName,
    Guid TrainingTypeId,
    string TrainingTypeName,
    DateTime TrainingDate,
    DateTime? ExpiryDate,
    TrainingStatus Status,
    bool IsExpiringSoon
);

public record TrainingRecordResponse(
    Guid Id,
    Guid UserId,
    string UserName,
    Guid TrainingTypeId,
    string TrainingTypeName,
    DateTime TrainingDate,
    DateTime? ExpiryDate,
    TrainingStatus Status,
    string? Provider,
    string? TrainerName,
    string? Location,
    string? CertificateNumber,
    Guid? CertificateDocumentId,
    bool Passed,
    int? Score,
    decimal? Cost,
    string? Notes
);

public record TrainingRecordCreateRequest(
    Guid UserId,
    Guid TrainingTypeId,
    DateTime TrainingDate,
    DateTime? ExpiryDate,
    string? Provider,
    string? TrainerName,
    string? Location,
    string? CertificateNumber,
    Guid? CertificateDocumentId,
    bool Passed,
    int? Score,
    decimal? Cost,
    string? Notes
);

public record TrainingMatrixResponse(
    Guid UserId,
    string UserName,
    string? Department,
    IEnumerable<TrainingMatrixItemResponse> TrainingItems
);

public record TrainingMatrixItemResponse(
    Guid TrainingTypeId,
    string TrainingTypeName,
    bool IsRequired,
    bool IsCompleted,
    DateTime? CompletedDate,
    DateTime? ExpiryDate,
    bool IsExpired,
    bool IsExpiringSoon
);

// ==================== INSPECTION DTOs ====================

public record InspectionListResponse(
    Guid Id,
    string Title,
    InspectionType Type,
    DateTime ScheduledDate,
    DateTime? CompletedDate,
    InspectionStatus Status,
    string InspectorName,
    string? OverallRating,
    bool RequiresFollowUp
);

public record InspectionCreateRequest(
    string Title,
    InspectionType Type,
    DateTime ScheduledDate,
    string? Location,
    Guid? DepartmentId,
    Guid? TemplateId
);

// ==================== COMMON DTOs ====================

public record PagedResult<T>(
    T[] Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);

public record DashboardStatsResponse(
    int OpenIncidents,
    int OverdueActions,
    int UpcomingReviews,
    int TrainingExpiringSoon,
    int HighRiskAssessments,
    int RiddorIncidentsThisYear,
    decimal ComplianceScore
);
