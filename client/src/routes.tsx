import React from 'react';
import { RouteObject } from 'react-router-dom';

// Lazy load pages
const Dashboard = React.lazy(() => import('./pages/Dashboard'));
const RiskAssessments = React.lazy(() => import('./pages/RiskAssessments'));
const RiskAssessmentDetail = React.lazy(() => import('./pages/RiskAssessmentDetail'));
const Incidents = React.lazy(() => import('./pages/Incidents'));
const IncidentDetail = React.lazy(() => import('./pages/IncidentDetail'));
const Training = React.lazy(() => import('./pages/Training'));
const Inspections = React.lazy(() => import('./pages/Inspections'));
const FirstAid = React.lazy(() => import('./pages/FirstAid'));

/**
 * Health & Safety module routes
 */
export const routes: RouteObject[] = [
  {
    path: '/healthsafety',
    element: <Dashboard />,
  },
  {
    path: '/healthsafety/risk-assessments',
    element: <RiskAssessments />,
  },
  {
    path: '/healthsafety/risk-assessments/:id',
    element: <RiskAssessmentDetail />,
  },
  {
    path: '/healthsafety/incidents',
    element: <Incidents />,
  },
  {
    path: '/healthsafety/incidents/:id',
    element: <IncidentDetail />,
  },
  {
    path: '/healthsafety/training',
    element: <Training />,
  },
  {
    path: '/healthsafety/inspections',
    element: <Inspections />,
  },
  {
    path: '/healthsafety/first-aid',
    element: <FirstAid />,
  },
];
