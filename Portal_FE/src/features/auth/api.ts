import { api } from '../../api/client.ts'
import type { Session } from '../../api/session.ts'
import type { User } from './types.ts'

export async function signIn(email: string, password: string): Promise<Session> {
  const { data } = await api.post<Session>('/session/signin', { email, password })
  return data
}

export async function signOut(): Promise<void> {
  await api.post('/session/logout')
}

export async function changePassword(currentPassword: string, newPassword: string): Promise<Session> {
  const { data } = await api.post<Session>('/session/change-password', { currentPassword, newPassword })
  return data
}

export async function getMe(): Promise<User> {
  const { data } = await api.get<User>('/session/me')
  return data
}
