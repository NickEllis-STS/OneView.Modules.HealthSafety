/**
 * Health & Safety TypeScript types
 * These mirror the backend DTOs
 */

// ==================== ENUMS ====================

export enum HealthSafetyVariant {
  CommercialOffice = 1,
  FarmingFoodProduction = 2,
}

export enum RiskAssessmentStatus {
  Draft = 1,
  PendingReview = 2,
  Approved = 3,
  Archived = 4,
}

export enum RiskAssessmentType {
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
  Custom = 99,
}

export enum ControlType {
  Elimination = 1,
  Substitution = 2,
  Engineering = 3,
  Administrative = 4,
  PPE = 5,
}

export enum ControlStatus {
  Planned = 1,
  InProgress = 2,
  Implemented = 3,
  Verified = 4,
  Overdue = 5,
}

export enum IncidentType {
  Accident = 1,
  NearMiss = 2,
  DangerousOccurrence = 3,
  OccupationalDisease = 4,
  EnvironmentalIncident = 5,
  SecurityIncident = 6,
  PropertyDamage = 7,
}

export enum IncidentSeverity {
  Minor = 1,
  Moderate = 2,
  Serious = 3,
  Major = 4,
  Fatal = 5,
}

export enum IncidentStatus {
  Reported = 1,
  UnderInvestigation = 2,
  InvestigationComplete = 3,
  Closed = 4,
  RiddorReported = 5,
}

export enum RiddorCategory {
  Death = 1,
  SpecifiedInjury = 2,
  Over7DayIncapacitation = 3,
  DangerousOccurrence = 4,
  OccupationalDisease = 5,
}

export enum TrainingStatus {
  Scheduled = 1,
  Completed = 2,
  Expired = 3,
  Cancelled = 4,
}

export enum InspectionType {
  General = 1,
  Fire = 2,
  FirstAid = 3,
  Workplace = 4,
  Equipment = 5,
  COSHH = 6,
  Food = 7,
  PestControl = 8,
  Custom = 99,
}

export enum InspectionStatus {
  Scheduled = 1,
  InProgress = 2,
  Completed = 3,
  Overdue = 4,
  Cancelled = 5,
}

export enum ActionPriority {
  Low = 1,
  Medium = 2,
  High = 3,
  Critical = 4,
}

export enum ActionStatus {
  Open = 1,
  InProgress = 2,
  Completed = 3,
  Overdue = 4,
  Cancelled = 5,
}

// ==================== DTOs ====================

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface RiskAssessmentListResponse {
  id: string;
  title: string;
  type: RiskAssessmentType;
  status: RiskAssessmentStatus;
  assessorName: string;
  assessmentDate: string;
  nextReviewDate?: string;
  hazardCount: number;
  highRiskCount: number;
}

export interface RiskAssessmentResponse {
  id: string;
  title: string;
  description?: string;
  type: RiskAssessmentType;
  status: RiskAssessmentStatus;
  assessorId: string;
  assessorName: string;
  reviewerId?: string;
  reviewerName?: string;
  departmentId?: string;
  departmentName?: string;
  location?: string;
  assessmentDate: string;
  reviewDate?: string;
  nextReviewDate?: string;
  version: number;
  referenceNumber?: string;
  notes?: string;
  applicableVariant?: HealthSafetyVariant;
  createdAt: string;
  updatedAt?: string;
  hazards: RiskAssessmentHazardResponse[];
  controls: RiskAssessmentControlResponse[];
}

export interface RiskAssessmentHazardResponse {
  id: string;
  hazardDescription: string;
  whoAtRisk?: string;
  likelihood: number;
  severity: number;
  riskRating: number;
  existingControls?: string;
  residualLikelihood?: number;
  residualSeverity?: number;
  residualRiskRating?: number;
}

export interface RiskAssessmentControlResponse {
  id: string;
  controlMeasure: string;
  type: ControlType;
  status: ControlStatus;
  ownerId?: string;
  ownerName?: string;
  implementationDate?: string;
  dueDate?: string;
  completionDate?: string;
  notes?: string;
}

