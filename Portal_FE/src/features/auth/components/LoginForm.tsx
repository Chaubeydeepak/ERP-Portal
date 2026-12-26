import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { errorMessage } from '../../../api/errors.ts'
import { Button } from '../../../components/Button.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { loginSchema, type LoginValues } from '../schemas.ts'
import { useAuth } from '../useAuth.ts'

export function LoginForm() {
  const { login } = useAuth()
  const { register, handleSubmit, setError, formState } = useForm<LoginValues>({
    resolver: zodResolver(loginSchema),
  })

  const onSubmit = handleSubmit(async ({ email, password }) => {
    try {
      await login(email, password)
    } catch (error) {
      setError('root', { message: errorMessage(error) })
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate>
      <TextField label="Email" type="email" autoComplete="username" error={formState.errors.email?.message} {...register('email')} />
      <TextField
        label="Password"
        type="password"
        autoComplete="current-password"
        error={formState.errors.password?.message}
        {...register('password')}
      />
      {formState.errors.root && <p className="mb-3 text-sm text-red-600">{formState.errors.root.message}</p>}
      <Button type="submit" className="w-full" disabled={formState.isSubmitting}>
        {formState.isSubmitting ? 'Signing in...' : 'Sign in'}
      </Button>
    </form>
  )
}
