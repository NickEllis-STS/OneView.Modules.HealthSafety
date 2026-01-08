namespace OneView.Modules.HealthSafety.Core.Enums;

/// <summary>
/// Health & Safety module variant
/// </summary>
public enum HealthSafetyVariant
{
    CommercialOffice = 1,
    FarmingFoodProduction = 2
}

/// <summary>
/// Risk assessment status
/// </summary>
public enum RiskAssessmentStatus
{
    Draft = 1,
    PendingReview = 2,
    Approved = 3,
    Archived = 4
}

/// <summary>
/// Risk assessment type
/// </summary>
public enum RiskAssessmentType
{
    General = 1,
    Fire = 2,
    ManualHandling = 3,
    DSE = 4,
    COSHH = 5,
    Machinery = 6,
    WorkingAtHeight = 7,
    ConfinedSpace = 8,
    LoneWorking = 9,
    NewExpectantMothers = 10,
    YoungPersons = 11,
    Stress = 12,
    ViolenceAggression = 13,
    Custom = 99
}

/// <summary>
/// Control measure type (hierarchy of controls)
/// </summary>
public enum ControlType
{
    Elimination = 1,
    Substitution = 2,
    Engineering = 3,
    Administrative = 4,
    PPE = 5
}

/// <summary>
/// Control status
/// </summary>
public enum ControlStatus
{
    Planned = 1,
    InProgress = 2,
    Implemented = 3,
    Verified = 4,
    Overdue = 5
}

/// <summary>
/// Incident type
/// </summary>
public enum IncidentType
{
    Accident = 1,
    NearMiss = 2,
    DangerousOccurrence = 3,
    OccupationalDisease = 4,
    EnvironmentalIncident = 5,
    SecurityIncident = 6,
    PropertyDamage = 7
}

/// <summary>
/// Incident severity
/// </summary>
public enum IncidentSeverity
{
    Minor = 1,
    Moderate = 2,
    Serious = 3,
    Major = 4,
    Fatal = 5
}

/// <summary>
/// Incident status
/// </summary>
public enum IncidentStatus
{
    Reported = 1,
    UnderInvestigation = 2,
    InvestigationComplete = 3,
    Closed = 4,
    RiddorReported = 5
}

/// <summary>
/// RIDDOR reportable categories
/// </summary>
public enum RiddorCategory
{
    Death = 1,
    SpecifiedInjury = 2,
    Over7DayIncapacitation = 3,
    DangerousOccurrence = 4,
    OccupationalDisease = 5
}

/// <summary>
/// Training status
/// </summary>
public enum TrainingStatus
{
    Scheduled = 1,
    Completed = 2,
    Expired = 3,
    Cancelled = 4
}

/// <summary>
/// Inspection type
/// </summary>
public enum InspectionType
{
    General = 1,
    Fire = 2,
    FirstAid = 3,
    Workplace = 4,
    Equipment = 5,
    COSHH = 6,
    Food = 7,
    PestControl = 8,
    Custom = 99
}

/// <summary>
/// Inspection status
/// </summary>
public enum InspectionStatus
{
    Scheduled = 1,
    InProgress = 2,
    Completed = 3,
    Overdue = 4,
    Cancelled = 5
}

/// <summary>
/// Action priority
/// </summary>
public enum ActionPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

/// <summary>
/// Action status
/// </summary>
public enum ActionStatus
{
    Open = 1,
    InProgress = 2,
    Completed = 3,
    Overdue = 4,
    Cancelled = 5
}

/// <summary>
/// Substance category (COSHH)
/// </summary>
public enum SubstanceCategory
{
    Pesticide = 1,
    Herbicide = 2,
    Fertiliser = 3,
    CleaningChemical = 4,
    VeterinaryMedicine = 5,
    FuelLubricant = 6,
    Dust = 7,
    BiologicalAgent = 8,
    Other = 99
}

/// <summary>
/// Equipment type (PUWER/LOLER)
/// </summary>
public enum EquipmentType
{
    Tractor = 1,
    Forklift = 2,
    Telehandler = 3,
    Hoist = 4,
    ProcessingMachinery = 5,
    ConveyorSystem = 6,
    PressureVessel = 7,
    ElectricalEquipment = 8,
    LiftingEquipment = 9,
    Other = 99
}

/// <summary>
/// Hazard type (HACCP)
/// </summary>
public enum HazardType
{
    Biological = 1,
    Chemical = 2,
    Physical = 3,
    Allergen = 4
}

/// <summary>
/// Temperature monitoring point type
/// </summary>
public enum TemperaturePointType
{
    Fridge = 1,
    Freezer = 2,
    Delivery = 3,
    Cooking = 4,
    Holding = 5,
    Cooling = 6,
    Display = 7
}

/// <summary>
/// Allergen types (UK 14 declarable allergens)
/// </summary>
[Flags]
public enum AllergenType
{
    None = 0,
    Celery = 1 << 0,
    Cereals = 1 << 1,
    Crustaceans = 1 << 2,
    Eggs = 1 << 3,
    Fish = 1 << 4,
    Lupin = 1 << 5,
    Milk = 1 << 6,
    Molluscs = 1 << 7,
    Mustard = 1 << 8,
    Nuts = 1 << 9,
    Peanuts = 1 << 10,
    SesameSeeds = 1 << 11,
    Soya = 1 << 12,
    SulphurDioxide = 1 << 13
}
