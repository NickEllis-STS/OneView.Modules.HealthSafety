using OneView.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;

namespace OneView.Modules.HealthSafety.Core.Entities;

/// <summary>
/// Hazardous substance register (COSHH)
/// </summary>
public class HazardousSubstance : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ProductCode { get; set; }
    public SubstanceCategory Category { get; set; }
    
    // Supplier
    public string? Manufacturer { get; set; }
    public string? Supplier { get; set; }
    public string? SupplierContact { get; set; }
    
    // Storage
    public string? StorageLocation { get; set; }
    public string? StorageRequirements { get; set; }
    public decimal? QuantityOnSite { get; set; }
    public string? Unit { get; set; }
    
    // Safety Data Sheet
    public Guid? SafetyDataSheetDocumentId { get; set; }
    public DateTime? SdsIssueDate { get; set; }
    public DateTime? SdsExpiryDate { get; set; }
    
    // Hazard classification
    public string? HazardClassification { get; set; }  // JSON array of GHS classifications
    public string? HazardPictograms { get; set; }  // JSON array of pictogram codes
    public string? HazardStatements { get; set; }  // JSON array of H-codes
    public string? PrecautionaryStatements { get; set; }  // JSON array of P-codes
    
    // Health surveillance
    public bool RequiresHealthSurveillance { get; set; }
    public string? HealthSurveillanceType { get; set; }
    
    // PPE requirements
    public string? PpeRequired { get; set; }  // JSON array
    
    // Exposure limits
    public string? WorkplaceExposureLimit { get; set; }
    public string? ShortTermExposureLimit { get; set; }
    
    // Emergency procedures
    public string? SpillProcedure { get; set; }
    public string? FirstAidMeasures { get; set; }
    public string? FireFightingMeasures { get; set; }
    
    // Disposal
    public string? DisposalMethod { get; set; }
    
    // Status
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    
    // Navigation
    public ICollection<CoshhAssessment> CoshhAssessments { get; set; } = new List<CoshhAssessment>();
}

/// <summary>
/// COSHH risk assessment for a substance
/// </summary>
public class CoshhAssessment : BaseEntity
{
    public Guid SubstanceId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    
    // Assessment details
    public string Activity { get; set; } = string.Empty;
    public string? Location { get; set; }
    public Guid? DepartmentId { get; set; }
    
    // Exposure assessment
    public string RouteOfExposure { get; set; } = string.Empty;  // Inhalation, skin contact, ingestion
    public string WhoIsExposed { get; set; } = string.Empty;
    public int? NumberOfPeopleExposed { get; set; }
    public string? FrequencyOfExposure { get; set; }
    public string? DurationOfExposure { get; set; }
    
    // Risk rating
    public int RiskLikelihood { get; set; }  // 1-5
    public int RiskSeverity { get; set; }  // 1-5
    public int RiskRating => RiskLikelihood * RiskSeverity;
    
    // Control measures
    public string ControlMeasures { get; set; } = string.Empty;
    public bool SubstitutionConsidered { get; set; }
    public string? SubstitutionNotes { get; set; }
    
    // Monitoring
    public bool RequiresExposureMonitoring { get; set; }
    public string? MonitoringProcedure { get; set; }
    public DateTime? LastMonitoringDate { get; set; }
    
    // Assessment
    public DateTime AssessmentDate { get; set; }
    public Guid AssessorId { get; set; }
    public DateTime? ReviewDate { get; set; }
    public DateTime? NextReviewDate { get; set; }
    
    // Approval
    public Guid? ApproverId { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public RiskAssessmentStatus Status { get; set; }
    
    // Additional info
    public string? Notes { get; set; }
    
    // Navigation
    public HazardousSubstance Substance { get; set; } = null!;
}

/// <summary>
/// Equipment register (PUWER/LOLER)
/// </summary>
public class Equipment : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? AssetTag { get; set; }
    public EquipmentType Type { get; set; }
    
    // Details
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string? Description { get; set; }
    
