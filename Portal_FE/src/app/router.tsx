import { createBrowserRouter } from 'react-router'
import { RouterProvider } from 'react-router/dom'
import { DashboardPage } from '../features/dashboard/pages/DashboardPage.tsx'
import { AppLayout } from '../layouts/AppLayout.tsx'

// Which URL shows which page
const router = createBrowserRouter([
  {
    path: '/',
    Component: AppLayout,
    children: [{ index: true, Component: DashboardPage }],
  },
])

export function AppRouter() {
  return <RouterProvider router={router} />
}
