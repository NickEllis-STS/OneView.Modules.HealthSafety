using OneView.Modules.HealthSafety.Core.DTOs;
using OneView.Modules.HealthSafety.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Interfaces;

/// <summary>
/// Risk assessment service
/// </summary>
public interface IRiskAssessmentService
{
    Task<PagedResult<RiskAssessmentListResponse>> GetRiskAssessmentsAsync(RiskAssessmentFilterRequest filter, CancellationToken cancellationToken = default);
    Task<RiskAssessmentResponse> GetRiskAssessmentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RiskAssessmentResponse> CreateRiskAssessmentAsync(RiskAssessmentCreateRequest request, Guid assessorId, CancellationToken cancellationToken = default);
    Task<RiskAssessmentResponse> UpdateRiskAssessmentAsync(Guid id, RiskAssessmentUpdateRequest request, CancellationToken cancellationToken = default);
    Task DeleteRiskAssessmentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RiskAssessmentResponse> ApproveRiskAssessmentAsync(Guid id, Guid reviewerId, CancellationToken cancellationToken = default);
    Task<RiskAssessmentResponse> CreateNewVersionAsync(Guid id, Guid assessorId, CancellationToken cancellationToken = default);
    Task<IEnumerable<RiskAssessmentListResponse>> GetReviewsDueAsync(DateTime beforeDate, CancellationToken cancellationToken = default);
}

/// <summary>
/// Incident service
/// </summary>
public interface IIncidentService
{
    Task<PagedResult<IncidentListResponse>> GetIncidentsAsync(IncidentFilterRequest filter, CancellationToken cancellationToken = default);
    Task<IncidentResponse> GetIncidentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IncidentResponse> CreateIncidentAsync(IncidentCreateRequest request, Guid reportedById, CancellationToken cancellationToken = default);
    Task<IncidentResponse> UpdateIncidentAsync(Guid id, IncidentUpdateRequest request, CancellationToken cancellationToken = default);
    Task DeleteIncidentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IncidentResponse> AssessRiddorReportabilityAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IncidentResponse> SubmitRiddorReportAsync(Guid id, string referenceNumber, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateRiddorReportPdfAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<IncidentListResponse>> GetRiddorIncidentsAsync(int year, CancellationToken cancellationToken = default);
}

/// <summary>
/// Training service
/// </summary>
public interface ITrainingService
{
    // Training types
    Task<IEnumerable<TrainingTypeListResponse>> GetTrainingTypesAsync(HealthSafetyVariant? variant = null, CancellationToken cancellationToken = default);
    
