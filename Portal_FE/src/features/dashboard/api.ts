import { api } from '../../api/client.ts'

// Asks "who am I?" without a token. A 401 answer proves that the backend is running.
export async function checkBackend(): Promise<boolean> {
  const response = await api.get('/session/me', {
    validateStatus: (status) => status === 200 || status === 401,
  })
  return response.status === 200 || response.status === 401
}
