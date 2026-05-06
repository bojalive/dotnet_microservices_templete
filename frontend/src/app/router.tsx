import { createBrowserRouter } from 'react-router-dom';
import { Layout } from '@shared/components/Layout/Layout';
import { ProtectedRoute } from '@shared/components/ProtectedRoute/ProtectedRoute';
import { LoginPage } from '@pages/LoginPage';
import { RegisterPage } from '@pages/RegisterPage';
import { DashboardPage } from '@pages/DashboardPage';
import { UsersPage } from '@pages/UsersPage';
import { NotificationsPage } from '@pages/NotificationsPage';
import { ReportsPage } from '@pages/ReportsPage';
import { AdminPage } from '@pages/AdminPage';
import { SettingsPage } from '@pages/SettingsPage';

export const router = createBrowserRouter([
  {
    path: '/login',
    element: <LoginPage />,
  },
  {
    path: '/register',
    element: <RegisterPage />,
  },
  {
    element: <ProtectedRoute />,
    children: [
      {
        element: <Layout />,
        children: [
          { path: '/dashboard', element: <DashboardPage /> },
          { path: '/reports', element: <ReportsPage /> },
          { path: '/users', element: <UsersPage /> },
          { path: '/notifications', element: <NotificationsPage /> },
          { path: '/settings', element: <SettingsPage /> },
          {
            path: '/admin',
            element: <ProtectedRoute requiredRole="Admin" />,
            children: [{ index: true, element: <AdminPage /> }],
          },
        ],
      },
    ],
  },
  {
    path: '/',
    element: <ProtectedRoute />,
    children: [{ index: true, element: <DashboardPage /> }],
  },
]);
