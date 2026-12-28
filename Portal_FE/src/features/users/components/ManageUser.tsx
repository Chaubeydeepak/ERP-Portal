import type { ReactNode } from 'react'
import { can } from '../../auth/permissions.ts'
import { useAuth } from '../../auth/useAuth.ts'
import type { User } from '../types.ts'
import { ChangeRoleForm } from './ChangeRoleForm.tsx'
import { DeleteUser } from './DeleteUser.tsx'
import { EditUserForm } from './EditUserForm.tsx'
import { ResetPasswordForm } from './ResetPasswordForm.tsx'

function Section({ title, children }: { title: string; children: ReactNode }) {
  return (
    <section className="mt-6 border-t border-slate-200 pt-4 first:mt-0 first:border-0 first:pt-0">
      <h3 className="mb-3 font-semibold">{title}</h3>
      {children}
    </section>
  )
}

// Shows only what the logged-in user may do. The backend checks the same rules again.
export function ManageUser({ user, onDeleted }: { user: User; onDeleted: () => void }) {
  const { state } = useAuth()
  if (state.status !== 'signedIn') return null

  const me = state.user
  const isSelf = me.email === user.email

  return (
    <>
      <p className="mb-4 text-sm text-slate-500">{user.email}</p>
      {can(me, 'Users.Update') && (
        <Section title="Details">
          <EditUserForm user={user} isSelf={isSelf} />
        </Section>
      )}
      {!isSelf && can(me, 'Roles.Manage') && (
        <Section title="Role">
          <ChangeRoleForm user={user} />
        </Section>
      )}
      {!isSelf && can(me, 'Users.Update') && (
        <Section title="Password">
          <ResetPasswordForm user={user} />
        </Section>
      )}
      {!isSelf && can(me, 'Users.Delete') && (
        <Section title="Delete">
          <DeleteUser user={user} onDeleted={onDeleted} />
        </Section>
      )}
    </>
  )
}
