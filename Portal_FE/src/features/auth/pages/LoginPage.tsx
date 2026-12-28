import { Navigate, useLocation } from 'react-router'
import { AuthLayout } from '../../../layouts/AuthLayout.tsx'
import { LoginForm } from '../components/LoginForm.tsx'
import { useAuth } from '../useAuth.ts'

export function LoginPage() {
  const { state } = useAuth()
  const location = useLocation()

  // Already logged in: go to the page that was asked for before the login
  if (state.status === 'signedIn') {
    const from = (location.state as { from?: string } | null)?.from
    return <Navigate to={from ?? '/'} replace />
  }

  return (
    <AuthLayout title="Sign in">
      <LoginForm />
    </AuthLayout>
  )
}
