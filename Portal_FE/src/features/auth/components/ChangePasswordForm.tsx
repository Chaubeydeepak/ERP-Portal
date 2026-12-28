import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router'
import { errorMessage } from '../../../api/errors.ts'
import { Button } from '../../../components/Button.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { changePasswordSchema, type ChangePasswordValues } from '../schemas.ts'
import { useAuth } from '../useAuth.ts'

export function ChangePasswordForm() {
  const { changeOwnPassword } = useAuth()
  const navigate = useNavigate()
  const { register, handleSubmit, setError, formState } = useForm<ChangePasswordValues>({
    resolver: zodResolver(changePasswordSchema),
  })
  const { errors, isSubmitting } = formState

  const onSubmit = handleSubmit(async ({ currentPassword, newPassword }) => {
    try {
      await changeOwnPassword(currentPassword, newPassword)
      navigate('/', { replace: true })
    } catch (error) {
      setError('root', { message: errorMessage(error) })
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate>
      <TextField label="Current password" type="password" autoComplete="current-password" error={errors.currentPassword?.message} {...register('currentPassword')} />
      <TextField label="New password" type="password" autoComplete="new-password" error={errors.newPassword?.message} {...register('newPassword')} />
      <TextField label="Repeat new password" type="password" autoComplete="new-password" error={errors.confirmPassword?.message} {...register('confirmPassword')} />
      {errors.root && <p className="mb-3 text-sm text-red-600">{errors.root.message}</p>}
      <Button type="submit" className="w-full" disabled={isSubmitting}>
        {isSubmitting ? 'Saving...' : 'Change password'}
      </Button>
    </form>
  )
}
