import type { UseFormRegisterReturn } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { TextField } from '../../../components/TextField.tsx'

type PasswordInputProps = {
  field: UseFormRegisterReturn
  error?: string
  onGenerate: () => void
}

// Shown as plain text: the admin has to pass it to the user
export function PasswordInput({ field, error, onGenerate }: PasswordInputProps) {
  return (
    <div>
      <TextField label="Temporary password" autoComplete="off" spellCheck={false} error={error} {...field} />
      <Button variant="secondary" className="-mt-2 mb-4 text-sm" onClick={onGenerate}>
        Generate
      </Button>
    </div>
  )
}