    // Training records
    Task<PagedResult<TrainingRecordListResponse>> GetTrainingRecordsAsync(Guid? userId = null, Guid? trainingTypeId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<TrainingRecordResponse> GetTrainingRecordByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TrainingRecordResponse> CreateTrainingRecordAsync(TrainingRecordCreateRequest request, CancellationToken cancellationToken = default);
    Task DeleteTrainingRecordAsync(Guid id, CancellationToken cancellationToken = default);
    
    // Training matrix
    Task<IEnumerable<TrainingMatrixResponse>> GetTrainingMatrixAsync(Guid? departmentId = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<TrainingRecordListResponse>> GetExpiringTrainingAsync(int withinDays, CancellationToken cancellationToken = default);
    Task<decimal> GetTrainingComplianceRateAsync(Guid? departmentId = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// Inspection service
/// </summary>
public interface IInspectionService
{
    Task<PagedResult<InspectionListResponse>> GetInspectionsAsync(InspectionType? type = null, InspectionStatus? status = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Inspection> GetInspectionByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Inspection> CreateInspectionAsync(InspectionCreateRequest request, Guid inspectorId, CancellationToken cancellationToken = default);
    Task<Inspection> CompleteInspectionAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteInspectionAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// First aid service
/// </summary>
public interface IFirstAidService
{
    Task<IEnumerable<FirstAider>> GetActiveFirstAidersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<FirstAidKit>> GetFirstAidKitsAsync(CancellationToken cancellationToken = default);
    Task<FirstAidKit> CreateFirstAidKitAsync(FirstAidKit kit, CancellationToken cancellationToken = default);
    Task<FirstAidIncident> LogFirstAidIncidentAsync(FirstAidIncident incident, CancellationToken cancellationToken = default);
}

/// <summary>
/// Dashboard and reporting service
/// </summary>
public interface IDashboardService
{
    Task<DashboardStatsResponse> GetDashboardStatsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<object>> GetRecentActivityAsync(int count = 10, CancellationToken cancellationToken = default);
    Task<IEnumerable<object>> GetOverdueActionsAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// COSHH service (Farming & Food Production variant)
/// </summary>
public interface ICoshhService
{
    Task<IEnumerable<HazardousSubstance>> GetHazardousSubstancesAsync(CancellationToken cancellationToken = default);
    Task<HazardousSubstance> GetSubstanceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<HazardousSubstance> CreateSubstanceAsync(HazardousSubstance substance, CancellationToken cancellationToken = default);
    Task<HazardousSubstance> UpdateSubstanceAsync(Guid id, HazardousSubstance substance, CancellationToken cancellationToken = default);
    Task<CoshhAssessment> CreateAssessmentAsync(CoshhAssessment assessment, Guid assessorId, CancellationToken cancellationToken = default);
    Task<IEnumerable<CoshhAssessment>> GetAssessmentsAsync(Guid? substanceId = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// Equipment service (Farming & Food Production variant - PUWER/LOLER)
/// </summary>
public interface IEquipmentService
{
    Task<IEnumerable<Equipment>> GetEquipmentAsync(EquipmentType? type = null, CancellationToken cancellationToken = default);
    Task<Equipment> GetEquipmentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Equipment> CreateEquipmentAsync(Equipment equipment, CancellationToken cancellationToken = default);
    Task<Equipment> UpdateEquipmentAsync(Guid id, Equipment equipment, CancellationToken cancellationToken = default);
    Task<EquipmentInspection> RecordInspectionAsync(EquipmentInspection inspection, CancellationToken cancellationToken = default);
    Task<IEnumerable<Equipment>> GetInspectionsDueAsync(DateTime beforeDate, CancellationToken cancellationToken = default);
}

/// <summary>
/// HACCP service (Farming & Food Production variant)
/// </summary>
public interface IHaccpService
{
    Task<IEnumerable<HaccpCriticalControlPoint>> GetCriticalControlPointsAsync(CancellationToken cancellationToken = default);
    Task<HaccpCriticalControlPoint> GetCcpByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<HaccpCriticalControlPoint> CreateCcpAsync(HaccpCriticalControlPoint ccp, CancellationToken cancellationToken = default);
    Task<CcpMonitoringRecord> RecordMonitoringAsync(CcpMonitoringRecord record, Guid recordedById, CancellationToken cancellationToken = default);
    Task<IEnumerable<CcpMonitoringRecord>> GetMonitoringRecordsAsync(Guid ccpId, DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IEnumerable<CcpMonitoringRecord>> GetDeviationsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}

/// <summary>
/// Temperature monitoring service (Farming & Food Production variant)
/// </summary>
public interface ITemperatureMonitoringService
{
    Task<TemperatureLog> LogTemperatureAsync(TemperatureLog log, Guid recordedById, CancellationToken cancellationToken = default);
    Task<IEnumerable<TemperatureLog>> GetTemperatureLogsAsync(string? equipmentName = null, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<TemperatureLog>> GetExcursionsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}

/// <summary>
/// DSE assessment service (Commercial/Office variant)
/// </summary>
public interface IDseAssessmentService
{
    Task<IEnumerable<DseAssessment>> GetDseAssessmentsAsync(Guid? userId = null, CancellationToken cancellationToken = default);
    Task<DseAssessment> GetDseAssessmentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DseAssessment> CreateDseAssessmentAsync(DseAssessment assessment, CancellationToken cancellationToken = default);
    Task<IEnumerable<DseAssessment>> GetAssessmentsDueForReviewAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Variant configuration service
/// </summary>
public interface IVariantService
{
    Task<HealthSafetyVariant> GetTenantVariantAsync(CancellationToken cancellationToken = default);
    Task<bool> IsFeatureAvailableAsync(string featureName, CancellationToken cancellationToken = default);
    Task SetTenantVariantAsync(HealthSafetyVariant variant, CancellationToken cancellationToken = default);
}
