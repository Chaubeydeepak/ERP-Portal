import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { setRoles } from '../api.ts'
import { useUserMutation } from '../queries.ts'
import { roleSchema, type RoleValues } from '../schemas.ts'
import type { User } from '../types.ts'
import { FormError } from '../../../components/FormError.tsx'
import { RoleOptions } from './RoleOptions.tsx'

export function ChangeRoleForm({ user }: { user: User }) {
  const { register, handleSubmit, formState } = useForm<RoleValues>({
    resolver: zodResolver(roleSchema),
    // someone who still has several roles must choose one
    defaultValues: { role: user.roles.length === 1 ? user.roles[0] : '' },
  })
  const save = useUserMutation(({ role }: RoleValues) => setRoles(user.number, [role]))

  return (
    <form onSubmit={handleSubmit((values) => save.mutate(values))} noValidate>
      <RoleOptions field={register('role')} error={formState.errors.role?.message} />
      <p className="mb-3 text-sm text-slate-500">The user has to log in again after a role change.</p>
      <FormError error={save.error} />
      <div className="flex items-center gap-3">
        <Button type="submit" disabled={save.isPending}>
          Save role
        </Button>
        {save.isSuccess && <span className="text-sm text-green-700">Saved ✓</span>}
      </div>
    </form>
  )
}
