import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, useWatch } from 'react-hook-form'
import { errorMessage, lockedSeconds } from '../../../api/errors.ts'
import { Button } from '../../../components/Button.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { formatMinutes, useCountdown } from '../../../hooks/useCountdown.ts'
import { loginSchema, type LoginValues } from '../schemas.ts'
import { useAuth } from '../useAuth.ts'

export function LoginForm() {
  const { login } = useAuth()
  const { register, handleSubmit, setError, control, formState } = useForm<LoginValues>({
    resolver: zodResolver(loginSchema),
  })
  // the lock belongs to one email: typing another one enables the button again
  const [lockedEmail, setLockedEmail] = useState<string | null>(null)
  const { secondsLeft, start } = useCountdown()
  const typedEmail = useWatch({ control, name: 'email' })
  const locked = lockedEmail === typedEmail && secondsLeft > 0

  const onSubmit = handleSubmit(async ({ email, password }) => {
    setLockedEmail(null)
    try {
      await login(email, password)
    } catch (error) {
      const seconds = lockedSeconds(error)
      if (seconds) {
        setLockedEmail(email)
        start(seconds)
      }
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
      {formState.errors.root && (
        <p role="alert" className="mb-3 text-sm text-red-600">
          {formState.errors.root.message}
          {locked && <span className="mt-1 block font-semibold tabular-nums">Try again in {formatMinutes(secondsLeft)}</span>}
        </p>
      )}
      <Button type="submit" className="w-full" disabled={formState.isSubmitting || locked}>
        {formState.isSubmitting ? 'Signing in...' : 'Sign in'}
      </Button>
    </form>
  )
}