export interface RiskAssessmentCreateRequest {
  title: string;
  description?: string;
  type: RiskAssessmentType;
  departmentId?: string;
  location?: string;
  assessmentDate: string;
  nextReviewDate?: string;
  notes?: string;
  hazards: RiskAssessmentHazardCreateRequest[];
  controls: RiskAssessmentControlCreateRequest[];
}

export interface RiskAssessmentHazardCreateRequest {
  hazardDescription: string;
  whoAtRisk?: string;
  likelihood: number;
  severity: number;
  existingControls?: string;
  residualLikelihood?: number;
  residualSeverity?: number;
}

export interface RiskAssessmentControlCreateRequest {
  hazardId?: string;
  controlMeasure: string;
  type: ControlType;
  ownerId?: string;
  dueDate?: string;
  notes?: string;
}

export interface RiskAssessmentUpdateRequest {
  title: string;
  description?: string;
  type: RiskAssessmentType;
  departmentId?: string;
  location?: string;
  assessmentDate: string;
  nextReviewDate?: string;
  notes?: string;
}

export interface RiskAssessmentFilterRequest {
  status?: RiskAssessmentStatus;
  type?: RiskAssessmentType;
  departmentId?: string;
  assessorId?: string;
  assessmentDateFrom?: string;
  assessmentDateTo?: string;
  reviewDueBefore?: string;
  variant?: HealthSafetyVariant;
  page?: number;
  pageSize?: number;
}

export interface IncidentListResponse {
  id: string;
  referenceNumber: string;
  incidentDate: string;
  location: string;
  type: IncidentType;
  severity: IncidentSeverity;
  status: IncidentStatus;
  affectedPersonName?: string;
  isRiddorReportable: boolean;
  reportedDate: string;
}

export interface IncidentResponse {
  id: string;
  referenceNumber: string;
  incidentDate: string;
  incidentTime: string;
  location: string;
  departmentId?: string;
  departmentName?: string;
  type: IncidentType;
  severity: IncidentSeverity;
  status: IncidentStatus;
  affectedPersonId?: string;
  affectedPersonName?: string;
  affectedPersonType?: string;
  reportedById: string;
  reportedByName: string;
  reportedDate: string;
  witnessNames?: string;
  description: string;
  immediateAction?: string;
  injuryType?: string;
  bodyPartAffected?: string;
  treatmentGiven?: string;
  requiredHospitalTreatment: boolean;
  daysAbsence?: number;
  isRiddorReportable: boolean;
  riddorCategory?: RiddorCategory;
  riddorReportDate?: string;
  riddorReferenceNumber?: string;
  rootCauses?: string;
  correctiveActions?: string;
  createdAt: string;
  actions: IncidentActionResponse[];
}

export interface IncidentActionResponse {
  id: string;
  actionDescription: string;
  priority: ActionPriority;
  status: ActionStatus;
  assignedToId?: string;
  assignedToName?: string;
  dueDate?: string;
  completedDate?: string;
}

export interface IncidentCreateRequest {
  incidentDate: string;
  incidentTime: string;
  location: string;
  departmentId?: string;
  type: IncidentType;
  severity: IncidentSeverity;
  affectedPersonId?: string;
  affectedPersonName?: string;
  affectedPersonType?: string;
  witnessNames?: string;
  description: string;
  immediateAction?: string;
  injuryType?: string;
  bodyPartAffected?: string;
  treatmentGiven?: string;
  requiredHospitalTreatment: boolean;
  daysAbsence?: number;
}

export interface IncidentUpdateRequest {
  incidentDate: string;
  incidentTime: string;
  location: string;
  departmentId?: string;
  type: IncidentType;
  severity: IncidentSeverity;
  status: IncidentStatus;
  description: string;
  immediateAction?: string;
  rootCauses?: string;
  correctiveActions?: string;
}

export interface IncidentFilterRequest {
  type?: IncidentType;
  severity?: IncidentSeverity;
  status?: IncidentStatus;
  departmentId?: string;
  incidentDateFrom?: string;
  incidentDateTo?: string;
  isRiddorReportable?: boolean;
  page?: number;
  pageSize?: number;
}

export interface DashboardStatsResponse {
  openIncidents: number;
  overdueActions: number;
  upcomingReviews: number;
  trainingExpiringSoon: number;
  highRiskAssessments: number;
  riddorIncidentsThisYear: number;
  complianceScore: number;
}
