import type { UseFormRegisterReturn } from 'react-hook-form'
import { useAuth } from '../../auth/useAuth.ts'
import { roleNames } from '../types.ts'

export function RoleOptions({ field, error }: { field: UseFormRegisterReturn; error?: string }) {
  const { state } = useAuth()
  // only an Admin can give the Admin role
  const isAdmin = state.status === 'signedIn' && state.user.roles.includes('Admin')
  const options = roleNames.filter((role) => isAdmin || role !== 'Admin')

  return (
    <fieldset className="mb-4">
      <legend className="mb-1 text-sm font-medium">Role</legend>
      {options.map((role) => (
        <label key={role} className="mr-4 inline-flex items-center gap-2">
          <input type="radio" value={role} {...field} />
          {role}
        </label>
      ))}
      {error && <p className="mt-1 text-sm text-red-600">{error}</p>}
    </fieldset>
  )
}
