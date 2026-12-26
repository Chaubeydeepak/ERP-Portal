import { errorMessage } from '../../../api/errors.ts'

export function FormError({ error }: { error: unknown }) {
  if (!error) return null
  return (
    <p role="alert" className="mb-3 text-sm text-red-600">
      {errorMessage(error)}
    </p>
  )
}
