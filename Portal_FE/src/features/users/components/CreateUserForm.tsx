import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { createUser } from '../api.ts'
import { generatePassword } from '../password.ts'
import { useUserMutation } from '../queries.ts'
import { createUserSchema, type CreateUserValues } from '../schemas.ts'
import { CredentialsNotice } from './CredentialsNotice.tsx'
import { FormError } from '../../../components/FormError.tsx'
import { PasswordInput } from './PasswordInput.tsx'
import { RoleOptions } from './RoleOptions.tsx'

export function CreateUserForm({ onDone }: { onDone: () => void }) {
  const { register, handleSubmit, setValue, formState } = useForm<CreateUserValues>({
    resolver: zodResolver(createUserSchema),
    defaultValues: { fullName: '', email: '', phoneNumber: '', temporaryPassword: '', role: 'Employee' },
  })
  const create = useUserMutation(createUser)
  const { errors } = formState

  if (create.isSuccess) {
    const { email, temporaryPassword } = create.variables
    return (
      <>
        <CredentialsNotice title="User created" credentials={{ email, password: temporaryPassword }} />
        <Button className="mt-4" onClick={onDone}>
          Done
        </Button>
      </>
    )
  }

  // the API takes a list; it holds exactly one role
  const onSubmit = handleSubmit(({ role, ...values }) =>
    create.mutate({ ...values, phoneNumber: values.phoneNumber || null, roles: [role] }),
  )

  return (
    <form onSubmit={onSubmit} noValidate>
      <TextField label="Full name" error={errors.fullName?.message} {...register('fullName')} />
      <TextField label="Email" type="email" autoComplete="off" error={errors.email?.message} {...register('email')} />
      <TextField label="Phone (optional)" error={errors.phoneNumber?.message} {...register('phoneNumber')} />
      <PasswordInput
        field={register('temporaryPassword')}
        error={errors.temporaryPassword?.message}
        onGenerate={() => setValue('temporaryPassword', generatePassword(), { shouldValidate: true })}
      />
      <RoleOptions field={register('role')} error={errors.role?.message} />
      <FormError error={create.error} />
      <div className="flex justify-end gap-3">
        <Button variant="secondary" onClick={onDone}>
          Cancel
        </Button>
        <Button type="submit" disabled={create.isPending}>
          {create.isPending ? 'Creating...' : 'Create user'}
        </Button>
      </div>
    </form>
  )
}
