import React, { Suspense, lazy } from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { ProgressSpinner } from 'primereact/progressspinner';
import { AppLayout } from '../components/layout/AppLayout';
import { ProtectedRoute } from '../components/common/ProtectedRoute';
import { ROUTES } from '../lib/constants';

// Lazy load pages for better performance
const LoginPage = lazy(() => import('../pages/auth/LoginPage').then(m => ({ default: m.LoginPage })));
const RegisterPage = lazy(() => import('../pages/auth/RegisterPage').then(m => ({ default: m.RegisterPage })));
const ComputersPage = lazy(() => import('../pages/computers/ComputersPage').then(m => ({ default: m.ComputersPage })));
const RamsPage = lazy(() => import('../pages/catalogs/RamsPage').then(m => ({ default: m.RamsPage })));
const GpusPage = lazy(() => import('../pages/catalogs/GpusPage').then(m => ({ default: m.GpusPage })));
const ProcessorsPage = lazy(() => import('../pages/catalogs/ProcessorsPage').then(m => ({ default: m.ProcessorsPage })));
const StoragesPage = lazy(() => import('../pages/catalogs/StoragesPage').then(m => ({ default: m.StoragesPage })));
const PsusPage = lazy(() => import('../pages/catalogs/PsusPage').then(m => ({ default: m.PsusPage })));
const MainBoardsPage = lazy(() => import('../pages/catalogs/MainBoardsPage').then(m => ({ default: m.MainBoardsPage })));

// Loading fallback component
const PageLoader = () => (
  <div className="flex justify-content-center align-items-center" style={{ height: '100vh' }}>
    <ProgressSpinner />
  </div>
);

export const AppRoutes: React.FC = () => {
  return (
    <Suspense fallback={<PageLoader />}>
      <Routes>
        {/* Public routes */}
        <Route path={ROUTES.LOGIN} element={<LoginPage />} />
        <Route path={ROUTES.REGISTER} element={<RegisterPage />} />

        {/* Protected routes */}
        <Route
          element={
            <ProtectedRoute>
              <AppLayout />
            </ProtectedRoute>
          }
        >
          <Route path={ROUTES.COMPUTERS} element={<ComputersPage />} />

          {/* Catalog routes - Admin only */}
          <Route
            path={ROUTES.CATALOGS.RAMS}
            element={
              <ProtectedRoute requireAdmin>
                <RamsPage />
              </ProtectedRoute>
            }
          />
          <Route
            path={ROUTES.CATALOGS.GPUS}
            element={
              <ProtectedRoute requireAdmin>
                <GpusPage />
              </ProtectedRoute>
            }
          />
          <Route
            path={ROUTES.CATALOGS.PROCESSORS}
            element={
              <ProtectedRoute requireAdmin>
                <ProcessorsPage />
              </ProtectedRoute>
            }
          />
          <Route
            path={ROUTES.CATALOGS.STORAGES}
            element={
              <ProtectedRoute requireAdmin>
                <StoragesPage />
              </ProtectedRoute>
            }
          />
          <Route
            path={ROUTES.CATALOGS.PSUS}
            element={
              <ProtectedRoute requireAdmin>
                <PsusPage />
              </ProtectedRoute>
            }
          />
          <Route
            path={ROUTES.CATALOGS.MAINBOARDS}
            element={
              <ProtectedRoute requireAdmin>
                <MainBoardsPage />
              </ProtectedRoute>
            }
          />
        </Route>

        {/* Default redirect */}
        <Route path="/" element={<Navigate to={ROUTES.COMPUTERS} replace />} />
        <Route path="*" element={<Navigate to={ROUTES.COMPUTERS} replace />} />
      </Routes>
    </Suspense>
  );
};
