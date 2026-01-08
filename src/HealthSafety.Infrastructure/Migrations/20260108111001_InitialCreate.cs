using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OneView.Modules.HealthSafety.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "healthsafety");

            migrationBuilder.CreateTable(
                name: "AllergenIncidents",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "text", nullable: true),
                    IncidentDescription = table.Column<string>(type: "text", nullable: false),
                    AllergenInvolved = table.Column<int>(type: "integer", nullable: false),
                    ProductInvolved = table.Column<string>(type: "text", nullable: true),
                    BatchNumber = table.Column<string>(type: "text", nullable: true),
                    CustomerName = table.Column<string>(type: "text", nullable: true),
                    CustomerContact = table.Column<string>(type: "text", nullable: true),
                    CustomerInjured = table.Column<bool>(type: "boolean", nullable: false),
                    InjuryDetails = table.Column<string>(type: "text", nullable: true),
                    MedicalTreatmentRequired = table.Column<bool>(type: "boolean", nullable: false),
                    RootCause = table.Column<string>(type: "text", nullable: true),
                    CorrectiveActions = table.Column<string>(type: "text", nullable: true),
                    PreventiveMeasures = table.Column<string>(type: "text", nullable: true),
                    ReportedToAuthority = table.Column<bool>(type: "boolean", nullable: false),
                    AuthorityReference = table.Column<string>(type: "text", nullable: true),
                    ProductRecall = table.Column<bool>(type: "boolean", nullable: false),
                    Resolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReportedById = table.Column<Guid>(type: "uuid", nullable: false),
                    InvestigatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllergenIncidents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AllergenMatrices",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductName = table.Column<string>(type: "text", nullable: false),
                    ProductCode = table.Column<string>(type: "text", nullable: true),
                    Allergens = table.Column<int>(type: "integer", nullable: false),
                    MayContainAllergens = table.Column<int>(type: "integer", nullable: false),
                    CrossContaminationRisk = table.Column<int>(type: "integer", nullable: false),
                    AllergenDeclaration = table.Column<string>(type: "text", nullable: false),
                    CrossContaminationControls = table.Column<string>(type: "text", nullable: true),
                    CleaningProcedures = table.Column<string>(type: "text", nullable: true),
                    IngredientsWithAllergens = table.Column<string>(type: "text", nullable: false),
                    LastReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NextReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewedById = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllergenMatrices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contractors",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ContactName = table.Column<string>(type: "text", nullable: true),
                    ContactEmail = table.Column<string>(type: "text", nullable: true),
                    ContactPhone = table.Column<string>(type: "text", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    CompanyRegistrationNumber = table.Column<string>(type: "text", nullable: true),
                    TradeSkills = table.Column<string>(type: "text", nullable: true),
                    Accreditations = table.Column<string>(type: "text", nullable: true),
                    CompetencyVerified = table.Column<bool>(type: "boolean", nullable: false),
                    CompetencyVerifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    HasPublicLiability = table.Column<bool>(type: "boolean", nullable: false),
                    PublicLiabilityCover = table.Column<decimal>(type: "numeric", nullable: true),
                    InsuranceExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InsuranceCertificateDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    HasEmployersLiability = table.Column<bool>(type: "boolean", nullable: false),
                    EmployersLiabilityExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RiskAssessmentDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    RiskAssessmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    MethodStatementDocumentIds = table.Column<string>(type: "text", nullable: true),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contractors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DseAssessments",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkstationLocation = table.Column<string>(type: "text", nullable: true),
                    IsHomeWorker = table.Column<bool>(type: "boolean", nullable: false),
                    AssessmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AssessorId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsSelfAssessment = table.Column<bool>(type: "boolean", nullable: false),
                    ScreenPositionCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    ScreenBrightnessAdjustable = table.Column<bool>(type: "boolean", nullable: true),
                    NoGlareOrReflections = table.Column<bool>(type: "boolean", nullable: true),
                    ScreenIssues = table.Column<string>(type: "text", nullable: true),
                    KeyboardSeparateFromScreen = table.Column<bool>(type: "boolean", nullable: true),
                    KeyboardPositionCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    MousePositionCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    WristSupported = table.Column<bool>(type: "boolean", nullable: true),
                    KeyboardMouseIssues = table.Column<string>(type: "text", nullable: true),
                    DeskSpaceSufficient = table.Column<bool>(type: "boolean", nullable: true),
                    DeskHeightCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    DeskClutterFree = table.Column<bool>(type: "boolean", nullable: true),
                    DeskIssues = table.Column<string>(type: "text", nullable: true),
                    ChairAdjustable = table.Column<bool>(type: "boolean", nullable: true),
                    ChairHeightCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    BackrestSupportsLumbar = table.Column<bool>(type: "boolean", nullable: true),
                    FeetFlatOnFloor = table.Column<bool>(type: "boolean", nullable: true),
                    FootrestRequired = table.Column<bool>(type: "boolean", nullable: true),
                    ChairIssues = table.Column<string>(type: "text", nullable: true),
                    LightingAdequate = table.Column<bool>(type: "boolean", nullable: true),
                    NoiseAcceptable = table.Column<bool>(type: "boolean", nullable: true),
                    TemperatureComfortable = table.Column<bool>(type: "boolean", nullable: true),
                    VentilationAdequate = table.Column<bool>(type: "boolean", nullable: true),
                    EnvironmentIssues = table.Column<string>(type: "text", nullable: true),
                    RegularBreaksTaken = table.Column<bool>(type: "boolean", nullable: true),
                    TaskVariety = table.Column<bool>(type: "boolean", nullable: true),
                    WorkPatternIssues = table.Column<string>(type: "text", nullable: true),
                    EyesightAdequate = table.Column<bool>(type: "boolean", nullable: true),
                    EyeTestRequired = table.Column<bool>(type: "boolean", nullable: true),
                    LastEyeTestDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExperiencingDiscomfort = table.Column<bool>(type: "boolean", nullable: true),
                    DiscomfortDetails = table.Column<string>(type: "text", nullable: true),
                    Satisfactory = table.Column<bool>(type: "boolean", nullable: false),
                    ActionsRequired = table.Column<string>(type: "text", nullable: true),
                    EquipmentRequested = table.Column<string>(type: "text", nullable: true),
                    NextReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DseAssessments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyProcedures",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    EmergencyType = table.Column<string>(type: "text", nullable: false),
                    ProcedureSteps = table.Column<string>(type: "text", nullable: false),
                    EmergencyContacts = table.Column<string>(type: "text", nullable: true),
                    AssemblyPoints = table.Column<string>(type: "text", nullable: true),
                    AttachedDocumentIds = table.Column<string>(type: "text", nullable: true),
                    LastReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewedById = table.Column<Guid>(type: "uuid", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    LocationApplicable = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ApplicableVariant = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyProcedures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipment",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    AssetTag = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Model = table.Column<string>(type: "text", nullable: true),
                    SerialNumber = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Location = table.Column<string>(type: "text", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PurchaseCost = table.Column<decimal>(type: "numeric", nullable: true),
                    Supplier = table.Column<string>(type: "text", nullable: true),
                    RequiresStatutoryInspection = table.Column<bool>(type: "boolean", nullable: false),
                    InspectionType = table.Column<string>(type: "text", nullable: true),
                    InspectionFrequencyMonths = table.Column<int>(type: "integer", nullable: true),
                    LastInspectionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextInspectionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RequiresInsuranceInspection = table.Column<bool>(type: "boolean", nullable: false),
                    InsuranceInspectionType = table.Column<string>(type: "text", nullable: true),
                    MaintenanceFrequencyDays = table.Column<int>(type: "integer", nullable: true),
                    LastMaintenanceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextMaintenanceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RequiresPreUseCheck = table.Column<bool>(type: "boolean", nullable: false),
                    PreUseCheckItems = table.Column<string>(type: "text", nullable: true),
                    SafetyFeatures = table.Column<string>(type: "text", nullable: true),
                    GuardsAndSafetyDevices = table.Column<string>(type: "text", nullable: true),
                    GuardsIntact = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresTraining = table.Column<bool>(type: "boolean", nullable: false),
                    RequiredCompetencies = table.Column<string>(type: "text", nullable: true),
                    IsOperational = table.Column<bool>(type: "boolean", nullable: false),
                    IsQuarantined = table.Column<bool>(type: "boolean", nullable: false),
                    QuarantineReason = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    AssetId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FireDrills",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DrillDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DrillTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    EvacuationTimeSeconds = table.Column<int>(type: "integer", nullable: false),
                    TargetTimeSeconds = table.Column<int>(type: "integer", nullable: false),
                    EmployeesPresent = table.Column<int>(type: "integer", nullable: false),
                    EmployeesEvacuated = table.Column<int>(type: "integer", nullable: false),
                    AbsentEmployees = table.Column<string>(type: "text", nullable: true),
                    AlarmAudible = table.Column<string>(type: "text", nullable: true),
                    ExitsAccessible = table.Column<bool>(type: "boolean", nullable: false),
                    AssemblyPointReached = table.Column<bool>(type: "boolean", nullable: false),
                    IssuesIdentified = table.Column<string>(type: "text", nullable: true),
                    ActionsRequired = table.Column<string>(type: "text", nullable: true),
                    ConductedById = table.Column<Guid>(type: "uuid", nullable: false),
                    Satisfactory = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FireDrills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FirstAiders",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    QualificationType = table.Column<string>(type: "text", nullable: false),
                    QualificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CertificateNumber = table.Column<string>(type: "text", nullable: true),
                    CertificateDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    PrimaryLocation = table.Column<string>(type: "text", nullable: true),
                    WorkingHours = table.Column<string>(type: "text", nullable: true),
                    ContactNumber = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirstAiders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FirstAidIncidents",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IncidentTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
                    PatientUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientName = table.Column<string>(type: "text", nullable: true),
                    PatientType = table.Column<string>(type: "text", nullable: true),
                    InjuryIllnessDescription = table.Column<string>(type: "text", nullable: false),
                    TreatmentGiven = table.Column<string>(type: "text", nullable: false),
                    FirstAiderId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReturnedToWork = table.Column<bool>(type: "boolean", nullable: false),
                    SentHome = table.Column<bool>(type: "boolean", nullable: false),
                    CalledAmbulance = table.Column<bool>(type: "boolean", nullable: false),
                    ReferredToHospital = table.Column<bool>(type: "boolean", nullable: false),
                    FollowUpRequired = table.Column<bool>(type: "boolean", nullable: false),
                    FollowUpNotes = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirstAidIncidents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FirstAidKits",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
                    LocationDetails = table.Column<string>(type: "text", nullable: true),
                    KitType = table.Column<string>(type: "text", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InspectionFrequencyDays = table.Column<int>(type: "integer", nullable: false),
                    LastInspectionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextInspectionDue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResponsiblePersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirstAidKits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HaccpCriticalControlPoints",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ProcessStep = table.Column<string>(type: "text", nullable: false),
                    StepNumber = table.Column<int>(type: "integer", nullable: false),
                    HazardType = table.Column<int>(type: "integer", nullable: false),
                    HazardDescription = table.Column<string>(type: "text", nullable: false),
                    CriticalLimit = table.Column<string>(type: "text", nullable: false),
                    MinTemperature = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxTemperature = table.Column<decimal>(type: "numeric", nullable: true),
                    MinPh = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxPh = table.Column<decimal>(type: "numeric", nullable: true),
                    MinTime = table.Column<int>(type: "integer", nullable: true),
                    MaxTime = table.Column<int>(type: "integer", nullable: true),
                    MonitoringProcedure = table.Column<string>(type: "text", nullable: false),
                    MonitoringFrequencyMinutes = table.Column<int>(type: "integer", nullable: false),
                    MonitoringMethod = table.Column<string>(type: "text", nullable: true),
                    ResponsiblePersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    CorrectiveAction = table.Column<string>(type: "text", nullable: false),
                    VerificationProcedure = table.Column<string>(type: "text", nullable: false),
                    VerificationFrequencyDays = table.Column<int>(type: "integer", nullable: true),
                    RecordKeepingProcedure = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HaccpCriticalControlPoints", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HazardousSubstances",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ProductCode = table.Column<string>(type: "text", nullable: true),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Supplier = table.Column<string>(type: "text", nullable: true),
                    SupplierContact = table.Column<string>(type: "text", nullable: true),
                    StorageLocation = table.Column<string>(type: "text", nullable: true),
                    StorageRequirements = table.Column<string>(type: "text", nullable: true),
                    QuantityOnSite = table.Column<decimal>(type: "numeric", nullable: true),
                    Unit = table.Column<string>(type: "text", nullable: true),
                    SafetyDataSheetDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    SdsIssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SdsExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    HazardClassification = table.Column<string>(type: "text", nullable: true),
                    HazardPictograms = table.Column<string>(type: "text", nullable: true),
                    HazardStatements = table.Column<string>(type: "text", nullable: true),
                    PrecautionaryStatements = table.Column<string>(type: "text", nullable: true),
                    RequiresHealthSurveillance = table.Column<bool>(type: "boolean", nullable: false),
                    HealthSurveillanceType = table.Column<string>(type: "text", nullable: true),
                    PpeRequired = table.Column<string>(type: "text", nullable: true),
                    WorkplaceExposureLimit = table.Column<string>(type: "text", nullable: true),
                    ShortTermExposureLimit = table.Column<string>(type: "text", nullable: true),
                    SpillProcedure = table.Column<string>(type: "text", nullable: true),
                    FirstAidMeasures = table.Column<string>(type: "text", nullable: true),
                    FireFightingMeasures = table.Column<string>(type: "text", nullable: true),
                    DisposalMethod = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HazardousSubstances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Incidents",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IncidentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IncidentTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Severity = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AffectedPersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    AffectedPersonName = table.Column<string>(type: "text", nullable: true),
                    AffectedPersonType = table.Column<string>(type: "text", nullable: true),
                    ReportedById = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    WitnessNames = table.Column<string>(type: "text", nullable: true),
                    WitnessStatements = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ImmediateAction = table.Column<string>(type: "text", nullable: true),
                    EquipmentInvolved = table.Column<string>(type: "text", nullable: true),
                    SubstanceInvolved = table.Column<string>(type: "text", nullable: true),
                    InjuryType = table.Column<string>(type: "text", nullable: true),
                    BodyPartAffected = table.Column<string>(type: "text", nullable: true),
                    BodyMapData = table.Column<string>(type: "text", nullable: true),
                    TreatmentGiven = table.Column<string>(type: "text", nullable: true),
                    TreatmentBy = table.Column<string>(type: "text", nullable: true),
                    RequiredHospitalTreatment = table.Column<bool>(type: "boolean", nullable: false),
                    DaysAbsence = table.Column<int>(type: "integer", nullable: true),
                    IsRiddorReportable = table.Column<bool>(type: "boolean", nullable: false),
                    RiddorCategory = table.Column<int>(type: "integer", nullable: true),
                    RiddorReportDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RiddorReferenceNumber = table.Column<string>(type: "text", nullable: true),
                    RiddorReportDeadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RiddorReportedBy = table.Column<string>(type: "text", nullable: true),
                    InvestigatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    InvestigationStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InvestigationCompleteDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ImmediateCauses = table.Column<string>(type: "text", nullable: true),
                    RootCauses = table.Column<string>(type: "text", nullable: true),
                    ContributingFactors = table.Column<string>(type: "text", nullable: true),
                    CorrectiveActions = table.Column<string>(type: "text", nullable: true),
                    PreventiveMeasures = table.Column<string>(type: "text", nullable: true),
                    ClosedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClosedById = table.Column<Guid>(type: "uuid", nullable: true),
                    ClosureNotes = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    NotifyHSE = table.Column<bool>(type: "boolean", nullable: false),
                    NotifyInsurer = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Inspections",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "text", nullable: true),
                    ScheduledDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    InspectorId = table.Column<Guid>(type: "uuid", nullable: false),
                    OverallScore = table.Column<int>(type: "integer", nullable: true),
                    MaxScore = table.Column<int>(type: "integer", nullable: true),
                    OverallRating = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    Recommendations = table.Column<string>(type: "text", nullable: true),
                    RequiresFollowUp = table.Column<bool>(type: "boolean", nullable: false),
                    FollowUpDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FollowUpComplete = table.Column<bool>(type: "boolean", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApplicableVariant = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InspectionTemplates",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ApplicableVariant = table.Column<int>(type: "integer", nullable: true),
                    FrequencyDays = table.Column<int>(type: "integer", nullable: true),
                    ChecklistItemsJson = table.Column<string>(type: "text", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoneWorkers",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobRole = table.Column<string>(type: "text", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    RiskAssessmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    RiskAssessmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RiskAssessmentReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EmergencyContact = table.Column<string>(type: "text", nullable: false),
                    EmergencyContactPhone = table.Column<string>(type: "text", nullable: false),
                    CheckInProcedure = table.Column<string>(type: "text", nullable: false),
                    CheckInFrequencyMinutes = table.Column<int>(type: "integer", nullable: false),
                    MobilePhoneProvided = table.Column<bool>(type: "boolean", nullable: false),
                    MobilePhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PersonalAlarmProvided = table.Column<bool>(type: "boolean", nullable: false),
                    GPSTrackingEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    TrainingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TrainingExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoneWorkers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PestControlVisits",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    VisitDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "text", nullable: true),
                    ContractorName = table.Column<string>(type: "text", nullable: false),
                    TechnicianName = table.Column<string>(type: "text", nullable: true),
                    ContractorContact = table.Column<string>(type: "text", nullable: true),
                    VisitType = table.Column<string>(type: "text", nullable: false),
                    AreasInspected = table.Column<string>(type: "text", nullable: false),
                    ActivityDetected = table.Column<bool>(type: "boolean", nullable: false),
                    PestType = table.Column<string>(type: "text", nullable: true),
                    LocationOfActivity = table.Column<string>(type: "text", nullable: true),
                    SeverityLevel = table.Column<string>(type: "text", nullable: true),
                    ActionsTaken = table.Column<string>(type: "text", nullable: false),
                    BaitStationsChecked = table.Column<string>(type: "text", nullable: true),
                    TrapsChecked = table.Column<string>(type: "text", nullable: true),
                    BaitConsumed = table.Column<string>(type: "text", nullable: true),
                    Recommendations = table.Column<string>(type: "text", nullable: true),
                    FollowUpRequired = table.Column<bool>(type: "boolean", nullable: false),
                    NextVisitDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReportDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Cost = table.Column<decimal>(type: "numeric", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PestControlVisits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PestSightings",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SightingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SightingTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
                    PestType = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    EvidenceType = table.Column<string>(type: "text", nullable: true),
                    PhotoUrls = table.Column<string>(type: "text", nullable: true),
                    ImmediateAction = table.Column<string>(type: "text", nullable: true),
                    ContractorNotified = table.Column<bool>(type: "boolean", nullable: false),
                    ContractorNotifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Resolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolutionNotes = table.Column<string>(type: "text", nullable: true),
                    ReportedById = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PestSightings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskAssessments",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AssessorId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewerId = table.Column<Guid>(type: "uuid", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Location = table.Column<string>(type: "text", nullable: true),
                    AssessmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    PreviousVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReferenceNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    ApplicableVariant = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAssessments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TemperatureLogs",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentName = table.Column<string>(type: "text", nullable: false),
                    PointType = table.Column<int>(type: "integer", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Temperature = table.Column<decimal>(type: "numeric", nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    MinLimit = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxLimit = table.Column<decimal>(type: "numeric", nullable: true),
                    IsOutOfRange = table.Column<bool>(type: "boolean", nullable: false),
                    RecordedById = table.Column<Guid>(type: "uuid", nullable: false),
                    CcpId = table.Column<Guid>(type: "uuid", nullable: true),
                    CorrectiveAction = table.Column<string>(type: "text", nullable: true),
                    ActionTakenById = table.Column<Guid>(type: "uuid", nullable: true),
                    ActionTakenDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProductDisposition = table.Column<string>(type: "text", nullable: true),
                    BatchNumbers = table.Column<string>(type: "text", nullable: true),
                    ProbeCalibrated = table.Column<bool>(type: "boolean", nullable: false),
                    LastCalibrationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemperatureLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrainingTypes",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ValidityMonths = table.Column<int>(type: "integer", nullable: true),
                    RequiresCertificate = table.Column<bool>(type: "boolean", nullable: false),
                    IsMandatory = table.Column<bool>(type: "boolean", nullable: false),
                    RequiredForRoles = table.Column<string>(type: "text", nullable: true),
                    RequiredForDepartments = table.Column<string>(type: "text", nullable: true),
                    ApplicableVariant = table.Column<int>(type: "integer", nullable: true),
                    TypicalProvider = table.Column<string>(type: "text", nullable: true),
                    TypicalCost = table.Column<decimal>(type: "numeric", nullable: true),
                    TypicalDurationHours = table.Column<int>(type: "integer", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkplaceComfortIssues",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReportedById = table.Column<Guid>(type: "uuid", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    IssueType = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ReportedTemperature = table.Column<decimal>(type: "numeric", nullable: true),
                    TemperatureType = table.Column<string>(type: "text", nullable: true),
                    AffectedPeopleCount = table.Column<int>(type: "integer", nullable: false),
                    ImpactDescription = table.Column<string>(type: "text", nullable: true),
                    InvestigatedById = table.Column<Guid>(type: "uuid", nullable: true),
                    InvestigationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Findings = table.Column<string>(type: "text", nullable: true),
                    IsResolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActionTaken = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkplaceComfortIssues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContractorVisits",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractorId = table.Column<Guid>(type: "uuid", nullable: false),
                    VisitDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    EndTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    WorkDescription = table.Column<string>(type: "text", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    PermitRequired = table.Column<bool>(type: "boolean", nullable: false),
                    PermitDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    PermitIssuedById = table.Column<Guid>(type: "uuid", nullable: true),
                    InductionCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    InductionCompletedById = table.Column<Guid>(type: "uuid", nullable: true),
                    InductionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ContractorPersonnel = table.Column<string>(type: "text", nullable: false),
                    SiteRulesAcknowledged = table.Column<bool>(type: "boolean", nullable: false),
                    SiteContactId = table.Column<Guid>(type: "uuid", nullable: true),
                    WorkCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletionNotes = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractorVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractorVisits_Contractors_ContractorId",
                        column: x => x.ContractorId,
                        principalSchema: "healthsafety",
                        principalTable: "Contractors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DseActions",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DseAssessmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionDescription = table.Column<string>(type: "text", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AssignedToId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DseActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DseActions_DseAssessments_DseAssessmentId",
                        column: x => x.DseAssessmentId,
                        principalSchema: "healthsafety",
                        principalTable: "DseAssessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentDefects",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReportedById = table.Column<Guid>(type: "uuid", nullable: false),
                    DefectDescription = table.Column<string>(type: "text", nullable: false),
                    Severity = table.Column<int>(type: "integer", nullable: false),
                    EquipmentQuarantined = table.Column<bool>(type: "boolean", nullable: false),
                    ImmediateAction = table.Column<string>(type: "text", nullable: true),
                    IsResolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolvedById = table.Column<Guid>(type: "uuid", nullable: true),
                    ResolutionDetails = table.Column<string>(type: "text", nullable: true),
                    RepairCost = table.Column<decimal>(type: "numeric", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentDefects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentDefects_Equipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalSchema: "healthsafety",
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentInspections",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    InspectionType = table.Column<string>(type: "text", nullable: false),
                    InspectorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    InspectorName = table.Column<string>(type: "text", nullable: true),
                    InspectorCompany = table.Column<string>(type: "text", nullable: true),
                    Passed = table.Column<bool>(type: "boolean", nullable: false),
                    FindingsNotes = table.Column<string>(type: "text", nullable: true),
                    DefectsIdentified = table.Column<string>(type: "text", nullable: true),
                    ActionsRequired = table.Column<string>(type: "text", nullable: true),
                    CertificateNumber = table.Column<string>(type: "text", nullable: true),
                    CertificateDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    NextInspectionDue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentInspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentInspections_Equipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalSchema: "healthsafety",
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentMaintenanceRecords",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    MaintenanceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MaintenanceType = table.Column<string>(type: "text", nullable: false),
                    WorkPerformed = table.Column<string>(type: "text", nullable: false),
                    PartsReplaced = table.Column<string>(type: "text", nullable: true),
                    PerformedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContractorName = table.Column<string>(type: "text", nullable: true),
                    Cost = table.Column<decimal>(type: "numeric", nullable: true),
                    NextMaintenanceDue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentMaintenanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentMaintenanceRecords_Equipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalSchema: "healthsafety",
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FirstAidKitInspections",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FirstAidKitId = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectorId = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AllItemsPresent = table.Column<bool>(type: "boolean", nullable: false),
                    NoExpiredItems = table.Column<bool>(type: "boolean", nullable: false),
                    KitInGoodCondition = table.Column<bool>(type: "boolean", nullable: false),
                    MissingItems = table.Column<string>(type: "text", nullable: true),
                    ExpiredItems = table.Column<string>(type: "text", nullable: true),
                    IssuesFound = table.Column<string>(type: "text", nullable: true),
                    ActionTaken = table.Column<string>(type: "text", nullable: true),
                    Satisfactory = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirstAidKitInspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FirstAidKitInspections_FirstAidKits_FirstAidKitId",
                        column: x => x.FirstAidKitId,
                        principalSchema: "healthsafety",
                        principalTable: "FirstAidKits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CcpMonitoringRecords",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CcpId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecordedById = table.Column<Guid>(type: "uuid", nullable: false),
                    Temperature = table.Column<decimal>(type: "numeric", nullable: true),
                    Ph = table.Column<decimal>(type: "numeric", nullable: true),
                    TimeDuration = table.Column<int>(type: "integer", nullable: true),
                    OtherMeasurement = table.Column<string>(type: "text", nullable: true),
                    WithinCriticalLimits = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeviation = table.Column<bool>(type: "boolean", nullable: false),
                    DeviationDescription = table.Column<string>(type: "text", nullable: true),
                    CorrectiveActionTaken = table.Column<string>(type: "text", nullable: true),
                    CorrectiveActionById = table.Column<Guid>(type: "uuid", nullable: true),
                    CorrectiveActionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProductDisposition = table.Column<string>(type: "text", nullable: true),
                    BatchNumbers = table.Column<string>(type: "text", nullable: true),
                    Verified = table.Column<bool>(type: "boolean", nullable: false),
                    VerifiedById = table.Column<Guid>(type: "uuid", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CcpMonitoringRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CcpMonitoringRecords_HaccpCriticalControlPoints_CcpId",
                        column: x => x.CcpId,
                        principalSchema: "healthsafety",
                        principalTable: "HaccpCriticalControlPoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CoshhAssessments",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubstanceId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "text", nullable: false),
                    Activity = table.Column<string>(type: "text", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    RouteOfExposure = table.Column<string>(type: "text", nullable: false),
                    WhoIsExposed = table.Column<string>(type: "text", nullable: false),
                    NumberOfPeopleExposed = table.Column<int>(type: "integer", nullable: true),
                    FrequencyOfExposure = table.Column<string>(type: "text", nullable: true),
                    DurationOfExposure = table.Column<string>(type: "text", nullable: true),
                    RiskLikelihood = table.Column<int>(type: "integer", nullable: false),
                    RiskSeverity = table.Column<int>(type: "integer", nullable: false),
                    ControlMeasures = table.Column<string>(type: "text", nullable: false),
                    SubstitutionConsidered = table.Column<bool>(type: "boolean", nullable: false),
                    SubstitutionNotes = table.Column<string>(type: "text", nullable: true),
                    RequiresExposureMonitoring = table.Column<bool>(type: "boolean", nullable: false),
                    MonitoringProcedure = table.Column<string>(type: "text", nullable: true),
                    LastMonitoringDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AssessmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AssessorId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApproverId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoshhAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoshhAssessments_HazardousSubstances_SubstanceId",
                        column: x => x.SubstanceId,
                        principalSchema: "healthsafety",
                        principalTable: "HazardousSubstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IncidentActions",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionDescription = table.Column<string>(type: "text", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AssignedToId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentActions_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalSchema: "healthsafety",
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectionChecklistItems",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemOrder = table.Column<int>(type: "integer", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    ItemDescription = table.Column<string>(type: "text", nullable: false),
                    IsCompliant = table.Column<bool>(type: "boolean", nullable: true),
                    Response = table.Column<string>(type: "text", nullable: true),
                    Score = table.Column<int>(type: "integer", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    PhotoUrls = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionChecklistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionChecklistItems_Inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "healthsafety",
                        principalTable: "Inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectionFindings",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    FindingDescription = table.Column<string>(type: "text", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    Severity = table.Column<int>(type: "integer", nullable: false),
                    RecommendedAction = table.Column<string>(type: "text", nullable: true),
                    AssignedToId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActionDueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsResolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolutionNotes = table.Column<string>(type: "text", nullable: true),
                    PhotoUrls = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionFindings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionFindings_Inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "healthsafety",
                        principalTable: "Inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LoneWorkerCheckIns",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LoneWorkerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CheckInDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    Latitude = table.Column<decimal>(type: "numeric", nullable: true),
                    Longitude = table.Column<decimal>(type: "numeric", nullable: true),
                    SafetyConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: true),
                    EscalationRequired = table.Column<bool>(type: "boolean", nullable: false),
                    EscalationReason = table.Column<string>(type: "text", nullable: true),
                    EscalationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EscalatedToId = table.Column<Guid>(type: "uuid", nullable: true),
                    Resolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolutionNotes = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoneWorkerCheckIns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoneWorkerCheckIns_LoneWorkers_LoneWorkerId",
                        column: x => x.LoneWorkerId,
                        principalSchema: "healthsafety",
                        principalTable: "LoneWorkers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RiskAssessmentControls",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RiskAssessmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    HazardId = table.Column<Guid>(type: "uuid", nullable: true),
                    ControlMeasure = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ImplementationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerificationMethod = table.Column<string>(type: "text", nullable: true),
                    VerificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerifiedById = table.Column<Guid>(type: "uuid", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAssessmentControls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskAssessmentControls_RiskAssessments_RiskAssessmentId",
                        column: x => x.RiskAssessmentId,
                        principalSchema: "healthsafety",
                        principalTable: "RiskAssessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RiskAssessmentHazards",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RiskAssessmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    HazardDescription = table.Column<string>(type: "text", nullable: false),
                    WhoAtRisk = table.Column<string>(type: "text", nullable: true),
                    Likelihood = table.Column<int>(type: "integer", nullable: false),
                    Severity = table.Column<int>(type: "integer", nullable: false),
                    ExistingControls = table.Column<string>(type: "text", nullable: true),
                    ResidualLikelihood = table.Column<int>(type: "integer", nullable: true),
                    ResidualSeverity = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAssessmentHazards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskAssessmentHazards_RiskAssessments_RiskAssessmentId",
                        column: x => x.RiskAssessmentId,
                        principalSchema: "healthsafety",
                        principalTable: "RiskAssessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainingRecords",
                schema: "healthsafety",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TrainingTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    TrainingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Provider = table.Column<string>(type: "text", nullable: true),
                    TrainerName = table.Column<string>(type: "text", nullable: true),
                    Location = table.Column<string>(type: "text", nullable: true),
                    CertificateNumber = table.Column<string>(type: "text", nullable: true),
                    CertificateDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Passed = table.Column<bool>(type: "boolean", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: true),
                    Grade = table.Column<string>(type: "text", nullable: true),
                    Cost = table.Column<decimal>(type: "numeric", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    ReminderSentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingRecords_TrainingTypes_TrainingTypeId",
                        column: x => x.TrainingTypeId,
                        principalSchema: "healthsafety",
                        principalTable: "TrainingTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CcpMonitoringRecords_CcpId",
                schema: "healthsafety",
                table: "CcpMonitoringRecords",
                column: "CcpId");

            migrationBuilder.CreateIndex(
                name: "IX_CcpMonitoringRecords_IsDeviation",
                schema: "healthsafety",
                table: "CcpMonitoringRecords",
                column: "IsDeviation");

            migrationBuilder.CreateIndex(
                name: "IX_CcpMonitoringRecords_RecordedAt",
                schema: "healthsafety",
                table: "CcpMonitoringRecords",
                column: "RecordedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Contractors_CompanyName",
                schema: "healthsafety",
                table: "Contractors",
                column: "CompanyName");

            migrationBuilder.CreateIndex(
                name: "IX_Contractors_IsActive",
                schema: "healthsafety",
                table: "Contractors",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Contractors_IsApproved",
                schema: "healthsafety",
                table: "Contractors",
                column: "IsApproved");

            migrationBuilder.CreateIndex(
                name: "IX_ContractorVisits_ContractorId",
                schema: "healthsafety",
                table: "ContractorVisits",
                column: "ContractorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractorVisits_VisitDate",
                schema: "healthsafety",
                table: "ContractorVisits",
                column: "VisitDate");

            migrationBuilder.CreateIndex(
                name: "IX_CoshhAssessments_SubstanceId",
                schema: "healthsafety",
                table: "CoshhAssessments",
                column: "SubstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_DseActions_DseAssessmentId",
                schema: "healthsafety",
                table: "DseActions",
                column: "DseAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_AssetTag",
                schema: "healthsafety",
                table: "Equipment",
                column: "AssetTag");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_DepartmentId",
                schema: "healthsafety",
                table: "Equipment",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_IsOperational",
                schema: "healthsafety",
                table: "Equipment",
                column: "IsOperational");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_NextInspectionDate",
                schema: "healthsafety",
                table: "Equipment",
                column: "NextInspectionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_Type",
                schema: "healthsafety",
                table: "Equipment",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentDefects_EquipmentId",
                schema: "healthsafety",
                table: "EquipmentDefects",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentInspections_EquipmentId",
                schema: "healthsafety",
                table: "EquipmentInspections",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMaintenanceRecords_EquipmentId",
                schema: "healthsafety",
                table: "EquipmentMaintenanceRecords",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_FirstAiders_ExpiryDate",
                schema: "healthsafety",
                table: "FirstAiders",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_FirstAiders_IsActive",
                schema: "healthsafety",
                table: "FirstAiders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FirstAiders_UserId",
                schema: "healthsafety",
                table: "FirstAiders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FirstAidKitInspections_FirstAidKitId",
                schema: "healthsafety",
                table: "FirstAidKitInspections",
                column: "FirstAidKitId");

            migrationBuilder.CreateIndex(
                name: "IX_FirstAidKits_Location",
                schema: "healthsafety",
                table: "FirstAidKits",
                column: "Location");

            migrationBuilder.CreateIndex(
                name: "IX_FirstAidKits_NextInspectionDue",
                schema: "healthsafety",
                table: "FirstAidKits",
                column: "NextInspectionDue");

            migrationBuilder.CreateIndex(
                name: "IX_HaccpCriticalControlPoints_IsActive",
                schema: "healthsafety",
                table: "HaccpCriticalControlPoints",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_HaccpCriticalControlPoints_ProcessStep",
                schema: "healthsafety",
                table: "HaccpCriticalControlPoints",
                column: "ProcessStep");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentActions_AssignedToId",
                schema: "healthsafety",
                table: "IncidentActions",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentActions_DueDate",
                schema: "healthsafety",
                table: "IncidentActions",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentActions_IncidentId",
                schema: "healthsafety",
                table: "IncidentActions",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_DepartmentId",
                schema: "healthsafety",
                table: "Incidents",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IncidentDate",
                schema: "healthsafety",
                table: "Incidents",
                column: "IncidentDate");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_IsRiddorReportable",
                schema: "healthsafety",
                table: "Incidents",
                column: "IsRiddorReportable");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ReferenceNumber",
                schema: "healthsafety",
                table: "Incidents",
                column: "ReferenceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ReportedById",
                schema: "healthsafety",
                table: "Incidents",
                column: "ReportedById");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_Status",
                schema: "healthsafety",
                table: "Incidents",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionChecklistItems_InspectionId_ItemOrder",
                schema: "healthsafety",
                table: "InspectionChecklistItems",
                columns: new[] { "InspectionId", "ItemOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_InspectionFindings_InspectionId",
                schema: "healthsafety",
                table: "InspectionFindings",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_DepartmentId",
                schema: "healthsafety",
                table: "Inspections",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_InspectorId",
                schema: "healthsafety",
                table: "Inspections",
                column: "InspectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_ScheduledDate",
                schema: "healthsafety",
                table: "Inspections",
                column: "ScheduledDate");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_Status",
                schema: "healthsafety",
                table: "Inspections",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_LoneWorkerCheckIns_LoneWorkerId",
                schema: "healthsafety",
                table: "LoneWorkerCheckIns",
                column: "LoneWorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessmentControls_DueDate",
                schema: "healthsafety",
                table: "RiskAssessmentControls",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessmentControls_OwnerId",
                schema: "healthsafety",
                table: "RiskAssessmentControls",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessmentControls_RiskAssessmentId",
                schema: "healthsafety",
                table: "RiskAssessmentControls",
                column: "RiskAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessmentHazards_RiskAssessmentId",
                schema: "healthsafety",
                table: "RiskAssessmentHazards",
                column: "RiskAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessments_AssessorId",
                schema: "healthsafety",
                table: "RiskAssessments",
                column: "AssessorId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessments_DepartmentId",
                schema: "healthsafety",
                table: "RiskAssessments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessments_NextReviewDate",
                schema: "healthsafety",
                table: "RiskAssessments",
                column: "NextReviewDate");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessments_ReferenceNumber",
                schema: "healthsafety",
                table: "RiskAssessments",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAssessments_Status",
                schema: "healthsafety",
                table: "RiskAssessments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureLogs_EquipmentName",
                schema: "healthsafety",
                table: "TemperatureLogs",
                column: "EquipmentName");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureLogs_IsOutOfRange",
                schema: "healthsafety",
                table: "TemperatureLogs",
                column: "IsOutOfRange");

            migrationBuilder.CreateIndex(
                name: "IX_TemperatureLogs_RecordedAt",
                schema: "healthsafety",
                table: "TemperatureLogs",
                column: "RecordedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRecords_ExpiryDate",
                schema: "healthsafety",
                table: "TrainingRecords",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRecords_TrainingDate",
                schema: "healthsafety",
                table: "TrainingRecords",
                column: "TrainingDate");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRecords_TrainingTypeId",
                schema: "healthsafety",
                table: "TrainingRecords",
                column: "TrainingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRecords_UserId",
                schema: "healthsafety",
                table: "TrainingRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingRecords_UserId_TrainingTypeId",
                schema: "healthsafety",
                table: "TrainingRecords",
                columns: new[] { "UserId", "TrainingTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingTypes_Code",
                schema: "healthsafety",
                table: "TrainingTypes",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingTypes_IsActive",
                schema: "healthsafety",
                table: "TrainingTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingTypes_Name",
                schema: "healthsafety",
                table: "TrainingTypes",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AllergenIncidents",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "AllergenMatrices",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "CcpMonitoringRecords",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "ContractorVisits",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "CoshhAssessments",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "DseActions",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "EmergencyProcedures",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "EquipmentDefects",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "EquipmentInspections",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "EquipmentMaintenanceRecords",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "FireDrills",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "FirstAiders",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "FirstAidIncidents",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "FirstAidKitInspections",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "IncidentActions",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "InspectionChecklistItems",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "InspectionFindings",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "InspectionTemplates",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "LoneWorkerCheckIns",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "PestControlVisits",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "PestSightings",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "RiskAssessmentControls",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "RiskAssessmentHazards",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "TemperatureLogs",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "TrainingRecords",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "WorkplaceComfortIssues",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "HaccpCriticalControlPoints",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "Contractors",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "HazardousSubstances",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "DseAssessments",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "Equipment",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "FirstAidKits",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "Incidents",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "Inspections",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "LoneWorkers",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "RiskAssessments",
                schema: "healthsafety");

            migrationBuilder.DropTable(
                name: "TrainingTypes",
                schema: "healthsafety");
        }
    }
}
