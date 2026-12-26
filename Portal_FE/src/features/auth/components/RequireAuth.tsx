import { Navigate, Outlet, useLocation } from 'react-router'
import { useAuth } from '../useAuth.ts'

// Protected route: its child pages open only for a logged-in user.
// This is for comfort only. The real protection is on the backend.
export function RequireAuth() {
  const { state } = useAuth()
  const location = useLocation()

  if (state.status === 'loading') return <p className="p-8 text-slate-500">Loading...</p>

  if (state.status === 'guest') return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />

  // a temporary password allows nothing except changing it
  if (state.mustChangePassword && location.pathname !== '/change-password') {
    return <Navigate to="/change-password" replace />
  }

  return <Outlet />
}
