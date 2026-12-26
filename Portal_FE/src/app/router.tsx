import { createBrowserRouter, Navigate } from 'react-router'
import { RouterProvider } from 'react-router/dom'
import { RequireAuth } from '../features/auth/components/RequireAuth.tsx'
import { ChangePasswordPage } from '../features/auth/pages/ChangePasswordPage.tsx'
import { LoginPage } from '../features/auth/pages/LoginPage.tsx'
import { DashboardPage } from '../features/dashboard/pages/DashboardPage.tsx'
import { UsersPage } from '../features/users/pages/UsersPage.tsx'
import { AppLayout } from '../layouts/AppLayout.tsx'

// Which URL shows which page
const router = createBrowserRouter([
  { path: '/login', Component: LoginPage },
  {
    Component: RequireAuth, // everything below needs a login
    children: [
      { path: '/change-password', Component: ChangePasswordPage },
      {
        path: '/',
        Component: AppLayout,
        children: [
          { index: true, Component: DashboardPage },
          { path: 'users', Component: UsersPage },
        ],
      },
    ],
  },
  { path: '*', element: <Navigate to="/" replace /> },
])

export function AppRouter() {
  return <RouterProvider router={router} />
}
