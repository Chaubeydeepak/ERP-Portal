import { errorMessage } from '../api/errors.ts'

export function ErrorMessage({ error, onRetry }: { error: unknown; onRetry: () => void }) {
  return (
    <p role="alert" className="text-sm text-red-700">
      {errorMessage(error)}{' '}
      <button type="button" onClick={onRetry} className="font-medium underline">
        Try again
      </button>
    </p>
  )
}
