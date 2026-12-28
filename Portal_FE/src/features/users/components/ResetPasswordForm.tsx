import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { resetPassword } from '../api.ts'
import { generatePassword } from '../password.ts'
import { useUserMutation } from '../queries.ts'
import { passwordSchema, type PasswordValues } from '../schemas.ts'
import type { User } from '../types.ts'
import { CredentialsNotice } from './CredentialsNotice.tsx'
import { FormError } from '../../../components/FormError.tsx'
import { PasswordInput } from './PasswordInput.tsx'

export function ResetPasswordForm({ user }: { user: User }) {
  const { register, handleSubmit, setValue, formState } = useForm<PasswordValues>({
    resolver: zodResolver(passwordSchema),
    defaultValues: { temporaryPassword: '' },
  })
  const reset = useUserMutation(({ temporaryPassword }: PasswordValues) => resetPassword(user.number, temporaryPassword))

  if (reset.isSuccess) {
    return (
      <CredentialsNotice
        title="Password reset"
        credentials={{ email: user.email, password: reset.variables.temporaryPassword }}
      />
    )
  }

  return (
    <form onSubmit={handleSubmit((values) => reset.mutate(values))} noValidate>
      <PasswordInput
        field={register('temporaryPassword')}
        error={formState.errors.temporaryPassword?.message}
        onGenerate={() => setValue('temporaryPassword', generatePassword(), { shouldValidate: true })}
      />
      <FormError error={reset.error} />
      <Button type="submit" variant="secondary" disabled={reset.isPending}>
        Reset password
      </Button>
    </form>
  )
}
