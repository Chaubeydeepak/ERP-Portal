import { AuthLayout } from '../../../layouts/AuthLayout.tsx'
import { ChangePasswordForm } from '../components/ChangePasswordForm.tsx'
import { useAuth } from '../useAuth.ts'

export function ChangePasswordPage() {
  const { state, logout } = useAuth()
  const forced = state.status === 'signedIn' && state.mustChangePassword

  return (
    <AuthLayout title="Change password">
      {forced && <p className="mb-4 text-sm text-slate-600">Your password is temporary. Set your own to continue.</p>}
      <ChangePasswordForm />
      <button type="button" onClick={logout} className="mt-4 w-full text-sm text-slate-500 hover:underline">
        Sign out
      </button>
    </AuthLayout>
  )
}
