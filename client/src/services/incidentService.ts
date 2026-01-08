import apiClient from './api';
import {
  IncidentListResponse,
  IncidentResponse,
  IncidentCreateRequest,
  IncidentUpdateRequest,
  IncidentFilterRequest,
  PagedResult,
} from '../types';

/**
 * Incident API service
 */
export const incidentService = {
  /**
   * Get paginated incidents
   */
  getIncidents: (filter?: IncidentFilterRequest) =>
    apiClient.get<PagedResult<IncidentListResponse>>(
      '/api/healthsafety/incidents',
      { params: filter }
    ),

  /**
   * Get single incident by ID
   */
  getIncident: (id: string) =>
    apiClient.get<IncidentResponse>(`/api/healthsafety/incidents/${id}`),

  /**
   * Create new incident
   */
  createIncident: (data: IncidentCreateRequest) =>
    apiClient.post<IncidentResponse>('/api/healthsafety/incidents', data),

  /**
   * Update incident
   */
  updateIncident: (id: string, data: IncidentUpdateRequest) =>
    apiClient.put<IncidentResponse>(`/api/healthsafety/incidents/${id}`, data),

  /**
   * Delete incident
   */
  deleteIncident: (id: string) =>
    apiClient.delete(`/api/healthsafety/incidents/${id}`),

  /**
   * Assess RIDDOR reportability
   */
  assessRiddor: (id: string) =>
    apiClient.post<IncidentResponse>(
      `/api/healthsafety/incidents/${id}/assess-riddor`
    ),

  /**
   * Submit RIDDOR report
   */
  submitRiddorReport: (id: string, referenceNumber: string) =>
    apiClient.post<IncidentResponse>(
      `/api/healthsafety/incidents/${id}/submit-riddor`,
      { referenceNumber }
    ),

  /**
   * Generate RIDDOR report PDF
   */
  generateRiddorPdf: (id: string) =>
    apiClient.get(`/api/healthsafety/incidents/${id}/riddor-report-pdf`, {
      responseType: 'blob',
    }),

  /**
   * Get RIDDOR incidents for a year
   */
  getRiddorIncidents: (year: number) =>
    apiClient.get<IncidentListResponse[]>('/api/healthsafety/incidents/riddor', {
      params: { year },
    }),
};