    // Location
    public string Location { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    
    // Purchase
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public string? Supplier { get; set; }
    
    // Inspection requirements
    public bool RequiresStatutoryInspection { get; set; }
    public string? InspectionType { get; set; }  // LOLER, Pressure Systems, etc.
    public int? InspectionFrequencyMonths { get; set; }
    public DateTime? LastInspectionDate { get; set; }
    public DateTime? NextInspectionDate { get; set; }
    
    // Insurance inspection
    public bool RequiresInsuranceInspection { get; set; }
    public string? InsuranceInspectionType { get; set; }
    
    // Maintenance
    public int? MaintenanceFrequencyDays { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    
    // Pre-use checks
    public bool RequiresPreUseCheck { get; set; }
    public string? PreUseCheckItems { get; set; }  // JSON array
    
    // Safety
    public string? SafetyFeatures { get; set; }
    public string? GuardsAndSafetyDevices { get; set; }
    public bool GuardsIntact { get; set; } = true;
    
    // Operator requirements
    public bool RequiresTraining { get; set; }
    public string? RequiredCompetencies { get; set; }
    
    // Status
    public bool IsOperational { get; set; } = true;
    public bool IsQuarantined { get; set; }
    public string? QuarantineReason { get; set; }
    public string? Notes { get; set; }
    
    // Integration
    public Guid? AssetId { get; set; }  // Link to Assets module if available
    
    // Navigation
    public ICollection<EquipmentInspection> Inspections { get; set; } = new List<EquipmentInspection>();
    public ICollection<EquipmentDefect> Defects { get; set; } = new List<EquipmentDefect>();
    public ICollection<EquipmentMaintenanceRecord> MaintenanceRecords { get; set; } = new List<EquipmentMaintenanceRecord>();
}

/// <summary>
/// Equipment inspection record
/// </summary>
public class EquipmentInspection : BaseEntity
{
    public Guid EquipmentId { get; set; }
    public DateTime InspectionDate { get; set; }
    public string InspectionType { get; set; } = string.Empty;  // LOLER, PUWER, Pre-use, etc.
    
    // Inspector
    public Guid? InspectorUserId { get; set; }
    public string? InspectorName { get; set; }  // If external
    public string? InspectorCompany { get; set; }
    
    // Results
    public bool Passed { get; set; }
    public string? FindingsNotes { get; set; }
    public string? DefectsIdentified { get; set; }
    public string? ActionsRequired { get; set; }
    
    // Certificate
    public string? CertificateNumber { get; set; }
    public Guid? CertificateDocumentId { get; set; }
    
    // Next inspection
    public DateTime? NextInspectionDue { get; set; }
    
    // Navigation
    public Equipment Equipment { get; set; } = null!;
}

/// <summary>
/// Equipment defect report
/// </summary>
public class EquipmentDefect : BaseEntity
{
    public Guid EquipmentId { get; set; }
    public DateTime ReportedDate { get; set; }
    public Guid ReportedById { get; set; }
    
    public string DefectDescription { get; set; } = string.Empty;
    public IncidentSeverity Severity { get; set; }
    
    // Action
    public bool EquipmentQuarantined { get; set; }
    public string? ImmediateAction { get; set; }
    
    // Resolution
    public bool IsResolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public Guid? ResolvedById { get; set; }
    public string? ResolutionDetails { get; set; }
    
    // Cost
    public decimal? RepairCost { get; set; }
    
    // Navigation
    public Equipment Equipment { get; set; } = null!;
}

/// <summary>
/// Equipment maintenance record
/// </summary>
public class EquipmentMaintenanceRecord : BaseEntity
{
    public Guid EquipmentId { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public string MaintenanceType { get; set; } = string.Empty;  // Routine, Repair, Overhaul
    
    public string WorkPerformed { get; set; } = string.Empty;
    public string? PartsReplaced { get; set; }
    
    // Performed by
    public Guid? PerformedByUserId { get; set; }
    public string? ContractorName { get; set; }
    
    // Cost
    public decimal? Cost { get; set; }
    
    // Next maintenance
    public DateTime? NextMaintenanceDue { get; set; }
    
    // Navigation
    public Equipment Equipment { get; set; } = null!;
}
