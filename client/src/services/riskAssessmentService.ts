import apiClient from './api';
import {
  RiskAssessmentListResponse,
  RiskAssessmentResponse,
  RiskAssessmentCreateRequest,
  RiskAssessmentUpdateRequest,
  RiskAssessmentFilterRequest,
  PagedResult,
} from '../types';

/**
 * Risk Assessment API service
 */
export const riskAssessmentService = {
  /**
   * Get paginated risk assessments
   */
  getRiskAssessments: (filter?: RiskAssessmentFilterRequest) =>
    apiClient.get<PagedResult<RiskAssessmentListResponse>>(
      '/api/healthsafety/risk-assessments',
      { params: filter }
    ),

  /**
   * Get single risk assessment by ID
   */
  getRiskAssessment: (id: string) =>
    apiClient.get<RiskAssessmentResponse>(
      `/api/healthsafety/risk-assessments/${id}`
    ),

  /**
   * Create new risk assessment
   */
  createRiskAssessment: (data: RiskAssessmentCreateRequest) =>
    apiClient.post<RiskAssessmentResponse>(
      '/api/healthsafety/risk-assessments',
      data
    ),

  /**
   * Update risk assessment
   */
  updateRiskAssessment: (id: string, data: RiskAssessmentUpdateRequest) =>
    apiClient.put<RiskAssessmentResponse>(
      `/api/healthsafety/risk-assessments/${id}`,
      data
    ),

  /**
   * Delete risk assessment
   */
  deleteRiskAssessment: (id: string) =>
    apiClient.delete(`/api/healthsafety/risk-assessments/${id}`),

  /**
   * Approve risk assessment
   */
  approveRiskAssessment: (id: string) =>
    apiClient.post<RiskAssessmentResponse>(
      `/api/healthsafety/risk-assessments/${id}/approve`
    ),

  /**
   * Create new version of risk assessment
   */
  createNewVersion: (id: string) =>
    apiClient.post<RiskAssessmentResponse>(
      `/api/healthsafety/risk-assessments/${id}/create-version`
    ),

  /**
   * Get risk assessments due for review
   */
  getReviewsDue: (beforeDate?: string) =>
    apiClient.get<RiskAssessmentListResponse[]>(
      '/api/healthsafety/risk-assessments/reviews-due',
      { params: { beforeDate } }
    ),
};
