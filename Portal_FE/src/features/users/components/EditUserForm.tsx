import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { updateUser } from '../api.ts'
import { useUserMutation } from '../queries.ts'
import { editUserSchema, type EditUserValues } from '../schemas.ts'
import type { User } from '../types.ts'
import { FormError } from '../../../components/FormError.tsx'

export function EditUserForm({ user, isSelf }: { user: User; isSelf: boolean }) {
  const { register, handleSubmit, formState } = useForm<EditUserValues>({
    resolver: zodResolver(editUserSchema),
    defaultValues: { fullName: user.fullName, phoneNumber: user.phoneNumber ?? '', isActive: user.isActive },
  })
  const save = useUserMutation((values: EditUserValues) =>
    updateUser(user.number, { ...values, phoneNumber: values.phoneNumber || null }),
  )

  return (
    <form onSubmit={handleSubmit((values) => save.mutate(values))} noValidate>
      <TextField label="Full name" error={formState.errors.fullName?.message} {...register('fullName')} />
      <TextField label="Phone (optional)" error={formState.errors.phoneNumber?.message} {...register('phoneNumber')} />
      {/* nobody can deactivate themselves; the hidden box still sends the current value */}
      <label className={`mb-4 items-center gap-2 ${isSelf ? 'hidden' : 'flex'}`}>
        <input type="checkbox" {...register('isActive')} />
        Active (can log in)
      </label>
      <FormError error={save.error} />
      <div className="flex items-center gap-3">
        <Button type="submit" disabled={save.isPending}>
          Save details
        </Button>
        {save.isSuccess && <span className="text-sm text-green-700">Saved ✓</span>}
      </div>
    </form>
  )
}
