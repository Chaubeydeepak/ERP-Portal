import axios from 'axios'

type Problem = {
  title?: string
  errors?: Record<string, string[]>
}

// Turns any error into one sentence that can be shown to the user
export function errorMessage(error: unknown): string {
  if (!axios.isAxiosError<Problem>(error) || !error.response) {
    return 'Cannot reach the server. Is the backend running?'
  }

  if (error.response.status === 429) return 'Too many attempts. Wait a minute and try again.'

  const problem = error.response.data
  const fieldError = Object.values(problem?.errors ?? {})[0]?.[0]

  return fieldError ?? problem?.title ?? 'Something went wrong. Please try again.'
}
