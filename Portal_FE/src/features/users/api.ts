import { api } from '../../api/client.ts'
import type { Paged } from '../tasks/types.ts'
import type { User } from './types.ts'

export type NewUser = {
  fullName: string
  email: string
  phoneNumber: string | null
  temporaryPassword: string
  roles: string[]
}

export type UserChanges = {
  fullName: string
  phoneNumber: string | null
  isActive: boolean
}

export async function getUsers(page: number): Promise<Paged<User>> {
  const { data } = await api.get<Paged<User>>('/people', { params: { page, pageSize: 10 } })
  return data
}

export async function createUser(user: NewUser): Promise<User> {
  const { data } = await api.post<User>('/people', user)
  return data
}

export async function updateUser(number: number, changes: UserChanges): Promise<void> {
  await api.put(`/people/${number}`, changes)
}

export async function setRoles(number: number, roles: string[]): Promise<void> {
  await api.put(`/people/${number}/roles`, { roles })
}

export async function resetPassword(number: number, temporaryPassword: string): Promise<void> {
  await api.post(`/people/${number}/reset-password`, { temporaryPassword })
}

export async function deleteUser(number: number): Promise<void> {
  await api.delete(`/people/${number}`)
}

export type UserOption = { number: number; fullName: string; role: string }

export async function getUserOptions(): Promise<UserOption[]> {
  const { data } = await api.get<UserOption[]>('/people/options')
  return data
}
