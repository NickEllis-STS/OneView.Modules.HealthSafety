import React from 'react';
import { Routes, Route } from 'react-router-dom';
import { routes } from './routes';

/**
 * Health & Safety Module Export
 * This is the main entry point for the module
 */
export const ModuleExport: React.FC = () => {
  return (
    <Routes>
      {routes.map((route) => (
        <Route key={route.path} path={route.path} element={route.element} />
      ))}
    </Routes>
  );
};

export default ModuleExport;
