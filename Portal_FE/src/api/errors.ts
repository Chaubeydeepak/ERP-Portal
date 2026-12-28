import axios from 'axios'

type Problem = {
  title?: string
  lockedSeconds?: number
  errors?: Record<string, string[]>
}

// How long a locked account stays locked, if the error says so
export const lockedSeconds = (error: unknown) =>
  axios.isAxiosError<Problem>(error) ? error.response?.data?.lockedSeconds : undefined

// Turns any error into one sentence that can be shown to the user
export function errorMessage(error: unknown): string {
  if (!axios.isAxiosError<Problem>(error) || !error.response) {
    return 'Cannot reach the server. Is the backend running?'
  }

  if (error.response.status === 429) return 'Too many attempts. Wait a minute and try again.'

  const problem = error.response.data
  const fieldError = Object.values(problem?.errors ?? {})[0]?.[0]

  // a refused permission comes without a text; business rules send their own
  if (error.response.status === 403 && !problem?.title) return 'You do not have permission to do this.'

  return fieldError ?? problem?.title ?? 'Something went wrong. Please try again.'
}
